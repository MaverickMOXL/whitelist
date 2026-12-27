// whitelist 1.0.0 · 作者：BiliBiliMOXL
using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using GameNetcodeStuff;
using UnityEngine;
using whitelist.Core;
using whitelist.Localization;

namespace whitelist.UI;

/// <summary>
/// 名单面板：IMGUI 绘制，五个标签页。
///  - 房间内玩家：当前在房间里的人，一键加入/移出白名单、手动踢出，或者“拉黑”（写进黑名单，他下次连接直接被拒绝）；
///  - Steam 好友：点一次按钮才去读当前登录账号的好友与同群成员，可一键加入白名单 / 黑名单，已在名单里的会直接标出来；
///  - 已记录玩家：playerlist.txt 里的历史玩家，支持搜索，同样可以一键纳入白名单；
///  - 黑名单：blacklist.txt 里的玩家，可以改原因、解除拉黑；
///  - 设置：模组自己的开关都放在这里，按钮上直接写着当前是启用还是禁用，点一下切换（和 LethalConfig 同一份配置）。
///
/// 交互约定：
///  - 打开时解锁鼠标、禁用本地玩家视角与移动输入，关闭时原样恢复；
///  - 只在本机生效，不做任何网络同步，名单是你的私有数据，不该发给别人。
/// </summary>
internal sealed class WhitelistPanel : MonoBehaviour
{
    private const float PanelWidth = 960f;
    private const float PanelHeight = 648f;

    // 头部原来 84 高，标题(14~42)、副标题(44~62)、暂停拦截勾选条(52~74) 三行本来就是压着的，
    // 只是中英文短、看不出问题。改成 100 高后三行彻底分开：标题 12~40、副标题 44~62、勾选条 64~91。
    private const float HeaderHeight = 100f;
    private const float TabsTop = 108f;
    private const float TabHeight = 32f;
    private const float BodyTop = 156f;

    /// <summary>底部区域高度：提示状态行 + 统计行 + 路径行。</summary>
    private const float FooterHeight = 112f;

    private const float LobbyRowHeight = 68f;
    private const float SteamRowHeight = 64f;

    private const float RecordRowHeight = 76f;
    private const float BlacklistRowHeight = 88f;

    /// <summary>拉黑原因输入框的字数上限。</summary>
    private const int ReasonMaxLength = 60;

    /// <summary>拦截提示的字数上限（和连接阶段能写进拒绝理由的长度保持一致）。</summary>
    private const int RejectMessageMaxLength = 120;

    private static readonly Color AccentHex = UiSkin.Accent;
    private static readonly Color GoodHex = UiSkin.Good;
    private static readonly Color WarnHex = UiSkin.Warn;
    private static readonly Color InfoHex = UiSkin.Info;

    // 富文本颜色串每算一次就新建一个字符串，这里开机算好，所有行共用同一份
    private static readonly string AccentHtml = ColorUtility.ToHtmlStringRGB(AccentHex);
    private static readonly string GoodHtml = ColorUtility.ToHtmlStringRGB(GoodHex);
    private static readonly string WarnHtml = ColorUtility.ToHtmlStringRGB(WarnHex);
    private static readonly string InfoHtml = ColorUtility.ToHtmlStringRGB(InfoHex);
    private static readonly string MutedHtml = ColorUtility.ToHtmlStringRGB(UiSkin.TextMuted);

    /// <summary>备注用的富文本开标签，行里只做字符串拼接，不再每次重新拼标签。</summary>
    private static readonly string WarnHtmlOpen = "<color=#" + WarnHtml + ">";

    /// <summary>来源标记用的富文本开标签（和强调色一致，比备注的警示色低调）。</summary>
    private static readonly string AccentHtmlOpen = "<color=#" + AccentHtml + ">";

    // ── 自适应与胶囊相关的一次性测量结果 ─────────────────────────────────
    // 面板宽度不再写死 960：先按当前语言把最长的工具条/行内按钮组合量一遍，
    // 得到"再窄就会挤"的宽度，取 960 与实测值的较大者，语言换了重新量。

    /// <summary>按当前语言实测出来的面板最小宽度。</summary>
    private float _requiredWidth = PanelWidth;

    /// <summary>上次参与宽度实测的语言版本。</summary>
    private int _widthLang = int.MinValue;

    /// <summary>上次参与宽度实测的 UI 缩放系数。</summary>
    private float _widthScale = -1f;

    /// <summary>状态文字的纯文本版（胶囊样式不吃富文本，颜色由胶囊样式自己给）。</summary>
    private string _statusWhitelistedPlain = string.Empty;
    private string _statusBlacklistedPlain = string.Empty;
    private string _statusOutsidePlain = string.Empty;
    private string _statusInBlacklistPlain = string.Empty;

    /// <summary>状态胶囊列宽：四种状态里最宽的那个，语言变了重新量。</summary>
    private float _badgeWidth = 96f;
    private int _badgeLang = int.MinValue;

    // 悬停提示：文字被 ellipsis 截断时记录下来，画完所有层再浮出，避免被后面的行盖住
    private string? _hoverTip;
    private Vector2 _hoverTipPos;

    /// <summary>各标签页实测需要的宽度（含数字位数余量），用于五语文案过长时按比例分配标签宽度。</summary>
    private readonly float[] _tabNeeds = new float[5];
    private float _tabNeedSum;
    private int _tabWidthLang = int.MinValue;

    private readonly List<PlayerRecord> _filtered = new List<PlayerRecord>();

    /// <summary>黑名单里正在编辑、还没保存的原因（SteamID → 文本）。</summary>
    private readonly Dictionary<ulong, string> _reasonEdits = new Dictionary<ulong, string>();

    private bool _open;
    private int _tab;
    private string _search = string.Empty;
    private string _blacklistReason = string.Empty;
    private Vector2 _scroll;
    private string _notice = string.Empty;
    private Color _noticeColor = UiSkin.TextMuted;
    private float _noticeUntil;
    private ulong _kickConfirmSteamId;
    private float _kickConfirmUntil;
    private ulong _blacklistConfirmSteamId;
    private float _blacklistConfirmUntil;
    private bool _pauseToggleSeen;
    private bool _inputSuppressed;

    /// <summary>白名单拦截提示正在编辑中的文本（null 表示没在改，直接显示配置值）。</summary>
    private string? _whiteMessageEditing;

    /// <summary>黑名单拦截提示正在编辑中的文本。</summary>
    private string? _blackMessageEditing;

    /// <summary>「再点一次确认」的窗口（秒），到点没再点就当作放弃。</summary>
    private const float ClearConfirmSeconds = 10f;

    /// <summary>已记录玩家页勾中的 SteamID（多选用）。</summary>
    private readonly HashSet<ulong> _selectedRecords = new HashSet<ulong>();

    /// <summary>黑名单页勾中的 SteamID。</summary>
    private readonly HashSet<ulong> _selectedBlacklist = new HashSet<ulong>();

    /// <summary>Steam 好友页勾中的 SteamID。</summary>
    private readonly HashSet<ulong> _selectedSteam = new HashSet<ulong>();

    /// <summary>裁剪勾选用的一次性集合，复用避免每帧新建。</summary>
    private readonly HashSet<ulong> _scratchIds = new HashSet<ulong>();

    /// <summary>「一键清空白名单」的待确认截止时间（实时秒，0 表示不在待确认态）。</summary>
    private float _clearWhitelistUntil;

    /// <summary>「一键清空黑名单」的待确认截止时间。</summary>
    private float _clearBlacklistUntil;

    // ── 每帧复用缓冲与文案缓存 ───────────────────────────────────────────
    // 面板只要开着就每帧重画，所以这层缓存的意义是：能复用的容器不再新建，
    // 只有在「数字 / 语言 / 数据版本」真的变了的时候才重新拼字符串。

    /// <summary>工具条用的可见 SteamID 缓冲，三个列表页共用，不再每帧新建 List。</summary>
    private readonly List<ulong> _visibleIds = new List<ulong>(256);

    // 行内"时间 + 备注"这类文本对同一份数据始终不变，缓存住就不用在每帧每行重新拼一遍。
    // 名字/语言一变就整体作废，避免缓存与真实数据脱节。
    private readonly Dictionary<ulong, string> _detailCache = new Dictionary<ulong, string>();
    private readonly Dictionary<ulong, string> _metaCache = new Dictionary<ulong, string>();
    private int _detailRev = -1;
    private int _detailLang = -1;
    private int _detailWhiteRev = -1;
    private int _metaRev = -1;
    private int _metaLang = -1;

    /// <summary>标签栏文字缓冲，顺序固定，避免每帧新建 string 数组。</summary>
    private readonly string[] _tabLabels = new string[5];

    /// <summary>行尾标记（隐藏列表 / 隐藏昵称 / 已死亡）三种布尔量的 8 种组合缓存。</summary>
    private readonly string?[] _marksCache = new string?[8];
    private int _marksLang = -1;
    private string _markHiddenList = string.Empty;
    private string _markNameHidden = string.Empty;
    private string _markDead = string.Empty;
    private string _markSep = string.Empty;

    /// <summary>列表行状态文案与身份后缀，只跟语言有关。</summary>
    private int _statusLang = -1;
    private string _statusWhitelisted = string.Empty;
    private string _statusBlacklisted = string.Empty;
    private string _statusOutside = string.Empty;
    private string _statusInBlacklist = string.Empty;
    private string _tagHost = string.Empty;
    private string _tagLocal = string.Empty;

    /// <summary>带数字的固定文案缓存槽：数值与语言都不变时直接复用上一帧的字符串。</summary>
    private readonly TextSlot _countLine = new TextSlot();
    private readonly TextSlot _tabLobby = new TextSlot();
    private readonly TextSlot _tabRecords = new TextSlot();
    private readonly TextSlot _tabBlacklist = new TextSlot();
    private readonly TextSlot _steamSummary = new TextSlot();
    private readonly TextSlot _recordCount = new TextSlot();
    private readonly TextSlot _blacklistSummary = new TextSlot();
    private readonly TextSlot _footerStats = new TextSlot();
    private readonly TextSlot _selectCount = new TextSlot();
    private readonly TextSlot _whiteClearLabel = new TextSlot();
    private readonly TextSlot _blackClearLabel = new TextSlot();

    /// <summary>「已选 N 人」占位宽度：只跟语言有关，换语言时重量一次，其余帧直接用。</summary>
    private float _selectCountWidth = 120f;
    private int _selectCountWidthLang = -1;

    /// <summary>设置页按钮文字缓存槽：按绘制顺序占用，顺序固定、数量固定。</summary>
    private readonly TextSlot[] _settingsSlots = CreateSlots(12);
    private int _settingsSlot;

    /// <summary>设置项数组只在语言变化时重建一次，不再每帧 new 两个数组。</summary>
    private (string Label, ConfigEntry<bool> Entry)[]? _basicItems;
    private (string Label, ConfigEntry<bool> Entry)[]? _advancedItems;
    private int _itemsLang = -1;

    /// <summary>
    /// 设置页「名称:状态」按钮的最宽实测像素，按语言缓存。
    /// 两列放不下最长的那条时改单列，俄文长名称不会被按钮边缘切掉。
    /// </summary>
    private float _settingsNeedWidth;
    private int _settingsNeedLang = int.MinValue;

    /// <summary>设置页上一帧画到的实际内容高度，用作本帧滚动画布高度，避免最后一行被裁。</summary>
    private float _settingsContentHeight = 540f;

    /// <summary>上次裁剪勾选时三个数据源的版本号，数据没动就不再扫一遍。</summary>
    private int _prunePlayersRev = -1;
    private int _pruneBlacklistRev = -1;
    private int _pruneSteamRev = -1;

    /// <summary>上次过滤用的玩家记录版本号与搜索词，都没变化就复用 _filtered。</summary>
    private int _filterPlayersRev = -1;
    private string _filterKeyword = string.Empty;

    /// <summary>
    /// 一个「按需重算」的文案槽。记下上次用的数值和语言版本，
    /// 只有真的变了才重新拼字符串，省掉每帧的 string.Format 与拼接分配。
    /// </summary>
    private sealed class TextSlot
    {
        internal string Text = string.Empty;
        internal int KeyA = int.MinValue;
        internal int KeyB = int.MinValue;
        internal int KeyC = int.MinValue;
        internal int Lang = -1;

        internal bool Stale(int a, int b = 0, int c = 0) =>
            Lang != Loc.Revision || KeyA != a || KeyB != b || KeyC != c;

        internal void Store(string text, int a, int b = 0, int c = 0)
        {
            Text = text;
            KeyA = a;
            KeyB = b;
            KeyC = c;
            Lang = Loc.Revision;
        }
    }

    private static TextSlot[] CreateSlots(int count)
    {
        TextSlot[] slots = new TextSlot[count];
        for (int i = 0; i < count; i++)
        {
            slots[i] = new TextSlot();
        }

        return slots;
    }

    /// <summary>
    /// 算出滚动窗口里真正需要画的行区间。内容高度和每行的绝对 y 一律不动，
    /// 只是跳过窗口外那些画了也看不见的行，名单上千条时这一条省掉的就是绝大部分开销。
    /// </summary>
    private static void VisibleRows(Vector2 scroll, Rect listRect, float rowHeight, int count, out int first, out int last)
    {
        const int overscan = 1; // 上下各多画一行，滚动手感与边缘不闪都不变

        if (count <= 0 || rowHeight <= 0f)
        {
            first = 0;
            last = -1;
            return;
        }

        int start = Mathf.FloorToInt(scroll.y / rowHeight) - overscan;
        int end = Mathf.CeilToInt((scroll.y + listRect.height) / rowHeight) + overscan;
        first = Mathf.Max(0, start);
        last = Mathf.Min(count - 1, end);
    }

    /// <summary>单例（组件由 Plugin 在启动时挂到自己的 GameObject 上）。</summary>
    internal static WhitelistPanel? Instance { get; private set; }

    /// <summary>面板是否处于打开状态。</summary>
    internal bool IsOpen => _open;

    // ── SteamID 标签缓存 ──────────────────────────────────────────────────
    // 行里那串「SteamID 76561...」原来是每行每帧现拼的，名单上千条时就是每帧上千次小字符串分配。
    // 现在按 SteamID 缓存，语言没换就一直复用同一份；带「在黑名单里」后缀的单独一份。
    private readonly Dictionary<ulong, string> _idLabels = new Dictionary<ulong, string>();
    private readonly Dictionary<ulong, string> _idLabelsBlocked = new Dictionary<ulong, string>();
    private readonly Dictionary<ulong, string>[] _lobbyIdLabels = new Dictionary<ulong, string>[8];
    private readonly Dictionary<ulong, string> _steamIdLabels = new Dictionary<ulong, string>();
    private int _idLabelLang = -1;

    /// <summary>语言一换，所有带本地化片段的标签缓存一起作废。</summary>
    private void EnsureIdLabelLang()
    {
        if (_idLabelLang == Loc.Revision)
        {
            return;
        }

        _idLabelLang = Loc.Revision;
        _idLabels.Clear();
        _idLabelsBlocked.Clear();
        _steamIdLabels.Clear();
        for (int i = 0; i < _lobbyIdLabels.Length; i++)
        {
            _lobbyIdLabels[i]?.Clear();
        }
    }

    /// <summary>纯数字部分的标签，与语言无关，因此换语言也不影响内容。</summary>
    private string IdLabel(ulong steamId)
    {
        EnsureIdLabelLang();
        if (!_idLabels.TryGetValue(steamId, out string? label))
        {
            label = "SteamID " + steamId;
            _idLabels[steamId] = label;
        }

        return label;
    }

    /// <summary>玩家记录页：黑名单里的人会多挂一个「在黑名单里」后缀。</summary>
    private string RecordIdLabel(ulong steamId, bool blacklisted)
    {
        if (!blacklisted)
        {
            return IdLabel(steamId);
        }

        EnsureIdLabelLang();
        if (!_idLabelsBlocked.TryGetValue(steamId, out string? label))
        {
            label = IdLabel(steamId) + _statusInBlacklist;
            _idLabelsBlocked[steamId] = label;
        }

        return label;
    }

    /// <summary>大厅页：按「游戏内可见/名字被隐藏/已死亡」的 8 种组合各存一份成品串。</summary>
    private string LobbyIdLabel(ulong steamId, int flags, string marks)
    {
        if (marks.Length == 0)
        {
            return IdLabel(steamId);
        }

        EnsureIdLabelLang();
        Dictionary<ulong, string> bucket = _lobbyIdLabels[flags] ??= new Dictionary<ulong, string>();
        if (!bucket.TryGetValue(steamId, out string? label))
        {
            label = IdLabel(steamId) + _markSep + marks;
            bucket[steamId] = label;
        }

        return label;
    }

    /// <summary>Steam 好友页：来源标记恒为「好友」，整串按 ID 缓存即可。</summary>
    private string SteamIdLabel(ulong steamId)
    {
        EnsureIdLabelLang();
        if (!_steamIdLabels.TryGetValue(steamId, out string? label))
        {
            string marks = Loc.T("steam.tag.friend");
            label = marks.Length > 0 ? IdLabel(steamId) + _markSep + marks : IdLabel(steamId);
            _steamIdLabels[steamId] = label;
        }

        return label;
    }

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null!;
        }

        RestoreInput();
    }

    // ── 开关 ─────────────────────────────────────────────────────────────

    /// <summary>快捷键入口：开/关面板。</summary>
    internal void Toggle()
    {
        if (_open)
        {
            Close();
            return;
        }

        Open();
    }

    internal void Open()
    {
        StartOfRound? round = StartOfRound.Instance;
        if (round == null || round.localPlayerController == null)
        {
            LogTip(Loc.T("ui.tip.needInGame"), WarnHex);
            return;
        }

        _open = true;
        _search = string.Empty;
        _blacklistReason = string.Empty;
        _scroll = Vector2.zero;
        _kickConfirmSteamId = 0UL;
        _blacklistConfirmSteamId = 0UL;
        _reasonEdits.Clear();
        _pauseToggleSeen = Plugin.Cfg.PauseIntercept.Value; // 打开面板时同步一次，避免误报“已暂停”
        LobbyService.ForceRefresh();
    }

    internal void Close()
    {
        if (!_open)
        {
            return;
        }

        _open = false;
        _kickConfirmSteamId = 0UL;
        _blacklistConfirmSteamId = 0UL;
        RestoreInput();
    }

    /// <summary>每帧由 Plugin 调用：接管鼠标、屏蔽玩家输入，并在玩家消失时自动收起面板。</summary>
    internal void Tick()
    {
        if (!_open)
        {
            return;
        }

        SweepClearConfirms();
        PruneSelections();

        PlayerControllerB? local = StartOfRound.Instance?.localPlayerController;
        if (local == null)
        {
            Close();
            return;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        local.disableLookInput = true;
        local.disableMoveInput = true;
        local.disableInteract = true;
        _inputSuppressed = true;
    }

    /// <summary>恢复被本模组改过的输入状态（只在确实改过时恢复）。</summary>
    private void RestoreInput()
    {
        PlayerControllerB? local = StartOfRound.Instance?.localPlayerController;
        if (local != null && _inputSuppressed)
        {
            local.disableLookInput = false;
            local.disableMoveInput = false;
            local.disableInteract = false;
        }

        if (_inputSuppressed)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        _inputSuppressed = false;
    }

    /// <summary>在面板底部「提示状态」行显示一条短提示（同时写日志）。</summary>
    private void LogTip(string message, Color color)
    {
        _notice = message;
        _noticeColor = color;
        _noticeUntil = Time.unscaledTime + 6.5f;
        Plugin.Log?.LogInfo(message);
    }

    // ── 绘制 ─────────────────────────────────────────────────────────────

    /// <summary>
    /// 面板宽度自适应。把最容易挤到一起的几组东西按当前语言实测一遍：
    /// 两个工具条（全选块 + 四个批量按钮 + 清空确认态）、房间玩家行（勾选框 + 名字 + 状态胶囊 + 三个按钮）、页脚。
    /// 取这些里最宽的那个当作"再窄就必然压叠"的下限，再与 960 取较大者，并夹在屏幕可用宽度内。
    /// 语言版本没变时直接返回上次结果，不重复测量。
    /// </summary>
    private float ResolvePanelWidth(float scale)
    {
        EnsureStatusLabels();
        EnsureBadgeWidth();

        if (_widthLang == Loc.Revision && Mathf.Abs(_widthScale - scale) < 0.001f)
        {
            return _requiredWidth;
        }

        _widthLang = Loc.Revision;
        _widthScale = scale;

        // 与 DrawSelectCluster 的口径保持一致：全选按钮用正常字号，计数区按三位数预留
        float cluster =
            UiSkin.ButtonWidth(Loc.T("select.none"), UiSkin.Button, 84f) + 8f +
            Mathf.Max(120f, UiSkin.ButtonWidth(Loc.F("select.count", 999), UiSkin.Meta, 120f, 4f)) + 6f;

        float barRecords =
            cluster + 25f +
            UiSkin.ButtonWidth(Loc.T("batch.white.add"), UiSkin.Button) +
            UiSkin.ButtonWidth(Loc.T("batch.white.remove"), UiSkin.Button) +
            UiSkin.ButtonWidth(Loc.T("batch.black.add"), UiSkin.Button) +
            UiSkin.ButtonWidth(Loc.T("batch.black.remove"), UiSkin.Button) +
            UiSkin.ButtonWidth(Loc.F("clear.button.white.pending", 10), UiSkin.ButtonDanger);

        float barBlacklist =
            cluster + 15f +
            UiSkin.ButtonWidth(Loc.T("batch.black.remove"), UiSkin.Button) +
            UiSkin.ButtonWidth(Loc.F("clear.button.black.pending", 10), UiSkin.ButtonDanger);

        float lobbyRow =
            46f + 220f + 10f + _badgeWidth + 12f +
            Mathf.Max(
                UiSkin.ButtonWidth(Loc.T("btn.addWhitelist"), UiSkin.ButtonSmall),
                UiSkin.ButtonWidth(Loc.T("btn.removeWhitelist"), UiSkin.ButtonSmall)) +
            Mathf.Max(
                UiSkin.ButtonWidth(Loc.T("btn.kick"), UiSkin.ButtonSmall),
                UiSkin.ButtonWidth(Loc.T("btn.kickConfirm"), UiSkin.ButtonSmall)) +
            Mathf.Max(
                UiSkin.ButtonWidth(Loc.T("btn.blacklist"), UiSkin.ButtonSmall),
                UiSkin.ButtonWidth(Loc.T("btn.blacklistConfirm"), UiSkin.ButtonSmall)) +
            30f;

        // 已记录玩家行：勾选框 + 昵称/ID + 两个行内按钮，昵称区留 220 起步
        float recordRow =
            46f + 220f + 12f +
            Mathf.Max(
                UiSkin.ButtonWidth(Loc.T("btn.addWhitelist"), UiSkin.ButtonSmall),
                UiSkin.ButtonWidth(Loc.T("btn.removeWhitelist"), UiSkin.ButtonSmall)) +
            Mathf.Max(
                UiSkin.ButtonWidth(Loc.T("btn.blacklist"), UiSkin.ButtonSmall),
                UiSkin.ButtonWidth(Loc.T("btn.inBlacklist"), UiSkin.ButtonSmall)) +
            30f;

        // 黑名单行：勾选框 + 名称/副标题 + 原因输入框（至少 90）+ 保存 + 解除拉黑
        float blacklistRow =
            46f + 180f + 12f + 44f + 8f + 90f + 8f +
            UiSkin.ButtonWidth(Loc.T("blacklist.save"), UiSkin.ButtonPrimary, 84f) +
            UiSkin.ButtonWidth(Loc.T("blacklist.remove"), UiSkin.ButtonDanger, 84f) +
            30f;

        float footer = 40f + 470f + UiSkin.ButtonWidth(Loc.T("footer.openDir"), UiSkin.Button) + 60f;

        // 设置页最宽的一条是「名称:启用/禁用」两列并排，加上分组内边距与画布留白
        float settings = 0f;
        EnsureSettingsNeedWidth();
        if (_settingsNeedWidth > 0f)
        {
            settings = (_settingsNeedWidth * 2f) + 12f + 28f + 24f + 40f;
        }

        // body 宽 = 面板宽 - 40，这里再留 16px 呼吸量：需求刚好等于 body 时按钮与文本会贴死
        float needed = Mathf.Max(
            Mathf.Max(barRecords, barBlacklist),
            Mathf.Max(Mathf.Max(lobbyRow, recordRow), Mathf.Max(Mathf.Max(blacklistRow, footer), settings))) + 56f;
        // 屏幕宽度装不下就退到屏幕可用宽度，宁可按小字号降级也不要顶出屏幕
        float limit = Mathf.Max(PanelWidth, (Screen.width / scale) - 32f);
        _requiredWidth = Mathf.Clamp(Mathf.Ceil(needed), PanelWidth, limit);
        return _requiredWidth;
    }

    private void OnGUI()
    {
        if (!_open)
        {
            return;
        }

        UiSkin.Ensure();

        float scale = Mathf.Clamp(Screen.width / 1920f, 0.8f, 1.45f);
        Matrix4x4 backupMatrix = GUI.matrix;
        Color backupColor = GUI.color;
        try
        {
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));
            GUI.color = Color.white;

            float viewWidth = Screen.width / scale;
            float viewHeight = Screen.height / scale;
            float panelWidth = ResolvePanelWidth(scale);
            Rect window = new Rect(
                Mathf.Round((viewWidth - panelWidth) * 0.5f),
                Mathf.Round((viewHeight - PanelHeight) * 0.5f),
                panelWidth,
                PanelHeight);

            // 两层阴影：外层更大更暗拉开与游戏画面的层次，内层贴边做软阴影过渡
            GUI.Box(new Rect(window.x + 8f, window.y + 10f, window.width, window.height), GUIContent.none, UiSkin.PanelShadow);
            GUI.Box(new Rect(window.x + 4f, window.y + 5f, window.width, window.height), GUIContent.none, UiSkin.PanelShadow);
            GUI.Box(window, GUIContent.none, UiSkin.Panel);

            Rect header = new Rect(window.x, window.y, window.width, HeaderHeight);
            Rect tabs = new Rect(window.x + 20f, window.y + TabsTop, window.width - 40f, TabHeight);
            Rect body = new Rect(
                window.x + 20f,
                window.y + BodyTop,
                window.width - 40f,
                window.height - BodyTop - FooterHeight);
            Rect footer = new Rect(window.x, window.y + window.height - FooterHeight, window.width, FooterHeight);

            DrawHeader(header);
            DrawTabs(tabs);
            DrawBody(body);
            DrawFooter(footer);
            DrawHoverTip(viewWidth, viewHeight);
        }
        finally
        {
            // 绘制中途出错也必须把 GUI 状态还原，否则会污染后面别的模组；
            // 以前这里没有 finally，一旦抛异常整帧就断在中间，面板停在上一次的画面上，
            // 点了「加入 / 移出白名单」看不到任何变化，必须关掉面板重开才刷新。
            GUI.color = backupColor;
            GUI.matrix = backupMatrix;
        }
    }

    private void DrawHeader(Rect header)
    {
        // 标题前的琥珀强调条：给头部一个视觉锚点
        GUI.Box(new Rect(header.x + 20f, header.y + 17f, 3f, 24f), GUIContent.none, UiSkin.AccentBar);

        GUI.Label(new Rect(header.x + 32f, header.y + 14f, header.width - 260f, 28f), Loc.T("panel.title"), UiSkin.Title);

        // 副标题横向可以铺到右侧计数区下方之外，但右侧要给关闭按钮留位
        GUI.Label(
            new Rect(header.x + 32f, header.y + 44f, header.width - 200f, 18f),
            Loc.T("panel.subtitle"),
            UiSkin.Subtitle);

        int whitelistCount = Plugin.Whitelist?.Count ?? 0;
        int blacklistCount = Plugin.Blacklist?.Count ?? 0;
        if (_countLine.Stale(whitelistCount, blacklistCount))
        {
            _countLine.Store(
                Loc.F("panel.count.whitelist", AccentHtml, whitelistCount) +
                Loc.F("panel.count.blacklist", WarnHtml, blacklistCount),
                whitelistCount,
                blacklistCount);
        }

        // 计数区宽度按实测文字算，右边缘贴着关闭按钮左移 12px，绝不与关闭按钮重叠
        float countWidth = Mathf.Ceil(UiSkin.TextWidth(_countLine.Text, UiSkin.Meta)) + 10f;
        float closeX = header.x + header.width - 58f;
        GUI.Label(
            new Rect(closeX - 12f - countWidth, header.y + 20f, countWidth, 20f),
            _countLine.Text,
            UiSkin.Meta);

        if (GUI.Button(new Rect(closeX, header.y + 16f, 34f, 30f), "×", UiSkin.Button))
        {
            Close();
        }

        // ── 暂停拦截勾选框 ────────────────────────────────────────────────
        // 原来是「标签先画在固定 190 宽，勾选框硬压在 x+128」，俄文/日文一整句就会盖住勾选框。
        // 现在改成「勾选框在左、标签紧随其后且宽度实测」，任何语言都不会压叠。
        bool paused = Plugin.Cfg.PauseIntercept.Value;
        string pauseLabel = Loc.T("cfg.pauseIntercept.name");
        float pauseWidth = UiSkin.TextWidth(pauseLabel, UiSkin.Meta) + 8f;
        Rect pauseRow = new Rect(header.x + 24f, header.y + HeaderHeight - 32f, 18f, 18f);

        GUI.Box(new Rect(pauseRow.x - 8f, pauseRow.y - 5f, pauseWidth + 42f, 28f), GUIContent.none, UiSkin.GroupCard);
        paused = DrawCheckbox(pauseRow, paused);
        GUI.Label(new Rect(pauseRow.xMax + 8f, pauseRow.y - 2f, pauseWidth, 22f), pauseLabel, UiSkin.Meta);
        Plugin.Cfg.PauseIntercept.Value = paused;

        // 只在勾选状态真的变化时提示一次，否则会每帧刷新，把拉黑等操作提示顶掉
        if (paused != _pauseToggleSeen)
        {
            _pauseToggleSeen = paused;
            LogTip(
                paused
                    ? Loc.T("panel.pause.on")
                    : Loc.T("panel.pause.off"),
                paused ? GoodHex : InfoHex);
        }

        // 头部分隔线
        GUI.Box(new Rect(header.x + 20f, header.y + HeaderHeight - 8f, header.width - 40f, 1f), GUIContent.none, UiSkin.ThinLine);
    }

    private void DrawTabs(Rect tabs)
    {
        float gap = 8f;

        int lobbyCount = LobbyService.Players.Count;
        int recordCount = Plugin.Players?.Count ?? 0;
        int blacklistCount = Plugin.Blacklist?.Count ?? 0;

        if (_tabLobby.Stale(lobbyCount))
        {
            _tabLobby.Store(Loc.F("tab.lobby", lobbyCount), lobbyCount);
        }

        if (_tabRecords.Stale(recordCount))
        {
            _tabRecords.Store(Loc.F("tab.records", recordCount), recordCount);
        }

        if (_tabBlacklist.Stale(blacklistCount))
        {
            _tabBlacklist.Store(Loc.F("tab.blacklist", blacklistCount), blacklistCount);
        }

        _tabLabels[0] = _tabLobby.Text;
        _tabLabels[1] = Loc.T("tab.steam");
        _tabLabels[2] = _tabRecords.Text;
        _tabLabels[3] = _tabBlacklist.Text;
        _tabLabels[4] = Loc.T("tab.settings");

        // 标签宽度：五等分够用就五等分（视觉最整齐），某个语言的标签文字比五等分还宽时，
        // 改成按实测比例分配，俄文的「Чёрный список (12)」比中文宽一倍，等分会直接裁字。
        float available = tabs.width - (gap * 4f);
        if (_tabWidthLang != Loc.Revision)
        {
            _tabWidthLang = Loc.Revision;
            _tabNeedSum = 0f;
            for (int i = 0; i < _tabNeeds.Length; i++)
            {
                _tabNeeds[i] = UiSkin.ButtonWidth(_tabLabels[i], UiSkin.TabOn, 80f, 14f);
                _tabNeedSum += _tabNeeds[i];
            }
        }

        // 只看合计还不够：日文「ロビーのプレイヤー（12）」一条就比均分宽，
        // 合计放得下也会被均分裁掉。所以要求「合计放得下」且「每一条都不超过均分宽」才五等分，
        // 否则按需求比例分配。
        float evenShare = available / 5f;
        bool even = _tabNeedSum <= available;
        if (even)
        {
            for (int i = 0; i < _tabNeeds.Length; i++)
            {
                if (_tabNeeds[i] > evenShare)
                {
                    even = false;
                    break;
                }
            }
        }

        float cursor = tabs.x;
        for (int i = 0; i < _tabLabels.Length; i++)
        {
            float width = even
                ? available / 5f
                : Mathf.Max(60f, available * (_tabNeeds[i] / _tabNeedSum));

            Rect rect = new Rect(cursor, tabs.y, width, tabs.height);
            bool on = _tab == i;
            if (GUI.Button(rect, _tabLabels[i], on ? UiSkin.TabOn : UiSkin.TabOff))
            {
                _tab = i;
                _scroll = Vector2.zero;
            }

            if (on)
            {
                // 选中标签底部一条琥珀下划线，比整块深底更容易一眼看出当前页
                GUI.Box(new Rect(rect.x + 14f, rect.yMax - 2f, Mathf.Max(16f, rect.width - 28f), 2f), GUIContent.none, UiSkin.TabUnderline);
            }

            cursor += width + gap;
        }
    }

    /// <summary>
    /// 列表行状态文案、身份后缀只跟语言有关，语言没换就一直用同一份字符串，
    /// 原来每行每帧都要 Format 一次，这里每帧最多检查一个整数。
    /// </summary>
    private void EnsureStatusLabels()
    {
        if (_statusLang == Loc.Revision)
        {
            return;
        }

        _statusLang = Loc.Revision;
        _statusWhitelisted = Loc.F("status.whitelisted", GoodHtml);
        _statusBlacklisted = Loc.F("status.blacklisted", WarnHtml);
        _statusOutside = Loc.F("status.outside", WarnHtml);
        _statusInBlacklist = Loc.F("status.inBlacklist", WarnHtml);
        _statusWhitelistedPlain = StripColor(_statusWhitelisted);
        _statusBlacklistedPlain = StripColor(_statusBlacklisted);
        _statusOutsidePlain = StripColor(_statusOutside);
        _statusInBlacklistPlain = StripColor(_statusInBlacklist);
        _tagHost = "  " + Loc.F("lobby.tag.host", AccentHtml);
        _tagLocal = "  " + Loc.F("lobby.tag.you", InfoHtml);
        _markSep = Loc.T("mark.sep");
    }

    /// <summary>
    /// 胶囊样式不走富文本，需要纯文字版状态词；五种语言下长短差别很大（「ブラックリスト」比「Blacklist」宽一大截），
    /// 所以这里把 &lt;color=#xxxxxx&gt;…&lt;/color&gt; 剥掉，胶囊宽度再按纯文字实测。
    /// </summary>
    private static string StripColor(string text)
    {
        int open = text.IndexOf("<color=", System.StringComparison.Ordinal);
        if (open < 0)
        {
            return text;
        }

        int close = text.IndexOf('>', open);
        if (close < 0)
        {
            return text;
        }

        int end = text.LastIndexOf("</color>", System.StringComparison.Ordinal);
        return end > close ? text.Substring(close + 1, end - close - 1) : text.Substring(close + 1);
    }

    /// <summary>状态胶囊列宽取四种状态里最宽的实测值，语言没换就不重新量。</summary>
    private void EnsureBadgeWidth()
    {
        if (_badgeLang == Loc.Revision)
        {
            return;
        }

        _badgeLang = Loc.Revision;
        float width = UiSkin.BadgeWidth(_statusWhitelistedPlain, UiSkin.BadgeGood);
        width = Mathf.Max(width, UiSkin.BadgeWidth(_statusBlacklistedPlain, UiSkin.BadgeWarn));
        width = Mathf.Max(width, UiSkin.BadgeWidth(_statusOutsidePlain, UiSkin.BadgeNeutral));
        width = Mathf.Max(width, UiSkin.BadgeWidth(_statusInBlacklistPlain, UiSkin.BadgeWarn));
        _badgeWidth = Mathf.Ceil(width);
    }

    /// <summary>按状态取胶囊样式：白名单绿、黑名单/名单外红、未知蓝。</summary>
    private static GUIStyle BadgeStyleFor(int state)
    {
        switch (state)
        {
            case 1:
                return UiSkin.BadgeGood;
            case 2:
            case 3:
                return UiSkin.BadgeWarn;
            default:
                return UiSkin.BadgeNeutral;
        }
    }

    private void DrawBody(Rect body)
    {
        EnsureStatusLabels();

        switch (_tab)
        {
            case 0:
                DrawLobbyTab(body);
                break;
            case 1:
                DrawSteamTab(body);
                break;
            case 2:
                DrawRecordTab(body);
                break;
            case 3:
                DrawBlacklistTab(body);
                break;
            default:
                DrawSettingsTab(body);
                break;
        }
    }

    /// <summary>
    /// Steam 好友页：进面板不读任何东西，玩家点一次按钮后才去问 Steam 要好友列表，
    /// 结果只放内存（谁进名单仍由 whitelist.txt / blacklist.txt 决定）。
    /// 每一行都能单独进白名单或黑名单，已经在这两份名单里的直接用状态字标出来；
    /// 要一次处理一批人就走工具条上的多选 + 批量按钮，不再保留整份好友一次写盘的入口。
    /// </summary>
    private void DrawSteamTab(Rect body)
    {
        // 顶部只留一个「读取/重新读取」，贴在标签栏右侧
        // 宽度按当前语言文案实测，俄文「Обновить список」之类的长词不会再被切成两半
        string fetchLabel = SteamSocial.HasFetched ? Loc.T("steam.btn.refresh") : Loc.T("steam.btn.fetch");
        GUIStyle fetchStyle = SteamSocial.HasFetched ? UiSkin.Button : UiSkin.ButtonPrimary;
        float fetchWidth = UiSkin.ButtonWidth(fetchLabel, fetchStyle, 150f);

        Rect fetchRect = new Rect(body.xMax - fetchWidth, body.y + 2f, fetchWidth, 32f);

        if (GUI.Button(fetchRect, fetchLabel, fetchStyle))
        {
            FetchSteamSocial();
        }

        float y = body.y + 40f;

        // 状态行：没读过就讲明白“要你点一次”，读失败就摊开原因
        if (SteamSocial.ErrorKey is string errorKey)
        {
            string message = errorKey == "steam.err.failed" && !string.IsNullOrEmpty(SteamSocial.ErrorDetail)
                ? Loc.F(errorKey, SteamSocial.ErrorDetail!)
                : Loc.T(errorKey);

            Color backup = GUI.contentColor;
            GUI.contentColor = WarnHex;
            GUI.Label(new Rect(body.x, y, body.width, 18f), message, UiSkin.Meta);
            GUI.contentColor = backup;
        }
        else if (SteamSocial.HasFetched)
        {
            if (_steamSummary.Stale(SteamSocial.FriendCount))
            {
                _steamSummary.Store(Loc.F("steam.status.summary", SteamSocial.FriendCount), SteamSocial.FriendCount);
            }

            GUI.Label(new Rect(body.x, y, body.width, 18f), _steamSummary.Text, UiSkin.Meta);
        }
        else
        {
            GUI.Label(new Rect(body.x, y, body.width, 18f), Loc.T("steam.status.notFetched"), UiSkin.Meta);
        }

        Rect barRect = new Rect(body.x, y + 58f, body.width, 26f);
        DrawSteamBar(barRect);

        Rect listRect = new Rect(body.x, y + 94f, body.width, body.yMax - (y + 94f));
        IReadOnlyList<SteamSocialEntry> entries = SteamSocial.Entries;

        if (entries.Count == 0)
        {
            DrawEmptyState(
                listRect,
                SteamSocial.HasFetched ? Loc.T("steam.empty.none") : Loc.T("steam.empty.notFetched"));
            return;
        }

        float contentHeight = entries.Count * SteamRowHeight;
        GUISkin? previousSkin = UiSkin.PushSkin();
        _scroll = GUI.BeginScrollView(listRect, _scroll, new Rect(0f, 0f, listRect.width - 18f, contentHeight));

        // 只画滚动窗口里的那几行，滚动条长度与每行位置都由 contentHeight 和 i * SteamRowHeight 决定，不受影响
        VisibleRows(_scroll, listRect, SteamRowHeight, entries.Count, out int firstRow, out int lastRow);

        // 行内两个按钮的文案和宽度只跟语言有关，跟是哪一行无关：先在循环外量一次，
        // 免得每帧为每一行都重复算一遍字宽（IMGUI 的 CalcSize 是整条绘制路径里最贵的一环）
        string addLabel = Loc.T("btn.addWhitelist");
        float addWidth = UiSkin.ButtonWidth(addLabel, UiSkin.ButtonPrimary, 112f);
        string removeLabel = Loc.T("btn.removeWhitelist");
        float removeWidth = UiSkin.ButtonWidth(removeLabel, UiSkin.ButtonDanger, 112f);
        string blockLabel = Loc.T("btn.blacklist");
        float blockWidth = UiSkin.ButtonWidth(blockLabel, UiSkin.Button, 88f);
        string unblockLabel = Loc.T("btn.inBlacklist");
        float unblockWidth = UiSkin.ButtonWidth(unblockLabel, UiSkin.ButtonDanger, 88f);
        string unnamedText = Loc.T("lobby.name.unnamed");

        for (int i = firstRow; i <= lastRow; i++)
        {
            SteamSocialEntry entry = entries[i];
            Rect row = new Rect(0f, i * SteamRowHeight, listRect.width - 20f, SteamRowHeight - 8f);
            bool selected = _selectedSteam.Contains(entry.SteamId);
            GUI.Box(row, GUIContent.none, RowStyle(i, selected, row));

            bool whitelisted = Plugin.Whitelist != null && Plugin.Whitelist.Contains(entry.SteamId);
            bool blacklisted = Plugin.Blacklist != null && Plugin.Blacklist.Contains(entry.SteamId);

            string nameLabel = string.IsNullOrEmpty(entry.Name) ? unnamedText : entry.Name;

            if (DrawCheckbox(new Rect(row.x + 14f, row.y + (row.height - 22f) * 0.5f, 22f, 22f), selected))
            {
                _selectedSteam.Add(entry.SteamId);
            }
            else
            {
                _selectedSteam.Remove(entry.SteamId);
            }

            // 已在白名单里的行显示「移出」，已拉黑的行显示「解除拉黑」，其余显示加入语义
            string toggleLabel = whitelisted ? removeLabel : addLabel;
            GUIStyle toggleStyle = whitelisted ? UiSkin.ButtonDanger : UiSkin.ButtonPrimary;
            float toggleWidth = whitelisted ? removeWidth : addWidth;

            string blacklistLabel = blacklisted ? unblockLabel : blockLabel;
            GUIStyle blacklistStyle = blacklisted ? UiSkin.ButtonDanger : UiSkin.Button;
            float blacklistWidth = blacklisted ? unblockWidth : blockWidth;

            // 行尾按钮从右往左排，文字区宽度由按钮真实占位反推：文字再长也只会省略，不会压到按钮上
            Rect blacklistRect = new Rect(row.xMax - 14f - blacklistWidth, row.y + 15f, blacklistWidth, 30f);
            Rect toggleRect = new Rect(blacklistRect.x - 8f - toggleWidth, row.y + 15f, toggleWidth, 30f);
            Rect badgeRect = new Rect(toggleRect.x - 10f - _badgeWidth, row.y + (row.height - 20f) * 0.5f, _badgeWidth, 20f);
            float textWidth = Mathf.Max(80f, badgeRect.x - (row.x + 46f) - 10f);
            float idWidth = Mathf.Max(80f, row.width - 40f);

            DrawEllipsisLabel(new Rect(row.x + 46f, row.y + 6f, textWidth, 22f), nameLabel, UiSkin.Name);

            // 来源标记恒为「好友」，已随 ID 一起缓存，这里不再每帧查表
            DrawEllipsisLabel(new Rect(row.x + 46f, row.y + 30f, Mathf.Min(idWidth, textWidth), 18f), SteamIdLabel(entry.SteamId), UiSkin.Meta);

            int state = blacklisted ? 2 : whitelisted ? 1 : 0;
            GUI.Label(
                badgeRect,
                blacklisted ? _statusBlacklistedPlain : whitelisted ? _statusWhitelistedPlain : _statusOutsidePlain,
                BadgeStyleFor(state));

            if (GUI.Button(toggleRect, toggleLabel, toggleStyle))
            {
                ToggleWhitelist(entry.SteamId, entry.Name, whitelisted, PlayerRecord.SourceSteamFriend);
            }

            if (GUI.Button(blacklistRect, blacklistLabel, blacklistStyle))
            {
                BlacklistSteamEntry(entry, blacklisted);
            }
        }

        GUI.EndScrollView();
        UiSkin.PopSkin(previousSkin);
    }

    /// <summary>
    /// 设置页：把 LethalConfig 里的那些开关原样搬进面板，省得为了勾一个选项来回切界面。
    /// 按钮文字就是「名称:启用 / 名称:禁用」，点一下切换；改的是同一份 BepInEx 配置，
    /// 所以 cfg 文件会立刻写盘，LethalConfig 那边也会同步显示成一样的值。
    /// </summary>
    private void DrawSettingsTab(Rect body)
    {
        // 画布高度不再是写死的 540：分组卡片有内边距、俄文可能退成单列，内容会变高。
        // 用上一帧画到的实际高度作为本帧画布高度，滚动条长度自动跟上，最后一行不会被裁掉。
        float contentHeight = Mathf.Max(360f, _settingsContentHeight);
        Rect viewport = new Rect(body.x, body.y, body.width, body.height);
        GUISkin? previousSkin = UiSkin.PushSkin();
        _scroll = GUI.BeginScrollView(viewport, _scroll, new Rect(0f, 0f, viewport.width - 18f, contentHeight));

        Rect canvas = new Rect(0f, 0f, viewport.width - 22f, contentHeight);

        GUI.Label(
            new Rect(canvas.x, canvas.y + 2f, canvas.width, 20f),
            Loc.T("settings.intro"),
            UiSkin.Hint);

        float y = canvas.y + 32f;

        // 设置项数组只跟语言和配置绑定，面板宽度实测与这里共用同一份构建逻辑
        EnsureSettingsItems();

        (string Label, ConfigEntry<bool> Entry)[] basic = _basicItems!;
        (string Label, ConfigEntry<bool> Entry)[] advanced = _advancedItems!;

        EnsureSettingsNeedWidth();

        // 按钮文字缓存槽按绘制顺序分配，顺序与数量都固定，所以可以一直复用
        _settingsSlot = 0;

        y = DrawSettingsGroup(canvas, y, Loc.T("settings.group.basic"), basic);

        y = DrawSettingsGroup(canvas, y + 12f, Loc.T("settings.group.advanced"), advanced);

        float endY = DrawMessageGroup(canvas, y + 12f);

        _settingsContentHeight = endY + 20f;

        GUI.EndScrollView();
        UiSkin.PopSkin(previousSkin);
    }

    /// <summary>
    /// 拦截提示分组：白名单、黑名单各一条可编辑文本，被拦的玩家看到的就是这里写的话。
    /// 留空则回落到模组内置的默认提示（中英双语）。
    /// </summary>
    private float DrawMessageGroup(Rect body, float y)
    {
        const float pad = 14f;

        // 这一组也用底色卡圈起来，和上面两个开关分组在视觉上属于同一种容器
        float groupHeight = 26f + 26f + 56f + 6f + 56f + pad;
        GUI.Box(new Rect(body.x, y - 6f, body.width, groupHeight), GUIContent.none, UiSkin.GroupCard);
        GUI.Box(new Rect(body.x + 12f, y + 2f, 3f, 16f), GUIContent.none, UiSkin.AccentBar);

        GUI.Label(new Rect(body.x + pad + 6f, y, body.width - pad * 2f - 6f, 24f), Loc.T("settings.group.messages"), UiSkin.GroupTitle);
        y += 26f;

        GUI.Label(
            new Rect(body.x + pad, y, body.width - pad * 2f, 20f),
            Loc.T("messages.intro"),
            UiSkin.Hint);
        y += 26f;

        y = DrawMessageField(
            body,
            y,
            Loc.T("messages.whiteLabel"),
            "whiteRejectMessage",
            Plugin.Cfg.WhitelistRejectMessage,
            ref _whiteMessageEditing);

        return DrawMessageField(
            body,
            y + 6f,
            Loc.T("messages.blackLabel"),
            "blackRejectMessage",
            Plugin.Cfg.BlacklistRejectMessage,
            ref _blackMessageEditing);
    }

    /// <summary>
    /// 画一条可编辑的提示文本。输入过程中只写在本地缓冲里（不然每敲一个字就回写一次 cfg 文件），
    /// 回车或失去焦点时才真正写进配置，并给一句底部提示。
    /// </summary>
    private float DrawMessageField(
        Rect body,
        float y,
        string label,
        string controlName,
        ConfigEntry<string> entry,
        ref string? editing)
    {
        const float pad = 14f;
        float fieldWidth = Mathf.Max(160f, body.width - pad * 2f);

        GUI.Label(new Rect(body.x + pad, y, fieldWidth, 20f), label, UiSkin.Meta);

        string showing = editing ?? entry.Value;
        GUI.SetNextControlName(controlName);
        Rect fieldRect = new Rect(body.x + pad, y + 22f, fieldWidth, 28f);
        string typed = GUI.TextField(
            fieldRect,
            showing,
            RejectMessageMaxLength,
            UiSkin.Field);

        bool focused = GUI.GetNameOfFocusedControl() == controlName;

        // 聚焦时输入框底边亮一条琥珀线，光标在哪个框里一眼就能看见
        if (focused)
        {
            GUI.Box(new Rect(fieldRect.x, fieldRect.yMax - 2f, fieldRect.width, 2f), GUIContent.none, UiSkin.FocusLine);
        }

        Event? e = Event.current;
        bool enter = e != null
            && e.type == EventType.KeyDown
            && (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter);

        if (typed != showing)
        {
            editing = typed;
        }

        // 正在打字就只留在缓冲里；回车、或点到别处（失去焦点）再落盘
        if (focused && enter)
        {
            CommitMessage(entry, ref editing, label);
        }
        else if (!focused && editing != null)
        {
            CommitMessage(entry, ref editing, label);
        }

        return y + 56f;
    }

    /// <summary>把缓冲里的提示写进配置；清空时说明会回落到默认提示，免得玩家以为提示没生效。</summary>
    private void CommitMessage(ConfigEntry<string> entry, ref string? editing, string label)
    {
        if (editing == null)
        {
            return;
        }

        string value = editing.Trim();
        editing = null;

        if (value == entry.Value)
        {
            return;
        }

        entry.Value = value;
        LogTip(
            value.Length == 0
                ? Loc.F("messages.tip.cleared", label)
                : Loc.F("messages.tip.saved", label),
            value.Length == 0 ? WarnHex : GoodHex);
    }

    /// <summary>
    /// 构建设置页的两套开关数组（基础项 + 高级项），只在语言变化时重建一次。
    /// 面板宽度实测和设置页绘制读的是同一份数据，所以抽到这里共用：
    /// 以前数组只在 DrawSettingsTab 里建，而 ResolvePanelWidth 会先调 EnsureSettingsNeedWidth，
    /// 于是第一帧就对着 null 数组取 Length 抛空引用，整帧绘制断在那里也不刷新。
    /// </summary>
    private void EnsureSettingsItems()
    {
        if (_itemsLang == Loc.Revision && _basicItems != null && _advancedItems != null)
        {
            return;
        }

        _itemsLang = Loc.Revision;
        _basicItems = new[]
        {
            (Loc.T("cfg.recordPlayers.name"), Plugin.Cfg.RecordPlayers),
            (Loc.T("cfg.enforceWhitelist.name"), Plugin.Cfg.EnforceWhitelist),
            (Loc.T("cfg.enforceBlacklist.name"), Plugin.Cfg.EnforceBlacklist),
            (Loc.T("cfg.recordHost.name"), Plugin.Cfg.RecordHost),
            (Loc.T("cfg.notifyOnKick.name"), Plugin.Cfg.NotifyOnKick),
            (Loc.T("cfg.pauseIntercept.name"), Plugin.Cfg.PauseIntercept),
        };
        _advancedItems = new[]
        {
            (Loc.T("cfg.rejectUnidentified.name"), Plugin.Cfg.RejectUnidentified),
        };
    }

    /// <summary>
    /// 实测设置页最长的一条「名称:启用 / 名称:禁用」需要多少像素，按语言缓存一次。
    /// 两种状态都比一遍，切换开关时按钮宽度不会跟着变，两列的排版也不会因此抖动。
    /// </summary>
    private void EnsureSettingsNeedWidth()
    {
        // 先保证数组就绪，否则下面的 *_items 取值会落在 null 上
        EnsureSettingsItems();

        if (_settingsNeedLang == Loc.Revision)
        {
            return;
        }

        _settingsNeedLang = Loc.Revision;

        string on = Loc.T("settings.enabled");
        string off = Loc.T("settings.disabled");
        float widest = 0f;

        for (int pass = 0; pass < 2; pass++)
        {
            (string Label, ConfigEntry<bool> Entry)[] items = pass == 0 ? _basicItems! : _advancedItems!;
            for (int i = 0; i < items.Length; i++)
            {
                widest = Mathf.Max(widest, UiSkin.ButtonWidth(Loc.F("settings.button", items[i].Label, on), UiSkin.Button, 120f));
                widest = Mathf.Max(widest, UiSkin.ButtonWidth(Loc.F("settings.button", items[i].Label, off), UiSkin.Button, 120f));
            }
        }

        _settingsNeedWidth = widest;
    }

    /// <summary>画一个分组标题 + 下面两列排布的开关按钮；返回这一组画完后继续往下画的位置。</summary>
    private float DrawSettingsGroup(Rect body, float y, string title, (string Label, ConfigEntry<bool> Entry)[] items)
    {
        const float gap = 12f;
        const float buttonHeight = 46f;
        const float pad = 14f;

        // 两列放不下最长那条时退单列：宁可多占一行，也不让「名称:状态」被按钮边缘切掉
        float innerWidth = body.width - pad * 2f;
        bool twoColumns = (_settingsNeedWidth * 2f) + gap <= innerWidth;
        int columns = twoColumns ? 2 : 1;
        float buttonWidth = twoColumns ? (innerWidth - gap) * 0.5f : innerWidth;
        int rows = (items.Length + columns - 1) / columns;

        Rect groupRect = new Rect(
            body.x,
            y - 6f,
            body.width,
            12f + 26f + (rows * (buttonHeight + gap)) - gap + pad);
        GUI.Box(groupRect, GUIContent.none, UiSkin.GroupCard);
        GUI.Box(new Rect(groupRect.x + 12f, groupRect.y + 12f, 3f, 16f), GUIContent.none, UiSkin.AccentBar);

        GUI.Label(new Rect(body.x + pad + 6f, y, body.width - pad * 2f - 6f, 24f), title, UiSkin.GroupTitle);
        y += 30f;

        for (int i = 0; i < items.Length; i++)
        {
            int column = i % columns;
            int rowIndex = i / columns;
            Rect rect = new Rect(
                body.x + pad + (column * (buttonWidth + gap)),
                y + (rowIndex * (buttonHeight + gap)),
                buttonWidth,
                buttonHeight);

            string label = items[i].Label;
            ConfigEntry<bool> entry = items[i].Entry;
            bool enabled = entry.Value;

            // 「名称:启用/禁用」只在状态或语言变化时重拼一次，其余帧直接用上次的字符串
            TextSlot slot = _settingsSlots[_settingsSlot++ % _settingsSlots.Length];
            int labelKey = label.GetHashCode();
            if (slot.Stale(enabled ? 1 : 0, 0, labelKey))
            {
                slot.Store(
                    Loc.F("settings.button", label, Loc.T(enabled ? "settings.enabled" : "settings.disabled")),
                    enabled ? 1 : 0,
                    0,
                    labelKey);
            }

            // 按钮上直接写当前状态：启用 = 绿字，禁用 = 灰字
            Color backupColor = GUI.contentColor;
            GUI.contentColor = enabled ? GoodHex : UiSkin.TextMuted;
            bool clicked = GUI.Button(rect, slot.Text, UiSkin.Button);
            GUI.contentColor = backupColor;

            if (clicked)
            {
                SetBool(entry, !enabled, label);
            }
        }

        return y + (rows * (buttonHeight + gap)) + pad;
    }

    /// <summary>切换一项布尔配置并给一句反馈。写 ConfigEntry.Value 时 BepInEx 会立刻回写 cfg 文件。</summary>
    private void SetBool(ConfigEntry<bool> entry, bool value, string label)
    {
        if (entry.Value == value)
        {
            return;
        }

        entry.Value = value;

        // 头部还有一个「暂停名单拦截」勾选框，这里同步一下，免得它再弹一次同样的提示
        if (ReferenceEquals(entry, Plugin.Cfg.PauseIntercept))
        {
            _pauseToggleSeen = value;
        }

        LogTip(Loc.F(value ? "ui.tip.enabled" : "ui.tip.disabled", label), value ? GoodHex : WarnHex);
    }

    private void DrawLobbyTab(Rect body)
    {
        // 顶部：拉黑原因输入条（写成一条，拉黑时一起存档）
        // 标签和右侧说明都按当前语言实测宽度，输入框吃掉中间剩下的空间，五语都不会互相压
        float reasonLabelWidth = Mathf.Max(96f, UiSkin.TextWidth(Loc.T("lobby.reasonLabel"), UiSkin.Meta));
        float reasonHintWidth = Mathf.Max(120f, UiSkin.TextWidth(Loc.T("lobby.reasonHint"), UiSkin.Meta));
        float reasonFieldWidth = Mathf.Max(160f, body.width - reasonLabelWidth - reasonHintWidth - 44f);

        GUI.Label(new Rect(body.x, body.y + 6f, reasonLabelWidth, 20f), Loc.T("lobby.reasonLabel"), UiSkin.Meta);
        _blacklistReason = GUI.TextField(
            new Rect(body.x + reasonLabelWidth + 10f, body.y + 2f, reasonFieldWidth, 28f),
            _blacklistReason,
            ReasonMaxLength,
            UiSkin.Field);
        GUI.Label(new Rect(body.xMax - reasonHintWidth, body.y + 6f, reasonHintWidth, 20f), Loc.T("lobby.reasonHint"), UiSkin.Meta);

        Rect listRect = new Rect(body.x, body.y + 40f, body.width, body.height - 40f);
        IReadOnlyList<LobbyPlayer> players = LobbyService.Players;

        if (players.Count == 0)
        {
            DrawEmptyState(
                listRect,
                LobbyService.IsHosting ? Loc.T("lobby.empty.hosting") : Loc.T("lobby.empty.notHosting"));
            return;
        }

        // 行内三个按钮先按语言量好（常态与二次确认态取更宽的那个），倒计时切换文案时按钮不会忽然变宽
        // 文案同样只取决于语言，先取到变量里，行循环里只做选择不再查表
        string addText = Loc.T("btn.addWhitelist");
        string removeText = Loc.T("btn.removeWhitelist");
        string kickText = Loc.T("btn.kick");
        string kickConfirmText = Loc.T("btn.kickConfirm");
        string blockText = Loc.T("btn.blacklist");
        string blockConfirmText = Loc.T("btn.blacklistConfirm");
        string unnamedText = Loc.T("lobby.name.unnamed");

        float toggleWidth = Mathf.Max(
            UiSkin.ButtonWidth(addText, UiSkin.ButtonPrimary, 112f),
            UiSkin.ButtonWidth(removeText, UiSkin.ButtonDanger, 112f));
        float kickWidth = Mathf.Max(
            UiSkin.ButtonWidth(kickText, UiSkin.Button, 64f),
            UiSkin.ButtonWidth(kickConfirmText, UiSkin.ButtonDanger, 64f));
        float blacklistWidth = Mathf.Max(
            UiSkin.ButtonWidth(blockText, UiSkin.Button, 88f),
            UiSkin.ButtonWidth(blockConfirmText, UiSkin.ButtonDanger, 88f));

        float contentHeight = players.Count * LobbyRowHeight;
        GUISkin? previousSkin = UiSkin.PushSkin();
        _scroll = GUI.BeginScrollView(listRect, _scroll, new Rect(0f, 0f, listRect.width - 18f, contentHeight));

        // 只画滚动窗口里的行，每行坐标和内容高度都不变，滚动条与布局完全一致
        VisibleRows(_scroll, listRect, LobbyRowHeight, players.Count, out int firstRow, out int lastRow);
        for (int i = firstRow; i <= lastRow; i++)
        {
            LobbyPlayer player = players[i];
            Rect row = new Rect(0f, i * LobbyRowHeight, listRect.width - 20f, LobbyRowHeight - 8f);
            GUI.Box(row, GUIContent.none, RowStyle(i, false, row));

            bool whitelisted = Plugin.Whitelist != null && Plugin.Whitelist.Contains(player.SteamId);
            bool blacklisted = Plugin.Blacklist != null && Plugin.Blacklist.Contains(player.SteamId);

            string nameLabel = string.IsNullOrEmpty(player.Name) ? unnamedText : player.Name;
            if (player.IsHost)
            {
                nameLabel += _tagHost;
            }
            else if (player.IsLocal)
            {
                nameLabel += _tagLocal;
            }

            // 行尾按钮从右往左排：状态胶囊与文字区的位置都由按钮真实占位反推，不再写死 470/448 这类偏移
            Rect blacklistRect = new Rect(row.xMax - 14f - blacklistWidth, row.y + 14f, blacklistWidth, 30f);
            Rect kickRect = new Rect(blacklistRect.x - 8f - kickWidth, row.y + 14f, kickWidth, 30f);
            Rect toggleRect = new Rect(kickRect.x - 8f - toggleWidth, row.y + 14f, toggleWidth, 30f);
            Rect badgeRect = new Rect(toggleRect.x - 10f - _badgeWidth, row.y + (row.height - 20f) * 0.5f, _badgeWidth, 20f);
            float textWidth = Mathf.Max(80f, badgeRect.x - (row.x + 16f) - 10f);

            DrawEllipsisLabel(new Rect(row.x + 16f, row.y + 8f, textWidth, 22f), nameLabel, UiSkin.Name);

            // 行尾小标记：这份列表不做任何过滤（活着的、死了的、游戏里被隐藏的都列出来），
            // 只用标记说明"他在游戏里是不是看不到"。
            int markFlags = LobbyMarkFlags(player);
            string marks = BuildLobbyMarks(markFlags);
            string idLabel = player.SteamId == 0UL
                ? Loc.T("lobby.steamid.pending")
                : LobbyIdLabel(player.SteamId, markFlags, marks);

            DrawEllipsisLabel(new Rect(row.x + 16f, row.y + 32f, textWidth, 18f), idLabel, UiSkin.Meta);

            GUI.Label(
                badgeRect,
                blacklisted ? _statusBlacklistedPlain : whitelisted ? _statusWhitelistedPlain : _statusOutsidePlain,
                BadgeStyleFor(blacklisted ? 2 : whitelisted ? 1 : 0));

            string toggleLabel = whitelisted ? removeText : addText;
            if (GUI.Button(toggleRect, toggleLabel, whitelisted ? UiSkin.ButtonDanger : UiSkin.ButtonPrimary))
            {
                ToggleWhitelist(player.SteamId, player.Name, whitelisted, PlayerRecord.SourceManual);
            }

            if (player.IsLocal)
            {
                continue; // 自己那行不摆踢人和拉黑按钮，免得手滑
            }

            bool pending = _kickConfirmSteamId == player.SteamId && Time.unscaledTime < _kickConfirmUntil;
            bool canKick = player.Controller != null && LobbyService.IsHosting;

            if (canKick)
            {
                string kickLabel = pending ? kickConfirmText : kickText;
                if (GUI.Button(kickRect, kickLabel, pending ? UiSkin.ButtonDanger : UiSkin.Button))
                {
                    if (!pending)
                    {
                        _kickConfirmSteamId = player.SteamId;
                        _kickConfirmUntil = Time.unscaledTime + 3f;
                        LogTip(Loc.F("lobby.tip.kickConfirm", player.Name), WarnHex);
                    }
                    else
                    {
                        _kickConfirmSteamId = 0UL;
                        if (LobbyService.TryKick(player.Controller, out string reason))
                        {
                            LogTip(Loc.F("lobby.tip.kickSuccess", player.Name, reason), GoodHex);
                            LobbyService.Notify(Loc.T("notify.title.whitelist"), Loc.F("notify.kickBody", player.Name));
                            LobbyService.ForceRefresh();
                        }
                        else
                        {
                            LogTip(reason, WarnHex);
                        }
                    }
                }
            }

            bool blacklistPending = _blacklistConfirmSteamId == player.SteamId && Time.unscaledTime < _blacklistConfirmUntil;
            string blacklistLabel = blacklistPending ? blockConfirmText : blockText;

            if (GUI.Button(blacklistRect, blacklistLabel, blacklistPending ? UiSkin.ButtonDanger : UiSkin.Button))
            {
                if (player.SteamId == 0UL)
                {
                    LogTip(Loc.T("lobby.tip.noSteamId"), WarnHex);
                }
                else if (!blacklistPending)
                {
                    _blacklistConfirmSteamId = player.SteamId;
                    _blacklistConfirmUntil = Time.unscaledTime + 3f;
                    string why = _blacklistReason.Trim();
                    LogTip(
                        Loc.F("lobby.tip.blacklistConfirm", player.Name, why.Length == 0 ? string.Empty : Loc.F("lobby.tip.blacklistReasonPart", why)),
                        WarnHex);
                }
                else
                {
                    _blacklistConfirmSteamId = 0UL;
                    BlacklistPlayer(player);
                }
            }
        }

        GUI.EndScrollView();
        UiSkin.PopSkin(previousSkin);
    }

    /// <summary>
    /// 房间内玩家行尾的标记。
    /// 这一行列表不做任何过滤：活着的人、已经死亡的人、以及游戏列表里被隐藏的人都会列出来，
    /// 这里只负责说清楚"游戏里为什么看不到他"，方便房主判断该不该处理。
    /// </summary>
    /// <summary>三个布尔量打成一个 0~7 的标记位，供标记文案与 ID 标签缓存复用。</summary>
    private static int LobbyMarkFlags(LobbyPlayer player)
    {
        int flags = 0;
        if (!player.InGameListVisible)
        {
            flags |= 1;
        }

        if (player.NameHidden)
        {
            flags |= 2;
        }

        if (player.IsDead)
        {
            flags |= 4;
        }

        return flags;
    }

    private string BuildLobbyMarks(int flags)
    {
        // 三个布尔量只有 8 种组合，换语言时才重算这 8 条，其余帧直接命中缓存：
        // 原来每行每帧都要新建 List、拼 format、再 Join 一次。
        if (_marksLang != Loc.Revision)
        {
            _marksLang = Loc.Revision;
            _markHiddenList = Loc.F("mark.hiddenList", WarnHtml);
            _markNameHidden = Loc.F("mark.nameHidden", WarnHtml);
            _markDead = Loc.F("mark.dead", MutedHtml);
            _markSep = Loc.T("mark.sep");

            for (int i = 0; i < _marksCache.Length; i++)
            {
                _marksCache[i] = null;
            }
        }

        string? cached = _marksCache[flags];
        if (cached != null)
        {
            return cached;
        }

        switch (flags)
        {
            case 0:
                cached = string.Empty;
                break;
            case 1:
                cached = _markHiddenList;
                break;
            case 2:
                cached = _markNameHidden;
                break;
            case 3:
                cached = _markHiddenList + _markSep + _markNameHidden;
                break;
            case 4:
                cached = _markDead;
                break;
            case 5:
                cached = _markHiddenList + _markSep + _markDead;
                break;
            case 6:
                cached = _markNameHidden + _markSep + _markDead;
                break;
            default:
                cached = _markHiddenList + _markSep + _markNameHidden + _markSep + _markDead;
                break;
        }

        _marksCache[flags] = cached;
        return cached;
    }

    private void DrawRecordTab(Rect body)
    {
        FilterRecords();
        if (string.IsNullOrEmpty(_search))
        {
            int total = Plugin.Players?.Count ?? 0;
            if (_recordCount.Stale(total))
            {
                _recordCount.Store(Loc.F("records.count.all", total), total);
            }
        }
        else if (_recordCount.Stale(_filtered.Count, 1))
        {
            _recordCount.Store(Loc.F("records.count.match", _filtered.Count), _filtered.Count, 1);
        }

        // 右侧计数先量出来占位，搜索框只能用到它的左边，两者不会互相压
        float countWidth = Mathf.Max(150f, UiSkin.ButtonWidth(_recordCount.Text, UiSkin.Meta, 150f, 4f));
        float countX = body.xMax - countWidth;
        float searchWidth = Mathf.Clamp(body.width * 0.36f, 220f, Mathf.Max(220f, countX - body.x - 120f));

        Rect searchRect = new Rect(body.x, body.y, searchWidth, 32f);
        _search = GUI.TextField(searchRect, _search, 40, UiSkin.Field);

        if (!string.IsNullOrEmpty(_search))
        {
            float clearWidth = UiSkin.ButtonWidth(Loc.T("records.clear"), UiSkin.Button, 52f);
            if (GUI.Button(new Rect(searchRect.xMax + 8f, body.y + 3f, clearWidth, 26f), Loc.T("records.clear"), UiSkin.Button))
            {
                _search = string.Empty;
            }
        }

        GUI.Label(new Rect(countX, body.y + 6f, countWidth, 20f), _recordCount.Text, UiSkin.Meta);

        Rect listRect = new Rect(body.x, body.y + 78f, body.width, body.height - 78f);

        DrawRecordBar(new Rect(body.x, body.y + 44f, body.width, 26f));

        if (_filtered.Count == 0)
        {
            DrawEmptyState(
                listRect,
                string.IsNullOrEmpty(_search) ? Loc.T("records.empty.none") : Loc.T("records.empty.noMatch"));
            return;
        }

        float contentHeight = _filtered.Count * RecordRowHeight;
        GUISkin? previousSkin = UiSkin.PushSkin();
        _scroll = GUI.BeginScrollView(listRect, _scroll, new Rect(0f, 0f, listRect.width - 18f, contentHeight));

        // 只画滚动窗口里的行，行坐标与内容高度保持不变，滚动条长度与手感完全一致
        VisibleRows(_scroll, listRect, RecordRowHeight, _filtered.Count, out int firstRow, out int lastRow);

        // 行内按钮文案与宽度只取决于语言，跟具体是哪一行无关：循环外量一次，
        // 别让每行每帧都去查表 + 重新算宽度（CalcSize 是整条绘制路径里最贵的一环）
        string addLabel = Loc.T("btn.addWhitelist");
        float addWidth = UiSkin.ButtonWidth(addLabel, UiSkin.ButtonPrimary, 112f);
        string removeLabel = Loc.T("btn.removeWhitelist");
        float removeWidth = UiSkin.ButtonWidth(removeLabel, UiSkin.ButtonDanger, 112f);
        string blockLabel = Loc.T("btn.blacklist");
        float blockWidth = UiSkin.ButtonWidth(blockLabel, UiSkin.Button, 96f);
        string unblockLabel = Loc.T("btn.inBlacklist");
        float unblockWidth = UiSkin.ButtonWidth(unblockLabel, UiSkin.ButtonDanger, 96f);

        for (int i = firstRow; i <= lastRow; i++)
        {
            PlayerRecord record = _filtered[i];
            Rect row = new Rect(0f, i * RecordRowHeight, listRect.width - 20f, RecordRowHeight - 8f);
            bool selected = _selectedRecords.Contains(record.SteamId);
            GUI.Box(row, GUIContent.none, RowStyle(i, selected, row));

            bool whitelisted = Plugin.Whitelist != null && Plugin.Whitelist.Contains(record.SteamId);
            bool blacklisted = Plugin.Blacklist != null && Plugin.Blacklist.Contains(record.SteamId);

            if (DrawCheckbox(new Rect(row.x + 14f, row.y + (row.height - 22f) * 0.5f, 22f, 22f), selected))
            {
                _selectedRecords.Add(record.SteamId);
            }
            else
            {
                _selectedRecords.Remove(record.SteamId);
            }

            // 行内两个按钮的宽度已在循环外量好，这里只按状态选文案与样式
            string toggleLabel = whitelisted ? removeLabel : addLabel;
            GUIStyle toggleStyle = whitelisted ? UiSkin.ButtonDanger : UiSkin.ButtonPrimary;
            float toggleWidth = whitelisted ? removeWidth : addWidth;

            string blacklistLabel = blacklisted ? unblockLabel : blockLabel;
            GUIStyle blacklistStyle = blacklisted ? UiSkin.ButtonDanger : UiSkin.Button;
            float blacklistWidth = blacklisted ? unblockWidth : blockWidth;

            Rect blacklistRect = new Rect(row.xMax - 14f - blacklistWidth, row.y + 19f, blacklistWidth, 30f);
            Rect toggleRect = new Rect(blacklistRect.x - 8f - toggleWidth, row.y + 19f, toggleWidth, 30f);
            float textWidth = Mathf.Max(80f, toggleRect.x - (row.x + 46f) - 12f);

            DrawEllipsisLabel(new Rect(row.x + 46f, row.y + 8f, textWidth, 22f), record.Name, UiSkin.Name);
            DrawEllipsisLabel(new Rect(row.x + 46f, row.y + 32f, textWidth, 18f), RecordIdLabel(record.SteamId, blacklisted), UiSkin.Meta);

            GUI.Label(new Rect(row.x + 46f, row.y + 50f, textWidth, 18f), RecordDetail(record), UiSkin.Meta);

            if (GUI.Button(toggleRect, toggleLabel, toggleStyle))
            {
                ToggleWhitelist(record.SteamId, record.Name, whitelisted, PlayerRecord.SourceManual);
            }

            if (GUI.Button(blacklistRect, blacklistLabel, blacklistStyle))
            {
                AddBlacklistRecord(record, blacklisted);
            }
        }

        GUI.EndScrollView();
        UiSkin.PopSkin(previousSkin);
    }

    // ─────────────────────────── 多选与批量操作 ───────────────────────────

    /// <summary>
    /// 多选工具条左半边：全选 / 取消全选 + 已选人数。返回右半边可以从哪里开始往左排按钮。
    /// </summary>
    private float DrawSelectCluster(Rect bar, HashSet<ulong> selected, IReadOnlyList<ulong> visibleIds)
    {
        const float gap = 8f;

        bool allSelected = visibleIds.Count > 0;
        for (int i = 0; i < visibleIds.Count; i++)
        {
            if (!selected.Contains(visibleIds[i]))
            {
                allSelected = false;
                break;
            }
        }

        // 宽度按实测字宽算：俄文的「Снять выбор」比「Выбрать все」长不少，88f 这种硬编码一定会裁字
        string allLabel = allSelected ? Loc.T("select.none") : Loc.T("select.all");
        float allWidth = UiSkin.ButtonWidth(allLabel, UiSkin.Button, 84f);
        if (GUI.Button(new Rect(bar.x, bar.y, allWidth, 26f), allLabel, UiSkin.Button))
        {
            if (allSelected)
            {
                selected.Clear();
            }
            else
            {
                for (int i = 0; i < visibleIds.Count; i++)
                {
                    selected.Add(visibleIds[i]);
                }
            }
        }

        if (_selectCount.Stale(selected.Count))
        {
            _selectCount.Store(Loc.F("select.count", selected.Count), selected.Count);
        }

        // 计数区按"人数上限"的文案量一次宽度，勾选人数变化时右侧按钮不会左右跳
        // 这条文案只跟语言有关（999 是个固定占位上限），换语言才重算，其余帧不碰 Loc.F
        if (_selectCountWidthLang != Loc.Revision)
        {
            _selectCountWidthLang = Loc.Revision;
            _selectCountWidth = Mathf.Max(120f, UiSkin.ButtonWidth(Loc.F("select.count", 999), UiSkin.Meta, 120f, 4f));
        }

        float countWidth = _selectCountWidth;
        GUI.Label(new Rect(bar.x + allWidth + gap, bar.y + 4f, countWidth, 20f), _selectCount.Text, UiSkin.Meta);
        return bar.x + allWidth + gap + countWidth + 6f;
    }

    /// <summary>
    /// 从右往左排一个按钮，返回是否被按下。
    /// 宽度不再由调用方拍数字，而是按文字实测；left 是左边不能越过的边界（全选/已选人数区块的右沿），
    /// 剩余空间不够时先换小字号 style，再不够才压缩宽度，保证「批量加入白名单」这类长文案不裁字。
    /// </summary>
    private static bool BarButton(ref float right, Rect bar, float left, string label, GUIStyle style)
    {
        GUIStyle use = style;
        float width = UiSkin.ButtonWidth(label, style, 76f, 10f);
        float room = right - 4f - left;

        if (width > room)
        {
            use = UiSkin.SmallOf(style);
            float small = UiSkin.ButtonWidth(label, use, 60f, 8f);
            width = small <= room ? small : Mathf.Max(56f, room);
        }

        Rect rect = new Rect(right - width, bar.y, width, 26f);
        right -= width + 4f;
        return GUI.Button(rect, label, use);
    }

    /// <summary>
    /// 行底色：勾选过的行整行高亮，鼠标悬停的行提亮一档，其余沿用奇偶交替。
    /// 传 row 进来是为了判断悬停，之前整行只有勾选态，鼠标划过去没有任何反馈。
    /// </summary>
    private static GUIStyle RowStyle(int index, bool selected, Rect row)
    {
        if (selected)
        {
            return UiSkin.RowCardSelected;
        }

        if (row.Contains(Event.current.mousePosition))
        {
            return UiSkin.RowCardHot;
        }

        return (index % 2 == 0) ? UiSkin.RowCard : UiSkin.RowCardAlt;
    }

    /// <summary>
    /// 单行文字标签：宽度不够就按实测收敛成「…」，鼠标悬停时在光标旁浮出完整内容。
    /// 长昵称（Steam 名字可以到 32 个全角字符）不会再把右侧按钮顶开或直接压上去。
    /// </summary>
    private void DrawEllipsisLabel(Rect rect, string text, GUIStyle style)
    {
        string shown = UiSkin.Ellipsis(text, style, rect.width);
        GUI.Label(rect, shown, style);
        if (!ReferenceEquals(shown, text) && rect.Contains(Event.current.mousePosition))
        {
            _hoverTip = text;
            _hoverTipPos = Event.current.mousePosition;
        }
    }

    /// <summary>
    /// 空列表统一走这张卡片：居中一块圆角底 + 一条琥珀强调条 + 说明文字，
    /// 之前空列表只有一行灰字飘在列表中间，看着像界面没画出来。
    /// </summary>
    private static void DrawEmptyState(Rect area, string text)
    {
        float width = Mathf.Min(
            Mathf.Max(200f, area.width - 40f),
            Mathf.Max(260f, UiSkin.TextWidth(text, UiSkin.Hint) + 64f));
        const float height = 76f;

        Rect card = new Rect(
            area.x + ((area.width - width) * 0.5f),
            area.y + Mathf.Max(12f, Mathf.Min(area.height - height, area.height * 0.32f)),
            width,
            height);

        GUI.Box(card, GUIContent.none, UiSkin.GroupCard);
        GUI.Box(new Rect(card.x + 14f, card.y + 1f, 3f, card.height - 2f), GUIContent.none, UiSkin.AccentBar);
        GUI.Label(new Rect(card.x + 26f, card.y + 14f, card.width - 42f, card.height - 26f), text, UiSkin.Hint);
    }

    /// <summary>
    /// 悬停提示：文字被省略时在光标右下方浮出完整内容，画在最后一步，保证盖在行与页脚之上。
    /// 用完即清，鼠标移开下一帧自然消失。
    /// </summary>
    private void DrawHoverTip(float viewWidth, float viewHeight)
    {
        if (_hoverTip == null)
        {
            return;
        }

        string text = _hoverTip;
        _hoverTip = null;

        GUIContent content = new GUIContent(text);
        float width = Mathf.Min(560f, Mathf.Max(160f, UiSkin.TextWidth(text, UiSkin.TipText) + 26f));
        float height = UiSkin.TipText.CalcHeight(content, width - 24f) + 16f;

        float x = Mathf.Clamp(_hoverTipPos.x + 14f, 8f, Mathf.Max(8f, viewWidth - width - 8f));
        float y = Mathf.Clamp(_hoverTipPos.y + 16f, 8f, Mathf.Max(8f, viewHeight - height - 8f));

        Rect rect = new Rect(x, y, width, height);
        GUI.Box(rect, GUIContent.none, UiSkin.Panel);
        GUI.Box(new Rect(rect.x + 1f, rect.y + 1f, rect.width - 2f, 1f), GUIContent.none, UiSkin.AccentBar);
        GUI.Label(new Rect(rect.x + 12f, rect.y + 8f, rect.width - 24f, rect.height - 16f), text, UiSkin.TipText);
    }

    /// <summary>
    /// 行内方形勾选框：未选是描边空框，已选实心加对勾，鼠标悬停描边转强调色。
    /// 之前用的是 GUI.Toggle + UiSkin.Field，而 Field 根本没有"选中"那套视觉状态，
    /// 勾没勾长得一样，这也是"勾选不明显"的直接原因。
    /// 尺寸与坐标由调用方给（22x22），行高和整体布局不动。
    /// </summary>
    private static bool DrawCheckbox(Rect rect, bool selected)
    {
        bool hot = !selected && rect.Contains(Event.current.mousePosition);
        GUI.Box(rect, GUIContent.none, selected ? UiSkin.CheckBoxOn : (hot ? UiSkin.CheckBoxHot : UiSkin.CheckBox));

        if (selected)
        {
            GUI.DrawTexture(
                new Rect(rect.x + 4f, rect.y + 4f, rect.width - 8f, rect.height - 8f),
                UiSkin.CheckMark,
                ScaleMode.ScaleToFit);
        }

        if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && rect.Contains(Event.current.mousePosition))
        {
            Event.current.Use();
            return !selected;
        }

        return selected;
    }

    /// <summary>已记录玩家页的工具条：多选 + 四个批量动作 + 一键清空白名单。</summary>
    private void DrawRecordBar(Rect bar)
    {
        _visibleIds.Clear();
        for (int i = 0; i < _filtered.Count; i++)
        {
            _visibleIds.Add(_filtered[i].SteamId);
        }

        float left = DrawSelectCluster(bar, _selectedRecords, _visibleIds);

        float right = bar.xMax;
        if (BarButton(ref right, bar, left, ClearWhitelistLabel(), UiSkin.ButtonDanger))
        {
            RequestClearWhitelist();
        }

        if (BarButton(ref right, bar, left, Loc.T("batch.black.remove"), UiSkin.Button))
        {
            BatchRemoveBlacklist(CollectRecordSelection());
        }

        if (BarButton(ref right, bar, left, Loc.T("batch.black.add"), UiSkin.Button))
        {
            BatchAddBlacklist(CollectRecordSelection(), PlayerRecord.SourceManual);
        }

        if (BarButton(ref right, bar, left, Loc.T("batch.white.remove"), UiSkin.Button))
        {
            BatchRemoveWhitelist(CollectRecordSelection());
        }

        if (BarButton(ref right, bar, left, Loc.T("batch.white.add"), UiSkin.Button))
        {
            BatchAddWhitelist(CollectRecordSelection(), PlayerRecord.SourceManual);
        }
    }

    /// <summary>Steam 好友页的工具条：多选 + 四个批量动作，想处理一批人就靠这里。</summary>
    private void DrawSteamBar(Rect bar)
    {
        IReadOnlyList<SteamSocialEntry> entries = SteamSocial.Entries;
        _visibleIds.Clear();
        for (int i = 0; i < entries.Count; i++)
        {
            _visibleIds.Add(entries[i].SteamId);
        }

        float left = DrawSelectCluster(bar, _selectedSteam, _visibleIds);

        float right = bar.xMax;
        if (BarButton(ref right, bar, left, Loc.T("batch.black.remove"), UiSkin.Button))
        {
            BatchRemoveBlacklist(CollectSteamSelection());
        }

        if (BarButton(ref right, bar, left, Loc.T("batch.black.add"), UiSkin.Button))
        {
            BatchAddBlacklist(CollectSteamSelection(), PlayerRecord.SourceSteamFriend);
        }

        if (BarButton(ref right, bar, left, Loc.T("batch.white.remove"), UiSkin.Button))
        {
            BatchRemoveWhitelist(CollectSteamSelection());
        }

        if (BarButton(ref right, bar, left, Loc.T("batch.white.add"), UiSkin.Button))
        {
            BatchAddWhitelist(CollectSteamSelection(), PlayerRecord.SourceSteamFriend);
        }
    }

    /// <summary>黑名单页的工具条：多选 + 批量解除 + 一键清空黑名单。</summary>
    private void DrawBlacklistBar(Rect bar)
    {
        IReadOnlyList<BlacklistEntry>? entries = Plugin.Blacklist?.Entries;
        _visibleIds.Clear();
        if (entries != null)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                _visibleIds.Add(entries[i].SteamId);
            }
        }

        float left = DrawSelectCluster(bar, _selectedBlacklist, _visibleIds);

        float right = bar.xMax;
        if (BarButton(ref right, bar, left, ClearBlacklistLabel(), UiSkin.ButtonDanger))
        {
            RequestClearBlacklist();
        }

        if (BarButton(ref right, bar, left, Loc.T("batch.black.remove"), UiSkin.Button))
        {
            BatchRemoveBlacklist(CollectBlacklistSelection());
        }
    }

    private string ClearWhitelistLabel()
    {
        float left = _clearWhitelistUntil - Time.realtimeSinceStartup;
        if (left > 0f)
        {
            // 倒计时文案每秒只变一次，同数值的帧直接复用上次拼好的字符串
            int seconds = Mathf.CeilToInt(left);
            if (_whiteClearLabel.Stale(seconds, 1))
            {
                _whiteClearLabel.Store(Loc.F("clear.button.white.pending", seconds), seconds, 1);
            }
        }
        else if (_whiteClearLabel.Stale(0, 0))
        {
            _whiteClearLabel.Store(Loc.T("clear.button.white"), 0, 0);
        }

        return _whiteClearLabel.Text;
    }

    private string ClearBlacklistLabel()
    {
        float left = _clearBlacklistUntil - Time.realtimeSinceStartup;
        if (left > 0f)
        {
            int seconds = Mathf.CeilToInt(left);
            if (_blackClearLabel.Stale(seconds, 1))
            {
                _blackClearLabel.Store(Loc.F("clear.button.black.pending", seconds), seconds, 1);
            }
        }
        else if (_blackClearLabel.Stale(0, 0))
        {
            _blackClearLabel.Store(Loc.T("clear.button.black"), 0, 0);
        }

        return _blackClearLabel.Text;
    }

    private List<(ulong SteamId, string? Name)> CollectRecordSelection()
    {
        List<(ulong SteamId, string? Name)> items = new List<(ulong, string?)>();
        for (int i = 0; i < _filtered.Count; i++)
        {
            PlayerRecord record = _filtered[i];
            if (_selectedRecords.Contains(record.SteamId))
            {
                items.Add((record.SteamId, record.Name));
            }
        }

        return items;
    }

    private List<(ulong SteamId, string? Name)> CollectSteamSelection()
    {
        List<(ulong SteamId, string? Name)> items = new List<(ulong, string?)>();
        IReadOnlyList<SteamSocialEntry> entries = SteamSocial.Entries;
        for (int i = 0; i < entries.Count; i++)
        {
            SteamSocialEntry entry = entries[i];
            if (_selectedSteam.Contains(entry.SteamId))
            {
                items.Add((entry.SteamId, entry.Name));
            }
        }

        return items;
    }

    private List<(ulong SteamId, string? Name)> CollectBlacklistSelection()
    {
        List<(ulong SteamId, string? Name)> items = new List<(ulong, string?)>();
        IReadOnlyList<BlacklistEntry>? entries = Plugin.Blacklist?.Entries;
        if (entries == null)
        {
            return items;
        }

        for (int i = 0; i < entries.Count; i++)
        {
            BlacklistEntry entry = entries[i];
            if (_selectedBlacklist.Contains(entry.SteamId))
            {
                items.Add((entry.SteamId, entry.Name));
            }
        }

        return items;
    }

    private static List<ulong> IdsOf(IReadOnlyList<(ulong SteamId, string? Name)> items)
    {
        List<ulong> ids = new List<ulong>(items.Count);
        for (int i = 0; i < items.Count; i++)
        {
            ids.Add(items[i].SteamId);
        }

        return ids;
    }

    /// <summary>批量加入白名单：只落盘一次；成功后再把整批人同步进玩家记录（也只落盘一次）。</summary>
    private void BatchAddWhitelist(List<(ulong SteamId, string? Name)> items, string sourceKey)
    {
        WhitelistStore? store = Plugin.Whitelist;
        if (store == null)
        {
            LogTip(Loc.T("batch.failed"), WarnHex);
            return;
        }

        if (items.Count == 0)
        {
            LogTip(Loc.T("batch.empty"), WarnHex);
            return;
        }

        int added = store.AddMany(items);
        ClearSelections();

        if (store.LastSaveError != null)
        {
            LogTip(Loc.T("batch.failed"), WarnHex);
            return;
        }

        // 名单落了盘，玩家记录也要跟着落盘，否则「已记录玩家」页看不到这批人
        RememberPlayers(items, sourceKey);
        LogTip(Loc.F("batch.white.add.done", added, items.Count - added), GoodHex);
    }

    /// <summary>批量移出白名单：只落盘一次。</summary>
    private void BatchRemoveWhitelist(List<(ulong SteamId, string? Name)> items)
    {
        WhitelistStore? store = Plugin.Whitelist;
        if (store == null)
        {
            LogTip(Loc.T("batch.failed"), WarnHex);
            return;
        }

        if (items.Count == 0)
        {
            LogTip(Loc.T("batch.empty"), WarnHex);
            return;
        }

        List<ulong> ids = IdsOf(items);
        int removed = store.RemoveMany(ids);

        // 批量移出白名单也是「用户主动移出」，同样把已记录玩家里的条目一并删掉
        if (removed > 0)
        {
            ForgetPlayers(ids);
        }

        ClearSelections();
        LogTip(Loc.F("batch.white.remove.done", removed, ids.Count - removed), GoodHex);
    }

    /// <summary>
    /// 批量拉黑：黑名单写一次盘、顺带把这些人从白名单里剔掉（白名单文件也写一次）。
    /// 两个名单是两个文件，跨文件做不到「一次落盘」，这里保证每个文件各自只写一次。
    /// </summary>
    private void BatchAddBlacklist(List<(ulong SteamId, string? Name)> items, string sourceKey)
    {
        BlacklistStore? blacklist = Plugin.Blacklist;
        if (blacklist == null)
        {
            LogTip(Loc.T("batch.failed"), WarnHex);
            return;
        }

        if (items.Count == 0)
        {
            LogTip(Loc.T("batch.empty"), WarnHex);
            return;
        }

        int added = blacklist.AddMany(items, Loc.T("batch.black.reason"));
        int whiteRemoved = Plugin.Whitelist != null ? Plugin.Whitelist.RemoveMany(IdsOf(items)) : 0;

        // 拉黑的人也得进玩家记录：拉黑页只认 blacklist.txt，但「已记录玩家」页只认 playerlist.txt
        RememberPlayers(items, sourceKey);
        ClearSelections();
        LogTip(Loc.F("batch.black.add.done", added, items.Count - added, whiteRemoved), GoodHex);
    }

    /// <summary>批量解除拉黑：只落盘一次。</summary>
    private void BatchRemoveBlacklist(List<(ulong SteamId, string? Name)> items)
    {
        BlacklistStore? blacklist = Plugin.Blacklist;
        if (blacklist == null)
        {
            LogTip(Loc.T("batch.failed"), WarnHex);
            return;
        }

        if (items.Count == 0)
        {
            LogTip(Loc.T("batch.empty"), WarnHex);
            return;
        }

        List<ulong> ids = IdsOf(items);
        int removed = blacklist.RemoveMany(ids);
        ClearSelections();
        LogTip(Loc.F("batch.black.remove.done", removed, ids.Count - removed), GoodHex);
    }

    /// <summary>待确认态超时自动取消：把过期的截止时间清零，按钮文字随之回到普通态。</summary>
    private void SweepClearConfirms()
    {
        float now = Time.realtimeSinceStartup;

        if (_clearWhitelistUntil > 0f && now > _clearWhitelistUntil)
        {
            _clearWhitelistUntil = 0f;
        }

        if (_clearBlacklistUntil > 0f && now > _clearBlacklistUntil)
        {
            _clearBlacklistUntil = 0f;
        }
    }

    /// <summary>名单被清空或条目被别处删掉之后，把不存在的勾选剔掉，免得「已选 N 人」虚高。</summary>
    private void PruneSelections()
    {
        // 名单/记录没变过就不用再整表扫一遍：三个源各自记一个版本号，只有变了的那个才重算交集。
        int recordsRev = Plugin.Players?.Revision ?? 0;
        if (_selectedRecords.Count > 0 && _prunePlayersRev != recordsRev)
        {
            IReadOnlyList<PlayerRecord>? records = Plugin.Players?.Records;
            _scratchIds.Clear();
            if (records != null)
            {
                for (int i = 0; i < records.Count; i++)
                {
                    _scratchIds.Add(records[i].SteamId);
                }
            }

            _selectedRecords.IntersectWith(_scratchIds);
            _prunePlayersRev = recordsRev;
        }

        int blacklistRev = Plugin.Blacklist?.Revision ?? 0;
        if (_selectedBlacklist.Count > 0 && _pruneBlacklistRev != blacklistRev)
        {
            IReadOnlyList<BlacklistEntry>? entries = Plugin.Blacklist?.Entries;
            _scratchIds.Clear();
            if (entries != null)
            {
                for (int i = 0; i < entries.Count; i++)
                {
                    _scratchIds.Add(entries[i].SteamId);
                }
            }

            _selectedBlacklist.IntersectWith(_scratchIds);
            _pruneBlacklistRev = blacklistRev;
        }

        int steamRev = SteamSocial.Revision;
        if (_selectedSteam.Count > 0 && _pruneSteamRev != steamRev)
        {
            IReadOnlyList<SteamSocialEntry> steam = SteamSocial.Entries;
            _scratchIds.Clear();
            for (int i = 0; i < steam.Count; i++)
            {
                _scratchIds.Add(steam[i].SteamId);
            }

            _selectedSteam.IntersectWith(_scratchIds);
            _pruneSteamRev = steamRev;
        }
    }

    private void ClearSelections()
    {
        _selectedRecords.Clear();
        _selectedBlacklist.Clear();
        _selectedSteam.Clear();

        // 勾选清空后把版本号置失效，下次有人被勾上时重新裁一遍
        _prunePlayersRev = -1;
        _pruneBlacklistRev = -1;
        _pruneSteamRev = -1;
    }

    /// <summary>
    /// 「一键清空白名单」：第一次点只进入待确认态，窗口内再点一次才真的清。
    /// 清之前会把 whitelist.txt 备份成带时间戳的 .bak，备份失败就不清。
    /// </summary>
    private void RequestClearWhitelist()
    {
        if (_clearWhitelistUntil > 0f && Time.realtimeSinceStartup <= _clearWhitelistUntil)
        {
            _clearWhitelistUntil = 0f;
            ListMaintenance.ClearResult result = ListMaintenance.ClearWhitelist();

            if (!result.Success)
            {
                LogTip(Loc.T("clear.failed"), WarnHex);
            }
            else if (result.WasEmpty)
            {
                LogTip(Loc.T("clear.empty"), WarnHex);
            }
            else
            {
                ClearSelections();
                _scroll = Vector2.zero;
                LogTip(Loc.F("clear.done.white", result.Removed, BackupLabel(result.BackupPath)), GoodHex);
            }

            return;
        }

        _clearWhitelistUntil = Time.realtimeSinceStartup + ClearConfirmSeconds;
        LogTip(Loc.F("clear.confirm.white", Mathf.CeilToInt(ClearConfirmSeconds)), WarnHex);
    }

    /// <summary>「一键清空黑名单」，语义与白名单一致。</summary>
    private void RequestClearBlacklist()
    {
        if (_clearBlacklistUntil > 0f && Time.realtimeSinceStartup <= _clearBlacklistUntil)
        {
            _clearBlacklistUntil = 0f;
            ListMaintenance.ClearResult result = ListMaintenance.ClearBlacklist();

            if (!result.Success)
            {
                LogTip(Loc.T("clear.failed"), WarnHex);
            }
            else if (result.WasEmpty)
            {
                LogTip(Loc.T("clear.empty"), WarnHex);
            }
            else
            {
                ClearSelections();
                _scroll = Vector2.zero;
                LogTip(Loc.F("clear.done.black", result.Removed, BackupLabel(result.BackupPath)), GoodHex);
            }

            return;
        }

        _clearBlacklistUntil = Time.realtimeSinceStartup + ClearConfirmSeconds;
        LogTip(Loc.F("clear.confirm.black", Mathf.CeilToInt(ClearConfirmSeconds)), WarnHex);
    }

    private static string BackupLabel(string? backupPath)
    {
        if (string.IsNullOrEmpty(backupPath))
        {
            return Loc.T("clear.backup.none");
        }

        try
        {
            return System.IO.Path.GetFileName(backupPath!);
        }
        catch (Exception)
        {
            return Loc.T("clear.backup.none");
        }
    }

    private void DrawBlacklistTab(Rect body)
    {
        IReadOnlyList<BlacklistEntry>? entries = Plugin.Blacklist?.Entries;

        // 工具条（多选 + 批量解除 + 一键清空）不论名单空不空都画出来，
        // 空名单时点「一键清空」只会得到一句「本来就是空的」，不会有个按钮莫名消失。
        DrawBlacklistBar(new Rect(body.x, body.y + 26f, body.width, 26f));

        if (entries == null || entries.Count == 0)
        {
            DrawEmptyState(new Rect(body.x, body.y + 60f, body.width, body.height - 60f), Loc.T("blacklist.empty"));
            return;
        }

        if (_blacklistSummary.Stale(entries.Count))
        {
            _blacklistSummary.Store(Loc.F("blacklist.summary", entries.Count), entries.Count);
        }

        // 右上角摘要按实测宽度贴右边，长度随语言变，不再固定吃 460
        float summaryWidth = Mathf.Max(220f, UiSkin.ButtonWidth(_blacklistSummary.Text, UiSkin.Meta, 220f, 4f));
        GUI.Label(new Rect(body.xMax - summaryWidth, body.y + 2f, summaryWidth, 20f), _blacklistSummary.Text, UiSkin.Meta);

        Rect listRect = new Rect(body.x, body.y + 60f, body.width, body.height - 60f);

        // 行内按钮与原因标签按语言实测，原因输入框吃中间剩下的宽度
        float saveWidth = UiSkin.ButtonWidth(Loc.T("blacklist.save"), UiSkin.ButtonPrimary, 84f);
        float removeWidth = UiSkin.ButtonWidth(Loc.T("blacklist.remove"), UiSkin.ButtonDanger, 84f);
        float reasonLabelWidth = Mathf.Max(44f, UiSkin.TextWidth(Loc.T("blacklist.reason"), UiSkin.Meta));

        float contentHeight = entries.Count * BlacklistRowHeight;
        GUISkin? previousSkin = UiSkin.PushSkin();
        _scroll = GUI.BeginScrollView(listRect, _scroll, new Rect(0f, 0f, listRect.width - 18f, contentHeight));

        bool removed = false;
        VisibleRows(_scroll, listRect, BlacklistRowHeight, entries.Count, out int firstRow, out int lastRow);
        for (int i = firstRow; i <= lastRow; i++)
        {
            BlacklistEntry entry = entries[i];
            Rect row = new Rect(0f, i * BlacklistRowHeight, listRect.width - 20f, BlacklistRowHeight - 8f);
            bool selected = _selectedBlacklist.Contains(entry.SteamId);
            GUI.Box(row, GUIContent.none, RowStyle(i, selected, row));

            string nameLabel = string.IsNullOrEmpty(entry.Name) ? Loc.T("blacklist.name.none") : entry.Name;

            if (DrawCheckbox(new Rect(row.x + 14f, row.y + 22f, 22f, 22f), selected))
            {
                _selectedBlacklist.Add(entry.SteamId);
            }
            else
            {
                _selectedBlacklist.Remove(entry.SteamId);
            }

            Rect removeRect = new Rect(row.xMax - 14f - removeWidth, row.y + 46f, removeWidth, 28f);
            Rect saveRect = new Rect(removeRect.x - 8f - saveWidth, row.y + 46f, saveWidth, 28f);
            float reasonX = row.x + 46f + reasonLabelWidth + 8f;
            float reasonWidth = Mathf.Max(90f, saveRect.x - 8f - reasonX);

            DrawEllipsisLabel(new Rect(row.x + 46f, row.y + 8f, row.width - 60f, 22f), nameLabel, UiSkin.Name);
            DrawEllipsisLabel(new Rect(row.x + 46f, row.y + 31f, row.width - 60f, 18f), BlacklistMeta(entry), UiSkin.Meta);

            GUI.Label(new Rect(row.x + 46f, row.y + 50f, reasonLabelWidth, 24f), Loc.T("blacklist.reason"), UiSkin.Meta);

            string current = _reasonEdits.TryGetValue(entry.SteamId, out string? buffered) ? buffered : entry.Reason;
            string typed = GUI.TextField(new Rect(reasonX, row.y + 46f, reasonWidth, 26f), current, ReasonMaxLength, UiSkin.Field);
            if (!string.Equals(typed, current, StringComparison.Ordinal))
            {
                _reasonEdits[entry.SteamId] = typed;
            }

            if (GUI.Button(saveRect, Loc.T("blacklist.save"), UiSkin.ButtonPrimary))
            {
                if (Plugin.Blacklist != null && Plugin.Blacklist.SetReason(entry.SteamId, typed))
                {
                    LogTip(Loc.F("blacklist.tip.saved", nameLabel), GoodHex);
                }

                _reasonEdits.Remove(entry.SteamId);
            }

            if (GUI.Button(removeRect, Loc.T("blacklist.remove"), UiSkin.ButtonDanger))
            {
                if (Plugin.Blacklist != null && Plugin.Blacklist.Remove(entry.SteamId))
                {
                    LogTip(Loc.F("blacklist.tip.removed", nameLabel), GoodHex);
                    _reasonEdits.Remove(entry.SteamId);
                    removed = true;
                }
            }
        }

        GUI.EndScrollView();
        UiSkin.PopSkin(previousSkin);

        // 解除拉黑会改动列表长度，本帧就此收手，下一帧再按新数据画
        if (removed)
        {
            _scroll = Vector2.zero;
        }
    }

    private void DrawFooter(Rect footer)
    {
        GUI.Box(new Rect(footer.x + 20f, footer.y + 8f, footer.width - 40f, 1f), GUIContent.none, UiSkin.ThinLine);

        // 「打开目录」按钮先量出来占位，提示行与统计行只能用到它的左边
        float openWidth = UiSkin.ButtonWidth(Loc.T("footer.openDir"), UiSkin.Button, 110f);
        Rect openRect = new Rect(footer.xMax - 20f - openWidth, footer.y + 16f, openWidth, 30f);
        float rightLimit = openRect.x - 14f;

        // ── 提示状态行：拉黑成功 / 加白名单 / 踢出结果等反馈都固定显示在这里 ──
        float footerLabelWidth = Mathf.Max(56f, UiSkin.TextWidth(Loc.T("footer.label"), UiSkin.Meta));
        GUI.Label(new Rect(footer.x + 22f, footer.y + 18f, footerLabelWidth, 20f), Loc.T("footer.label"), UiSkin.Meta);

        bool fresh = !string.IsNullOrEmpty(_notice) && Time.unscaledTime < _noticeUntil;
        string tipText = string.IsNullOrEmpty(_notice)
            ? Loc.T("footer.empty")
            : _notice;

        Color tipColor = fresh ? _noticeColor : UiSkin.TextMuted; // 过期后淡成灰色，仍留着上一次结果
        if (!fresh)
        {
            tipColor.a = 0.6f;
        }

        float tipX = footer.x + 22f + footerLabelWidth + 10f;
        float tipWidth = Mathf.Max(120f, rightLimit - tipX);

        Color backup = GUI.color;
        GUI.color = tipColor;
        GUI.Label(new Rect(tipX, footer.y + 12f, tipWidth, 38f), tipText, UiSkin.TipText);
        GUI.color = backup;

        // ── 统计行与路径行 ────────────────────────────────────────────────
        int records = Plugin.Players?.Count ?? 0;
        int whitelisted = Plugin.Whitelist?.Count ?? 0;
        int blacklisted = Plugin.Blacklist?.Count ?? 0;
        if (_footerStats.Stale(records, whitelisted, blacklisted))
        {
            _footerStats.Store(Loc.F("footer.stats", records, whitelisted, blacklisted), records, whitelisted, blacklisted);
        }

        GUI.Label(
            new Rect(footer.x + 22f, footer.y + 58f, footer.width - 44f, 20f),
            _footerStats.Text,
            UiSkin.Footer);

        string path = ModInfo.ModDirectory;
        GUI.Label(new Rect(footer.x + 22f, footer.y + 80f, footer.width - 44f, 18f), path, UiSkin.Meta);

        if (GUI.Button(openRect, Loc.T("footer.openDir"), UiSkin.Button))
        {
            OpenModDirectory();
        }
    }

    // ── 动作 ─────────────────────────────────────────────────────────────

    private void ToggleWhitelist(ulong steamId, string? name, bool whitelisted, string sourceKey)
    {
        if (Plugin.Whitelist == null)
        {
            LogTip(Loc.T("action.whitelist.noStore"), WarnHex);
            return;
        }

        // 名单判定与写入都必须用归一化后的 ID：房间列表里可能拿到越界/脏 SteamID，
        // 原值非 0、归一化后却是 0，Add 会直接 return false。以前这种失败一句提示都没有，
        // 玩家看到的只有"点了加入白名单，没反应"，这就是「白名单无法添加」的主要成因。
        ulong normalized = SteamIds.Normalize(steamId);
        if (normalized == 0UL)
        {
            LogTip(Loc.T("lobby.tip.noSteamId"), WarnHex);
            return;
        }

        string label = name ?? string.Empty;

        if (whitelisted)
        {
            if (Plugin.Whitelist.Remove(normalized))
            {
                // 用户主动移出白名单时，同步删掉「已记录玩家」里的这条记录，
                // 否则名单里没了、已记录玩家页还留着这个人（用户反馈的就是这个）。
                ForgetPlayer(normalized);
                LogTip(Loc.F("action.whitelist.removed", label), WarnHex);
            }

            return;
        }

        if (Plugin.Whitelist.Add(normalized, name))
        {
            // 加了内存但没写进 whitelist.txt 时不能报"已加入"，否则重启就没了
            if (Plugin.Whitelist.LastSaveError != null)
            {
                LogTip(Loc.T("batch.failed"), WarnHex);
                return;
            }

            // 名单写成功了，同步补一条玩家记录：否则「已记录玩家」页（数据源只有 playerlist.txt）看不到这个人
            RememberPlayer(normalized, name, sourceKey);
            LogTip(Loc.F("action.whitelist.added", label), GoodHex);
            return;
        }

        // Add 返回 false 只有两种可能：ID 无效（上面已拦）或本来就在名单里。
        // 本来就在名单里的情况也要补记录：名单里可能只有 whitelist.txt 那一行，
        // 玩家再点一次「加入白名单」就能把缺的记录补上。
        if (Plugin.Whitelist.LastSaveError == null)
        {
            RememberPlayer(normalized, name, sourceKey);
        }

        LogTip(Loc.F("batch.white.add.done", 0, 1), WarnHex);
    }

    /// <summary>
    /// 名单写入成功后把玩家 upsert 进 playerlist.txt（「已记录玩家」页的数据源）。
    /// 名单文件与玩家记录是分开写的，只在名单里存在的人，在「已记录玩家」页看不到。
    /// </summary>
    private static void RememberPlayer(ulong steamId, string? name, string sourceKey)
    {
        PlayerListStore? players = Plugin.Players;
        if (players == null)
        {
            return;
        }

        if (players.Record(steamId, name, sourceKey))
        {
            players.FlushIfDirty();
        }
    }

    /// <summary>
    /// 移出白名单时把「已记录玩家」里的对应条目一并删除（含落盘）。
    /// 与 RememberPlayer 成对出现：加进名单会补记录，主动移出就删记录。
    /// </summary>
    private static void ForgetPlayer(ulong steamId)
    {
        PlayerListStore? players = Plugin.Players;
        if (players == null)
        {
            return;
        }

        if (players.Forget(steamId))
        {
            players.FlushIfDirty();
        }
    }

    /// <summary>批量版 ForgetPlayer：整批删完只落盘一次。</summary>
    private static void ForgetPlayers(IReadOnlyList<ulong> steamIds)
    {
        PlayerListStore? players = Plugin.Players;
        if (players == null)
        {
            return;
        }

        bool changed = false;
        for (int i = 0; i < steamIds.Count; i++)
        {
            if (players.Forget(steamIds[i]))
            {
                changed = true;
            }
        }

        if (changed)
        {
            players.FlushIfDirty();
        }
    }

    /// <summary>批量版 RememberPlayer：整批改完内存只落盘一次，避免逐个刷盘。</summary>
    private static void RememberPlayers(List<(ulong SteamId, string? Name)> items, string sourceKey)
    {
        PlayerListStore? players = Plugin.Players;
        if (players == null || items == null || items.Count == 0)
        {
            return;
        }

        bool changed = false;
        for (int i = 0; i < items.Count; i++)
        {
            if (players.Record(items[i].SteamId, items[i].Name, sourceKey))
            {
                changed = true;
            }
        }

        if (changed)
        {
            players.FlushIfDirty();
        }
    }

    /// <summary>
    /// 拉黑：把 SteamID 写进 blacklist.txt（顺手带上原因），他下次连接会在握手阶段被直接拒绝。
    /// 这里刻意不自动踢人，房里这位要不要现在就请出去，交给房主自己点「踢出」决定。
    /// </summary>
    private void BlacklistPlayer(LobbyPlayer player)
    {
        if (Plugin.Blacklist == null)
        {
            LogTip(Loc.T("action.blacklist.noStore"), WarnHex);
            return;
        }

        if (player.SteamId == 0UL)
        {
            LogTip(Loc.T("lobby.tip.noSteamId"), WarnHex);
            return;
        }

        string nameLabel = string.IsNullOrEmpty(player.Name) ? Loc.T("action.blacklist.thisPlayer") : player.Name;
        string reason = _blacklistReason.Trim();
        bool added = Plugin.Blacklist.Add(player.SteamId, player.Name, reason);
        _reasonEdits.Remove(player.SteamId);
        _blacklistReason = string.Empty;

        // 同一个人不能既在白名单又在黑名单里互相打架，拉黑时顺手把白名单清掉
        bool removedFromWhitelist = Plugin.Whitelist != null && Plugin.Whitelist.Remove(player.SteamId);
        string tail = removedFromWhitelist ? Loc.T("action.blacklist.tailRemoved") : string.Empty;
        bool stillInside = player.Controller != null && LobbyService.IsHosting;

        // 房间内玩家页拉黑：同样补一条玩家记录，保证「已记录玩家」页和名单计数对得上
        RememberPlayer(player.SteamId, player.Name, PlayerRecord.SourceManual);

        LogTip(
            Loc.F("action.blacklist.done", nameLabel, tail, added ? string.Empty : Loc.T("action.blacklist.alreadyIn"))
            + (stillInside ? Loc.T("action.blacklist.stillInside") : string.Empty),
            GoodHex);
        Plugin.Log?.LogInfo($"Blacklisted: {nameLabel} ({player.SteamId}){tail}");
    }

    /// <summary>从「已记录玩家」里直接拉黑/解除拉黑（不需要人在房间里）。</summary>
    private void AddBlacklistRecord(PlayerRecord record, bool blacklisted)
    {
        if (Plugin.Blacklist == null)
        {
            return;
        }

        if (blacklisted)
        {
            if (Plugin.Blacklist.Remove(record.SteamId))
            {
                LogTip(Loc.F("action.blacklist.recordRemoved", record.Name), GoodHex);
                _reasonEdits.Remove(record.SteamId);
            }

            return;
        }

        if (Plugin.Blacklist.Add(record.SteamId, record.Name, _blacklistReason.Trim()))
        {
            bool removedFromWhitelist = Plugin.Whitelist != null && Plugin.Whitelist.Remove(record.SteamId);
            LogTip(Loc.F("action.blacklist.recordAdded", record.Name, removedFromWhitelist ? Loc.T("action.blacklist.tailRemoved") : string.Empty), WarnHex);
            LobbyService.ForceRefresh();
        }
    }

    /// <summary>点按钮才触发的一次性读取；成功/失败都只用一条提示反馈，不进日志刷屏。</summary>
    private void FetchSteamSocial()
    {
        SteamSocial.Refresh();
        _scroll = Vector2.zero;

        if (SteamSocial.ErrorKey is string errorKey)
        {
            string message = errorKey == "steam.err.failed" && !string.IsNullOrEmpty(SteamSocial.ErrorDetail)
                ? Loc.F(errorKey, SteamSocial.ErrorDetail!)
                : Loc.T(errorKey);
            LogTip(message, WarnHex);
            return;
        }

        LogTip(Loc.F("steam.tip.fetched", SteamSocial.FriendCount), GoodHex);
        Plugin.Log?.LogInfo($"Steam friends fetched: friends={SteamSocial.FriendCount}");
    }

    /// <summary>Steam 好友页里按条目拉黑/解除拉黑：和房间玩家那条路径无关，只按 SteamID 办事。</summary>
    private void BlacklistSteamEntry(SteamSocialEntry entry, bool blacklisted)
    {
        if (Plugin.Blacklist == null)
        {
            LogTip(Loc.T("action.blacklist.noStore"), WarnHex);
            return;
        }

        string nameLabel = string.IsNullOrEmpty(entry.Name) ? Loc.T("action.blacklist.thisPlayer") : entry.Name;

        if (blacklisted)
        {
            if (Plugin.Blacklist.Remove(entry.SteamId))
            {
                LogTip(Loc.F("action.blacklist.recordRemoved", nameLabel), GoodHex);
                _reasonEdits.Remove(entry.SteamId);
            }

            return;
        }

        // 这里的拉黑不带原因（原因只在「房间内玩家」页填写），所以传空串
        if (Plugin.Blacklist.Add(entry.SteamId, entry.Name, string.Empty))
        {
            // 同一个人不能既在白名单又在黑名单里互相打架
            bool removedFromWhitelist = Plugin.Whitelist != null && Plugin.Whitelist.Remove(entry.SteamId);
            RememberPlayer(entry.SteamId, entry.Name, PlayerRecord.SourceSteamFriend);
            LogTip(
                Loc.F("action.blacklist.recordAdded", nameLabel, removedFromWhitelist ? Loc.T("action.blacklist.tailRemoved") : string.Empty),
                WarnHex);
            LobbyService.ForceRefresh();
            return;
        }

        // 已经在黑名单里也要补记录（blacklist.txt 里可能只留了 ID），点一次「拉黑」即可补上
        RememberPlayer(entry.SteamId, entry.Name, PlayerRecord.SourceSteamFriend);
    }

    private void OpenModDirectory()
    {
        try
        {
            string path = ModInfo.ModDirectory.Replace('\\', '/');
            Application.OpenURL("file:///" + path);
            LogTip(Loc.T("footer.tip.opened"), UiSkin.TextMuted);
        }
        catch (Exception ex)
        {
            LogTip(Loc.F("footer.tip.openFailed", ex.Message), WarnHex);
        }
    }

    /// <summary>玩家行第三行文字（首次记录时间 + 曾用名备注），同一份数据只拼一次。</summary>
    private string RecordDetail(PlayerRecord record)
    {
        int revision = Plugin.Players?.Revision ?? -1;
        int whiteRev = Plugin.Whitelist?.Revision ?? -1;
        if (_detailRev != revision || _detailWhiteRev != whiteRev || _detailLang != Loc.Revision)
        {
            _detailCache.Clear();
            _detailRev = revision;
            _detailWhiteRev = whiteRev;
            _detailLang = Loc.Revision;
        }

        if (_detailCache.TryGetValue(record.SteamId, out string? cached))
        {
            return cached;
        }

        string detail = Loc.F("records.timeLabel", record.TimeText);

        // 来源标记（Steam好友 / 手动添加）；进房自动记录的老记录没有来源，和以前一样不显示
        switch (record.SourceKey)
        {
            case PlayerRecord.SourceSteamFriend:
                detail += "　" + AccentHtmlOpen + Loc.T("records.source.steam") + "</color>";
                break;
            case PlayerRecord.SourceManual:
                detail += "　" + AccentHtmlOpen + Loc.T("records.source.manual") + "</color>";
                break;
        }

        string? note = record.BuildNote();
        if (note != null)
        {
            detail += "　" + WarnHtmlOpen + note + "</color>";
        }

        _detailCache[record.SteamId] = detail;
        return detail;
    }

    /// <summary>黑名单行的副标题（SteamID + 拉黑时间），拉黑时间变了才重拼。</summary>
    private string BlacklistMeta(BlacklistEntry entry)
    {
        int revision = Plugin.Blacklist?.Revision ?? -1;
        if (_metaRev != revision || _metaLang != Loc.Revision)
        {
            _metaCache.Clear();
            _metaRev = revision;
            _metaLang = Loc.Revision;
        }

        if (_metaCache.TryGetValue(entry.SteamId, out string? cached))
        {
            return cached;
        }

        string meta = "SteamID " + entry.SteamId;
        if (!string.IsNullOrEmpty(entry.TimeText))
        {
            meta += _markSep + Loc.F("blacklist.timeLabel", entry.TimeText);
        }

        _metaCache[entry.SteamId] = meta;
        return meta;
    }

    /// <summary>按搜索关键字过滤历史玩家。</summary>
    private void FilterRecords()
    {
        // 记录没增删改、搜索词也没变时，_filtered 还是上一次的结果，直接复用，
        // 省掉每帧整表扫一遍（带搜索词时还要把每个 SteamID 转成字符串）。
        int revision = Plugin.Players?.Revision ?? -1;
        string keyword = _search.Trim();
        if (_filterPlayersRev == revision && string.Equals(_filterKeyword, keyword, StringComparison.Ordinal))
        {
            return;
        }

        _filterPlayersRev = revision;
        _filterKeyword = keyword;
        _filtered.Clear();

        IReadOnlyList<PlayerRecord>? source = Plugin.Players?.Records;
        if (source == null)
        {
            return;
        }

        if (keyword.Length == 0)
        {
            for (int i = 0; i < source.Count; i++)
            {
                _filtered.Add(source[i]);
            }

            return;
        }

        for (int i = 0; i < source.Count; i++)
        {
            PlayerRecord record = source[i];
            if (record.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0
                || record.SteamId.ToString().IndexOf(keyword, StringComparison.Ordinal) >= 0)
            {
                _filtered.Add(record);
            }
        }
    }
}
