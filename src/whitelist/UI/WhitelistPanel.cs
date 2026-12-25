// whitelist v1.1.7 · 作者：BiliBiliMOXL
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
///  - 只在本机生效，不做任何网络同步——名单是你的私有数据，不该发给别人。
/// </summary>
internal sealed class WhitelistPanel : MonoBehaviour
{
    private const float PanelWidth = 880f;
    private const float PanelHeight = 648f;

    private const float HeaderHeight = 84f;
    private const float TabsTop = 92f;
    private const float TabHeight = 32f;
    private const float BodyTop = 140f;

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

    /// <summary>单例（组件由 Plugin 在启动时挂到自己的 GameObject 上）。</summary>
    internal static WhitelistPanel? Instance { get; private set; }

    /// <summary>面板是否处于打开状态。</summary>
    internal bool IsOpen => _open;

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
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));
        GUI.color = Color.white;

        float viewWidth = Screen.width / scale;
        float viewHeight = Screen.height / scale;
        Rect window = new Rect(
            Mathf.Round((viewWidth - PanelWidth) * 0.5f),
            Mathf.Round((viewHeight - PanelHeight) * 0.5f),
            PanelWidth,
            PanelHeight);

        GUI.Box(new Rect(window.x + 4f, window.y + 6f, window.width, window.height), GUIContent.none, UiSkin.Panel);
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

        GUI.color = backupColor;
        GUI.matrix = backupMatrix;
    }

    private void DrawHeader(Rect header)
    {
        GUI.Label(new Rect(header.x + 24f, header.y + 16f, 320f, 26f), Loc.T("panel.title"), UiSkin.Title);
        GUI.Label(new Rect(header.x + 24f, header.y + 44f, 460f, 18f), Loc.T("panel.subtitle"), UiSkin.Subtitle);

        // 标题左侧的强调竖条
        GUI.Box(new Rect(header.x + 16f, header.y + 18f, 3f, 24f), GUIContent.none, UiSkin.Divider);

        int whitelistCount = Plugin.Whitelist?.Count ?? 0;
        int blacklistCount = Plugin.Blacklist?.Count ?? 0;
        GUI.Label(
            new Rect(header.x + header.width - 420f, header.y + 20f, 340f, 20f),
            Loc.F("panel.count.whitelist", ColorUtility.ToHtmlStringRGB(AccentHex), whitelistCount) +
            Loc.F("panel.count.blacklist", ColorUtility.ToHtmlStringRGB(WarnHex), blacklistCount),
            UiSkin.Meta);

        if (GUI.Button(new Rect(header.x + header.width - 58f, header.y + 18f, 34f, 30f), "×", UiSkin.Button))
        {
            Close();
        }

        // ── 暂停拦截勾选框 ────────────────────────────────────────────────
        bool paused = Plugin.Cfg.PauseIntercept.Value;
        Rect pauseRect = new Rect(header.x + 28f, header.y + HeaderHeight - 32f, 190f, 22f);
        GUI.Label(pauseRect, Loc.T("cfg.pauseIntercept.name"), UiSkin.Meta);
        // IMGUI Checkbox：点击位置与标签对齐到左侧文字下方一点
        float chkX = header.x + 28f;
        float chkY = header.y + HeaderHeight - 18f;
        GUI.contentColor = paused ? GoodHex : InfoHex;
        paused = GUI.Toggle(new Rect(chkX + 100f, chkY - 2f, 16f, 16f), paused, GUIContent.none, UiSkin.Field);
        GUI.contentColor = Color.white;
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
        GUI.Box(new Rect(header.x + 20f, header.y + HeaderHeight - 8f, header.width - 40f, 1f), GUIContent.none, UiSkin.Divider);
    }

    private void DrawTabs(Rect tabs)
    {
        float gap = 8f;
        float width = (tabs.width - (gap * 4f)) / 5f;

        int lobbyCount = LobbyService.Players.Count;
        int recordCount = Plugin.Players?.Count ?? 0;
        int blacklistCount = Plugin.Blacklist?.Count ?? 0;

        string[] labels =
        {
            Loc.F("tab.lobby", lobbyCount),
            Loc.T("tab.steam"),
            Loc.F("tab.records", recordCount),
            Loc.F("tab.blacklist", blacklistCount),
            Loc.T("tab.settings"),
        };

        for (int i = 0; i < labels.Length; i++)
        {
            Rect rect = new Rect(tabs.x + (i * (width + gap)), tabs.y, width, tabs.height);
            if (GUI.Button(rect, labels[i], _tab == i ? UiSkin.TabOn : UiSkin.TabOff))
            {
                _tab = i;
                _scroll = Vector2.zero;
            }
        }
    }

    private void DrawBody(Rect body)
    {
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
    /// Steam 好友页：进面板不读任何东西，玩家点一次按钮后才去问 Steam 要好友与同群成员，
    /// 结果只放内存（谁进名单仍由 whitelist.txt / blacklist.txt 决定）。
    /// 每一行都能一键进白名单或黑名单，已经在这两份名单里的直接用状态字标出来。
    /// 群组方面：现有 Steamworks 封装只有“与我同群”这一个公开判定，没有“按群组列成员”的入口，
    /// 所以列表给的是「好友中与我同处至少一个群组的人」，并把这条限制写在界面上。
    /// </summary>
    private void DrawSteamTab(Rect body)
    {
        GUI.Label(new Rect(body.x, body.y + 2f, body.width - 250f, 34f), Loc.T("steam.intro"), UiSkin.TipText);

        string fetchLabel = SteamSocial.HasFetched ? Loc.T("steam.btn.refresh") : Loc.T("steam.btn.fetch");
        if (GUI.Button(
                new Rect(body.xMax - 236f, body.y + 2f, 236f, 32f),
                fetchLabel,
                SteamSocial.HasFetched ? UiSkin.Button : UiSkin.ButtonPrimary))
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
            GUI.Label(
                new Rect(body.x, y, body.width, 18f),
                Loc.F("steam.status.summary", SteamSocial.FriendCount, SteamSocial.ClanMemberCount, SteamSocial.Entries.Count),
                UiSkin.Meta);
        }
        else
        {
            GUI.Label(new Rect(body.x, y, body.width, 18f), Loc.T("steam.status.notFetched"), UiSkin.Meta);
        }

        GUI.Label(new Rect(body.x, y + 22f, body.width, 34f), Loc.T("steam.limit.note"), UiSkin.TipText);

        Rect listRect = new Rect(body.x, y + 62f, body.width, body.yMax - (y + 62f));
        IReadOnlyList<SteamSocialEntry> entries = SteamSocial.Entries;

        if (entries.Count == 0)
        {
            GUI.Label(
                new Rect(listRect.x, listRect.y + (listRect.height * 0.4f), listRect.width, 22f),
                SteamSocial.HasFetched ? Loc.T("steam.empty.none") : Loc.T("steam.empty.notFetched"),
                UiSkin.Hint);
            return;
        }

        float contentHeight = entries.Count * SteamRowHeight;
        _scroll = GUI.BeginScrollView(listRect, _scroll, new Rect(0f, 0f, listRect.width - 18f, contentHeight));

        for (int i = 0; i < entries.Count; i++)
        {
            SteamSocialEntry entry = entries[i];
            Rect row = new Rect(0f, i * SteamRowHeight, listRect.width - 20f, SteamRowHeight - 8f);
            GUI.Box(row, GUIContent.none, (i % 2 == 0) ? UiSkin.Row : UiSkin.RowAlt);

            bool whitelisted = Plugin.Whitelist != null && Plugin.Whitelist.Contains(entry.SteamId);
            bool blacklisted = Plugin.Blacklist != null && Plugin.Blacklist.Contains(entry.SteamId);

            string nameLabel = string.IsNullOrEmpty(entry.Name) ? Loc.T("lobby.name.unnamed") : entry.Name;
            GUI.Label(new Rect(row.x + 16f, row.y + 8f, row.width - 470f, 22f), nameLabel, UiSkin.Name);

            // 来源标记：好友 / 同群，两者可以同时成立
            string marks = entry.IsFriend ? Loc.T("steam.tag.friend") : string.Empty;
            if (entry.IsClanMember)
            {
                marks = marks.Length == 0
                    ? Loc.T("steam.tag.clan")
                    : marks + "/" + Loc.T("steam.tag.clan");
            }

            string idLabel = "SteamID " + entry.SteamId;
            if (marks.Length > 0)
            {
                idLabel += Loc.T("mark.sep") + marks;
            }

            GUI.Label(new Rect(row.x + 16f, row.y + 32f, row.width - 470f, 18f), idLabel, UiSkin.Meta);

            string status = blacklisted
                ? Loc.F("status.blacklisted", ColorUtility.ToHtmlStringRGB(WarnHex))
                : whitelisted
                    ? Loc.F("status.whitelisted", ColorUtility.ToHtmlStringRGB(GoodHex))
                    : Loc.F("status.outside", ColorUtility.ToHtmlStringRGB(WarnHex));
            GUI.Label(new Rect(row.x + row.width - 448f, row.y + 18f, 110f, 20f), status, UiSkin.Status);

            Rect toggleRect = new Rect(row.x + row.width - 330f, row.y + 14f, 122f, 30f);
            string toggleLabel = whitelisted ? Loc.T("btn.removeWhitelist") : Loc.T("btn.addWhitelist");
            if (GUI.Button(toggleRect, toggleLabel, whitelisted ? UiSkin.ButtonDanger : UiSkin.ButtonPrimary))
            {
                ToggleWhitelist(entry.SteamId, entry.Name, whitelisted);
            }

            Rect blacklistRect = new Rect(row.x + row.width - 200f, row.y + 14f, 104f, 30f);
            string blacklistLabel = blacklisted ? Loc.T("btn.inBlacklist") : Loc.T("btn.blacklist");
            if (GUI.Button(blacklistRect, blacklistLabel, blacklisted ? UiSkin.ButtonDanger : UiSkin.Button))
            {
                BlacklistSteamEntry(entry, blacklisted);
            }
        }

        GUI.EndScrollView();
    }

    /// <summary>
    /// 设置页：把 LethalConfig 里的那些开关原样搬进面板，省得为了勾一个选项来回切界面。
    /// 按钮文字就是「名称:启用 / 名称:禁用」，点一下切换；改的是同一份 BepInEx 配置，
    /// 所以 cfg 文件会立刻写盘，LethalConfig 那边也会同步显示成一样的值。
    /// </summary>
    private void DrawSettingsTab(Rect body)
    {
        // 设置页的项目比面板高，给一张固定尺寸的画布，超出部分滚动查看
        const float contentHeight = 540f;
        Rect viewport = new Rect(body.x, body.y, body.width, body.height);
        _scroll = GUI.BeginScrollView(viewport, _scroll, new Rect(0f, 0f, viewport.width - 18f, contentHeight));

        Rect canvas = new Rect(0f, 0f, viewport.width - 22f, contentHeight);

        GUI.Label(
            new Rect(canvas.x, canvas.y + 2f, canvas.width, 20f),
            Loc.T("settings.intro"),
            UiSkin.Hint);

        float y = canvas.y + 32f;

        y = DrawSettingsGroup(
            canvas,
            y,
            Loc.T("settings.group.basic"),
            new[]
            {
                (Loc.T("cfg.recordPlayers.name"), Plugin.Cfg.RecordPlayers),
                (Loc.T("cfg.enforceWhitelist.name"), Plugin.Cfg.EnforceWhitelist),
                (Loc.T("cfg.enforceBlacklist.name"), Plugin.Cfg.EnforceBlacklist),
                (Loc.T("cfg.recordHost.name"), Plugin.Cfg.RecordHost),
                (Loc.T("cfg.notifyOnKick.name"), Plugin.Cfg.NotifyOnKick),
                (Loc.T("cfg.pauseIntercept.name"), Plugin.Cfg.PauseIntercept),
            });

        y = DrawSettingsGroup(
            canvas,
            y + 8f,
            Loc.T("settings.group.advanced"),
            new[]
            {
                (Loc.T("cfg.rejectUnidentified.name"), Plugin.Cfg.RejectUnidentified),
            });

        DrawMessageGroup(canvas, y + 8f);

        GUI.EndScrollView();
    }

    /// <summary>
    /// 拦截提示分组：白名单、黑名单各一条可编辑文本，被拦的玩家看到的就是这里写的话。
    /// 留空则回落到模组内置的默认提示（中英双语）。
    /// </summary>
    private float DrawMessageGroup(Rect body, float y)
    {
        GUI.Label(new Rect(body.x, y, body.width, 24f), Loc.T("settings.group.messages"), UiSkin.Subtitle);
        y += 26f;

        GUI.Label(
            new Rect(body.x, y, body.width, 20f),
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
        GUI.Label(new Rect(body.x, y, body.width, 20f), label, UiSkin.Meta);

        string showing = editing ?? entry.Value;
        GUI.SetNextControlName(controlName);
        string typed = GUI.TextField(
            new Rect(body.x, y + 22f, body.width, 28f),
            showing,
            RejectMessageMaxLength,
            UiSkin.Field);

        bool focused = GUI.GetNameOfFocusedControl() == controlName;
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

    /// <summary>画一个分组标题 + 下面两列排布的开关按钮；返回这一组画完后继续往下画的位置。</summary>
    private float DrawSettingsGroup(Rect body, float y, string title, (string Label, ConfigEntry<bool> Entry)[] items)
    {
        GUI.Label(new Rect(body.x, y, body.width, 24f), title, UiSkin.Subtitle);
        y += 30f;

        const float gap = 12f;
        const float buttonHeight = 46f;
        float buttonWidth = (body.width - gap) * 0.5f;

        for (int i = 0; i < items.Length; i++)
        {
            int column = i % 2;
            int rowIndex = i / 2;
            Rect rect = new Rect(
                body.x + (column * (buttonWidth + gap)),
                y + (rowIndex * (buttonHeight + gap)),
                buttonWidth,
                buttonHeight);

            string label = items[i].Label;
            ConfigEntry<bool> entry = items[i].Entry;
            bool enabled = entry.Value;

            // 按钮上直接写当前状态：启用 = 绿字，禁用 = 灰字
            Color backupColor = GUI.contentColor;
            GUI.contentColor = enabled ? GoodHex : UiSkin.TextMuted;
            bool clicked = GUI.Button(rect, Loc.F("settings.button", label, Loc.T(enabled ? "settings.enabled" : "settings.disabled")), UiSkin.Button);
            GUI.contentColor = backupColor;

            if (clicked)
            {
                SetBool(entry, !enabled, label);
            }
        }

        int rows = (items.Length + 1) / 2;
        return y + (rows * (buttonHeight + gap));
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
        GUI.Label(new Rect(body.x, body.y + 6f, 130f, 20f), Loc.T("lobby.reasonLabel"), UiSkin.Meta);
        _blacklistReason = GUI.TextField(
            new Rect(body.x + 120f, body.y + 2f, body.width - 120f - 260f, 28f),
            _blacklistReason,
            ReasonMaxLength,
            UiSkin.Field);
        GUI.Label(
            new Rect(body.xMax - 250f, body.y + 6f, 250f, 20f),
            Loc.T("lobby.reasonHint"),
            UiSkin.Meta);

        Rect listRect = new Rect(body.x, body.y + 40f, body.width, body.height - 40f);
        IReadOnlyList<LobbyPlayer> players = LobbyService.Players;

        if (players.Count == 0)
        {
            GUI.Label(
                new Rect(listRect.x, listRect.y + (listRect.height * 0.4f), listRect.width, 22f),
                LobbyService.IsHosting
                    ? Loc.T("lobby.empty.hosting")
                    : Loc.T("lobby.empty.notHosting"),
                UiSkin.Hint);
            return;
        }

        float contentHeight = players.Count * LobbyRowHeight;
        _scroll = GUI.BeginScrollView(listRect, _scroll, new Rect(0f, 0f, listRect.width - 18f, contentHeight));

        for (int i = 0; i < players.Count; i++)
        {
            LobbyPlayer player = players[i];
            Rect row = new Rect(0f, i * LobbyRowHeight, listRect.width - 20f, LobbyRowHeight - 8f);
            GUI.Box(row, GUIContent.none, (i % 2 == 0) ? UiSkin.Row : UiSkin.RowAlt);

            bool whitelisted = Plugin.Whitelist != null && Plugin.Whitelist.Contains(player.SteamId);
            bool blacklisted = Plugin.Blacklist != null && Plugin.Blacklist.Contains(player.SteamId);

            string nameLabel = string.IsNullOrEmpty(player.Name) ? Loc.T("lobby.name.unnamed") : player.Name;
            if (player.IsHost)
            {
                nameLabel += "  " + Loc.F("lobby.tag.host", ColorUtility.ToHtmlStringRGB(AccentHex));
            }
            else if (player.IsLocal)
            {
                nameLabel += "  " + Loc.F("lobby.tag.you", ColorUtility.ToHtmlStringRGB(InfoHex));
            }

            GUI.Label(new Rect(row.x + 16f, row.y + 8f, row.width - 470f, 22f), nameLabel, UiSkin.Name);

            string idLabel = player.SteamId == 0UL
                ? Loc.T("lobby.steamid.pending")
                : "SteamID " + player.SteamId;

            // 行尾小标记：这份列表不做任何过滤（活着的、死了的、游戏里被隐藏的都列出来），
            // 只用标记说明"他在游戏里是不是看不到"。
            string marks = BuildLobbyMarks(player);
            if (marks.Length > 0)
            {
                idLabel += Loc.T("mark.sep") + marks;
            }

            GUI.Label(new Rect(row.x + 16f, row.y + 32f, row.width - 470f, 18f), idLabel, UiSkin.Meta);

            string status = blacklisted
                ? Loc.F("status.blacklisted", ColorUtility.ToHtmlStringRGB(WarnHex))
                : whitelisted
                    ? Loc.F("status.whitelisted", ColorUtility.ToHtmlStringRGB(GoodHex))
                    : Loc.F("status.outside", ColorUtility.ToHtmlStringRGB(WarnHex));
            GUI.Label(new Rect(row.x + row.width - 448f, row.y + 20f, 110f, 20f), status, UiSkin.Status);

            Rect toggleRect = new Rect(row.x + row.width - 330f, row.y + 16f, 122f, 30f);
            string toggleLabel = whitelisted ? Loc.T("btn.removeWhitelist") : Loc.T("btn.addWhitelist");
            if (GUI.Button(toggleRect, toggleLabel, whitelisted ? UiSkin.ButtonDanger : UiSkin.ButtonPrimary))
            {
                ToggleWhitelist(player.SteamId, player.Name, whitelisted);
            }

            Rect kickRect = new Rect(row.x + row.width - 200f, row.y + 16f, 72f, 30f);
            Rect blacklistRect = new Rect(row.x + row.width - 120f, row.y + 16f, 104f, 30f);

            if (player.IsLocal)
            {
                continue; // 自己那行不摆踢人和拉黑按钮，免得手滑
            }

            bool pending = _kickConfirmSteamId == player.SteamId && Time.unscaledTime < _kickConfirmUntil;
            bool canKick = player.Controller != null && LobbyService.IsHosting;

            if (canKick)
            {
                string kickLabel = pending ? Loc.T("btn.kickConfirm") : Loc.T("btn.kick");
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
            string blacklistLabel = blacklistPending ? Loc.T("btn.blacklistConfirm") : Loc.T("btn.blacklist");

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
    }

    /// <summary>
    /// 房间内玩家行尾的标记。
    /// 这一行列表不做任何过滤：活着的人、已经死亡的人、以及游戏列表里被隐藏的人都会列出来，
    /// 这里只负责说清楚"游戏里为什么看不到他"，方便房主判断该不该处理。
    /// </summary>
    private static string BuildLobbyMarks(LobbyPlayer player)
    {
        string warn = ColorUtility.ToHtmlStringRGB(WarnHex);
        string muted = ColorUtility.ToHtmlStringRGB(UiSkin.TextMuted);

        List<string> marks = new List<string>(3);

        if (!player.InGameListVisible)
        {
            marks.Add(Loc.F("mark.hiddenList", warn));
        }

        if (player.NameHidden)
        {
            marks.Add(Loc.F("mark.nameHidden", warn));
        }

        if (player.IsDead)
        {
            marks.Add(Loc.F("mark.dead", muted));
        }

        return marks.Count == 0 ? string.Empty : string.Join(Loc.T("mark.sep"), marks);
    }

    private void DrawRecordTab(Rect body)
    {
        Rect searchRect = new Rect(body.x, body.y, 320f, 32f);
        _search = GUI.TextField(searchRect, _search, 40, UiSkin.Field);

        if (!string.IsNullOrEmpty(_search))
        {
            if (GUI.Button(new Rect(searchRect.xMax + 8f, body.y + 3f, 60f, 26f), Loc.T("records.clear"), UiSkin.Button))
            {
                _search = string.Empty;
            }
        }

        FilterRecords();
        GUI.Label(
            new Rect(body.x + body.width - 300f, body.y + 6f, 300f, 20f),
            string.IsNullOrEmpty(_search) ? Loc.F("records.count.all", Plugin.Players?.Count ?? 0) : Loc.F("records.count.match", _filtered.Count),
            UiSkin.Meta);

        Rect listRect = new Rect(body.x, body.y + 42f, body.width, body.height - 42f);

        if (_filtered.Count == 0)
        {
            GUI.Label(
                new Rect(listRect.x, listRect.y + (listRect.height * 0.4f), listRect.width, 22f),
                string.IsNullOrEmpty(_search)
                    ? Loc.T("records.empty.none")
                    : Loc.T("records.empty.noMatch"),
                UiSkin.Hint);
            return;
        }

        float contentHeight = _filtered.Count * RecordRowHeight;
        _scroll = GUI.BeginScrollView(listRect, _scroll, new Rect(0f, 0f, listRect.width - 18f, contentHeight));

        for (int i = 0; i < _filtered.Count; i++)
        {
            PlayerRecord record = _filtered[i];
            Rect row = new Rect(0f, i * RecordRowHeight, listRect.width - 20f, RecordRowHeight - 8f);
            GUI.Box(row, GUIContent.none, (i % 2 == 0) ? UiSkin.Row : UiSkin.RowAlt);

            bool whitelisted = Plugin.Whitelist != null && Plugin.Whitelist.Contains(record.SteamId);
            bool blacklisted = Plugin.Blacklist != null && Plugin.Blacklist.Contains(record.SteamId);

            GUI.Label(new Rect(row.x + 16f, row.y + 8f, row.width - 460f, 22f), record.Name, UiSkin.Name);

            string idLabel = "SteamID " + record.SteamId;
            if (blacklisted)
            {
                idLabel += Loc.F("status.inBlacklist", ColorUtility.ToHtmlStringRGB(WarnHex));
            }

            GUI.Label(new Rect(row.x + 16f, row.y + 32f, row.width - 460f, 18f), idLabel, UiSkin.Meta);

            string detail = Loc.F("records.timeLabel", record.TimeText);
            string? note = record.BuildNote();
            if (note != null)
            {
                detail += "　<color=#" + ColorUtility.ToHtmlStringRGB(WarnHex) + ">" + note + "</color>";
            }

            GUI.Label(new Rect(row.x + 16f, row.y + 50f, row.width - 350f, 18f), detail, UiSkin.Meta);

            Rect toggleRect = new Rect(row.x + row.width - 300f, row.y + 18f, 130f, 30f);
            if (GUI.Button(toggleRect, whitelisted ? Loc.T("btn.removeWhitelist") : Loc.T("btn.addWhitelist"), whitelisted ? UiSkin.ButtonDanger : UiSkin.ButtonPrimary))
            {
                ToggleWhitelist(record.SteamId, record.Name, whitelisted);
            }

            Rect blacklistRect = new Rect(row.x + row.width - 160f, row.y + 18f, 144f, 30f);
            if (GUI.Button(blacklistRect, blacklisted ? Loc.T("btn.inBlacklist") : Loc.T("btn.blacklist"), blacklisted ? UiSkin.ButtonDanger : UiSkin.Button))
            {
                AddBlacklistRecord(record, blacklisted);
            }
        }

        GUI.EndScrollView();
    }

    private void DrawBlacklistTab(Rect body)
    {
        IReadOnlyList<BlacklistEntry>? entries = Plugin.Blacklist?.Entries;

        if (entries == null || entries.Count == 0)
        {
            GUI.Label(
                new Rect(body.x, body.y + (body.height * 0.4f), body.width, 22f),
                Loc.T("blacklist.empty"),
                UiSkin.Hint);
            return;
        }

        GUI.Label(
            new Rect(body.x + body.width - 460f, body.y + 2f, 460f, 20f),
            Loc.F("blacklist.summary", entries.Count),
            UiSkin.Meta);

        Rect listRect = new Rect(body.x, body.y + 26f, body.width, body.height - 26f);
        float contentHeight = entries.Count * BlacklistRowHeight;
        _scroll = GUI.BeginScrollView(listRect, _scroll, new Rect(0f, 0f, listRect.width - 18f, contentHeight));

        bool removed = false;
        for (int i = 0; i < entries.Count; i++)
        {
            BlacklistEntry entry = entries[i];
            Rect row = new Rect(0f, i * BlacklistRowHeight, listRect.width - 20f, BlacklistRowHeight - 8f);
            GUI.Box(row, GUIContent.none, (i % 2 == 0) ? UiSkin.Row : UiSkin.RowAlt);

            string nameLabel = string.IsNullOrEmpty(entry.Name) ? Loc.T("blacklist.name.none") : entry.Name;
            GUI.Label(new Rect(row.x + 16f, row.y + 8f, row.width - 260f, 22f), nameLabel, UiSkin.Name);

            string meta = "SteamID " + entry.SteamId;
            if (!string.IsNullOrEmpty(entry.TimeText))
            {
                meta += Loc.T("mark.sep") + Loc.F("blacklist.timeLabel", entry.TimeText);
            }

            GUI.Label(new Rect(row.x + 16f, row.y + 31f, row.width - 260f, 18f), meta, UiSkin.Meta);

            GUI.Label(new Rect(row.x + 16f, row.y + 54f, 44f, 24f), Loc.T("blacklist.reason"), UiSkin.Meta);

            string current = _reasonEdits.TryGetValue(entry.SteamId, out string? buffered) ? buffered : entry.Reason;
            string typed = GUI.TextField(new Rect(row.x + 60f, row.y + 50f, row.width - 292f, 26f), current, ReasonMaxLength, UiSkin.Field);
            if (!string.Equals(typed, current, StringComparison.Ordinal))
            {
                _reasonEdits[entry.SteamId] = typed;
            }

            if (GUI.Button(new Rect(row.x + row.width - 216f, row.y + 49f, 96f, 28f), Loc.T("blacklist.save"), UiSkin.ButtonPrimary))
            {
                if (Plugin.Blacklist != null && Plugin.Blacklist.SetReason(entry.SteamId, typed))
                {
                    LogTip(Loc.F("blacklist.tip.saved", nameLabel), GoodHex);
                }

                _reasonEdits.Remove(entry.SteamId);
            }

            if (GUI.Button(new Rect(row.x + row.width - 112f, row.y + 49f, 96f, 28f), Loc.T("blacklist.remove"), UiSkin.ButtonDanger))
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

        // 解除拉黑会改动列表长度，本帧就此收手，下一帧再按新数据画
        if (removed)
        {
            _scroll = Vector2.zero;
        }
    }

    private void DrawFooter(Rect footer)
    {
        GUI.Box(new Rect(footer.x + 20f, footer.y + 8f, footer.width - 40f, 1f), GUIContent.none, UiSkin.Divider);

        // ── 提示状态行：拉黑成功 / 加白名单 / 踢出结果等反馈都固定显示在这里 ──
        GUI.Label(new Rect(footer.x + 22f, footer.y + 18f, 84f, 20f), Loc.T("footer.label"), UiSkin.Meta);

        bool fresh = !string.IsNullOrEmpty(_notice) && Time.unscaledTime < _noticeUntil;
        string tipText = string.IsNullOrEmpty(_notice)
            ? Loc.T("footer.empty")
            : _notice;

        Color tipColor = fresh ? _noticeColor : UiSkin.TextMuted; // 过期后淡成灰色，仍留着上一次结果
        if (!fresh)
        {
            tipColor.a = 0.6f;
        }

        Color backup = GUI.color;
        GUI.color = tipColor;
        GUI.Label(
            new Rect(footer.x + 100f, footer.y + 12f, footer.width - 100f - 170f, 38f),
            tipText,
            UiSkin.TipText);
        GUI.color = backup;

        // ── 统计行与路径行 ────────────────────────────────────────────────
        int records = Plugin.Players?.Count ?? 0;
        int whitelisted = Plugin.Whitelist?.Count ?? 0;
        int blacklisted = Plugin.Blacklist?.Count ?? 0;
        GUI.Label(
            new Rect(footer.x + 22f, footer.y + 58f, 470f, 20f),
            Loc.F("footer.stats", records, whitelisted, blacklisted),
            UiSkin.Footer);

        string path = ModInfo.ModDirectory;
        GUI.Label(new Rect(footer.x + 22f, footer.y + 80f, 470f, 18f), path, UiSkin.Meta);

        if (GUI.Button(new Rect(footer.x + footer.width - 148f, footer.y + 16f, 126f, 30f), Loc.T("footer.openDir"), UiSkin.Button))
        {
            OpenModDirectory();
        }
    }

    // ── 动作 ─────────────────────────────────────────────────────────────

    private void ToggleWhitelist(ulong steamId, string? name, bool whitelisted)
    {
        if (Plugin.Whitelist == null)
        {
            return;
        }

        if (steamId == 0UL)
        {
            LogTip(Loc.T("lobby.tip.noSteamId"), WarnHex);
            return;
        }

        if (whitelisted)
        {
            if (Plugin.Whitelist.Remove(steamId))
            {
                LogTip(Loc.F("action.whitelist.removed", name), WarnHex);
            }
        }
        else if (Plugin.Whitelist.Add(steamId, name))
        {
            LogTip(Loc.F("action.whitelist.added", name), GoodHex);
        }
    }

    /// <summary>
    /// 拉黑：把 SteamID 写进 blacklist.txt（顺手带上原因），他下次连接会在握手阶段被直接拒绝。
    /// 这里刻意不自动踢人 —— 房里这位要不要现在就请出去，交给房主自己点「踢出」决定。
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

        LogTip(Loc.F("steam.tip.fetched", SteamSocial.FriendCount, SteamSocial.ClanMemberCount), GoodHex);
        Plugin.Log?.LogInfo(
            $"Steam social fetched: friends={SteamSocial.FriendCount}, clanMateFriends={SteamSocial.ClanMemberCount}, " +
            $"entries={SteamSocial.Entries.Count}");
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
            LogTip(
                Loc.F("action.blacklist.recordAdded", nameLabel, removedFromWhitelist ? Loc.T("action.blacklist.tailRemoved") : string.Empty),
                WarnHex);
            LobbyService.ForceRefresh();
        }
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

    /// <summary>按搜索关键字过滤历史玩家。</summary>
    private void FilterRecords()
    {
        _filtered.Clear();

        IReadOnlyList<PlayerRecord>? source = Plugin.Players?.Records;
        if (source == null)
        {
            return;
        }

        string keyword = _search.Trim();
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
