// whitelist v1.1.0 · 作者：BiliBiliMOXL
using BepInEx.Configuration;
using UnityEngine;

namespace whitelist.Settings;

/// <summary>
/// 模组配置（BepInEx 原生 cfg，LethalConfig 可用时会被注册成图形界面项）。
///
/// 配置项的 Key 采用"中文 / English"双写，保证玩家在 cfg 文件里手改、或在 LethalConfig 界面里看都读得懂；
/// 分组只保留两个：基础（日常要用的）与高级（可能碰到兼容问题的）。
/// </summary>
internal sealed class ModConfig
{
    /// <summary>是否记录进入房间的玩家（关闭后既不读也不写 playerlist.txt）。</summary>
    internal ConfigEntry<bool> RecordPlayers { get; }

    /// <summary>是否启用白名单拦截（关闭后所有玩家都能进，面板仍可登记）。</summary>
    internal ConfigEntry<bool> EnforceWhitelist { get; }

    /// <summary>是否启用黑名单拦截（黑名单里的玩家连接会被直接拒绝，进不了房间）。</summary>
    internal ConfigEntry<bool> EnforceBlacklist { get; }

    /// <summary>是否临时关闭名单拦截（关闭后白名单外玩家不再被拦，名单照旧保留）。</summary>
    internal ConfigEntry<bool> PauseIntercept { get; }

    /// <summary>认不出对方 SteamID 时是否也拒绝连接（默认开：宁可在门外挡错，也不放进来再赶）。</summary>
    internal ConfigEntry<bool> RejectUnidentified { get; }

    /// <summary>是否把房主自己也写进 playerlist.txt。</summary>
    internal ConfigEntry<bool> RecordHost { get; }

    /// <summary>名单巡检发现"本该被拦却进了房"时，是否在房主屏幕上弹一条提示（只提示，不踢人）。</summary>
    internal ConfigEntry<bool> NotifyOnKick { get; }

    /// <summary>白名单拦截时给被拒玩家看的提示（留空则用内置默认提示）。</summary>
    internal ConfigEntry<string> WhitelistRejectMessage { get; }

    /// <summary>黑名单拦截时给被拒玩家看的提示（留空则用内置默认提示）。</summary>
    internal ConfigEntry<string> BlacklistRejectMessage { get; }

    /// <summary>未安装 InputUtils 时的备用呼出按键（默认不绑定）。</summary>
    internal ConfigEntry<KeyboardShortcut> PanelKey { get; }

    internal ModConfig(ConfigFile file)
    {
        RecordPlayers = file.Bind(
            "1. 基础 / General",
            "记录玩家 / RecordPlayers",
            true,
            "是否把进入房间的玩家记录到同目录的 playerlist.txt。\n" +
            "记录依据是 SteamID（账号唯一标识）：同一玩家重复进房不会重复记录，改名只在备注里留一句曾用名。\n" +
            "Whether players joining your lobby are written to playerlist.txt next to the plugin DLL.");

        EnforceWhitelist = file.Bind(
            "1. 基础 / General",
            "启用白名单 / EnforceWhitelist",
            true,
            "是否只允许白名单里的玩家进入房间。\n" +
            "名单外的玩家会在连接握手阶段被直接拒绝：对方停在加载界面、进不了房间，不是先进来再被踢出去。\n" +
            "关闭此项则任何人都能进（面板仍可继续登记名单）。\n" +
            "注意：刚装上模组时白名单是空的，先按快捷键把自己人或朋友登记进来再开放房间。\n" +
            "When enabled, players who are not whitelisted are rejected during the connection handshake and never enter the lobby.");

        EnforceBlacklist = file.Bind(
            "1. 基础 / General",
            "启用黑名单 / EnforceBlacklist",
            true,
            "是否把黑名单（同目录的 blacklist.txt）里的玩家拒之门外。\n" +
            "同样是连接阶段拒绝：对方连房间都进不来，理由里会带上房主填的拉黑原因。\n" +
            "黑名单判定只看 SteamID，玩家改名也绕不过去；面板里点“拉黑”即可登记。\n" +
            "黑名单优先级高于白名单：同一个人两边都写了，按黑名单处理（进不来）。\n" +
            "When enabled, blacklisted players are rejected during the connection handshake, even if their SteamID is whitelisted.");

        RecordHost = file.Bind(
            "1. 基础 / General",
            "记录房主自己 / RecordHost",
            false,
            "是否把房主本人也写进 playerlist.txt（默认关闭，名单通常只需要外人）。\n" +
            "Whether the host itself is written into playerlist.txt.");

        PauseIntercept = file.Bind(
            "1. 基础 / General",
            "暂停名单拦截 / PauseIntercept",
            false,
            "临时关闭名单拦截：白名单之外的玩家不再被拦，黑名单玩家也不再被拒。\n" +
            "适合先开房让朋友进来登记，或者临时放行所有人——名单照旧保留，只是暂时不生效。\n" +
            "恢复后，下一个连接进来的人才会按名单重新判定。\n" +
            "When enabled, connection-stage blocking is temporarily disabled while records continue normally.");

        NotifyOnKick = file.Bind(
            "1. 基础 / General",
            "名单提示 / NotifyOnKick",
            true,
            "当有人本该被拦却出现在房间里（连接阶段没拦住）时，是否在房主屏幕上弹一条提示。\n" +
            "这只是排查用的提示，不是踢人 —— 模组不会自动踢人。\n" +
            "Show a HUD tip on the host screen when someone the lists should have blocked somehow got in.");

        RejectUnidentified = file.Bind(
            "2. 高级 / Advanced",
            "认不出身份也拒绝 / RejectUnidentified",
            true,
            "连接阶段读不到对方 SteamID 时，是否照样拒绝这次连接（默认开启）。\n" +
            "开启后效果最干脆：读不到身份的人进不来，绝不会出现“先进房再被赶出去”。\n" +
            "只有当好友被误拦、且日志里写着“认不出对方身份”时，才建议关掉它 —— 关掉后这类人会直接进房，名单管不到他。\n" +
            "When enabled (default), connections whose SteamID cannot be read are rejected instead of being let in.");

        WhitelistRejectMessage = file.Bind(
            "1. 基础 / General",
            "白名单拦截提示 / WhitelistRejectMessage",
            "你不是该玩家的好友 / You are not a friend of this player",
            "白名单之外的玩家连接时，对方屏幕上看到的那句话。\n" +
            "默认给的是中英双语，想只留一种或换成自己的话，直接改这里即可；面板“设置”页也能改。\n" +
            "留空表示使用默认提示。太长会被截断，避免写坏游戏的定长字段。\n" +
            "Message shown to players rejected by the whitelist (empty = built-in default).");

        BlacklistRejectMessage = file.Bind(
            "1. 基础 / General",
            "黑名单拦截提示 / BlacklistRejectMessage",
            "你不是该玩家的好友 / You are not a friend of this player",
            "黑名单玩家连接时，对方屏幕上看到的那句话。\n" +
            "默认与白名单那句一样，方便统一口径；改成“你已被房主拉黑”之类更直白的话也完全可以。\n" +
            "如果拉黑时填了原因，模组会把原因接在这句后面：<提示> 原因：<原因>。\n" +
            "留空表示使用默认提示；太长会被截断，避免写坏游戏的定长字段。\n" +
            "Message shown to blacklisted players (empty = built-in default).");

        PanelKey = file.Bind(
            "2. 高级 / Advanced",
            "备用呼出键 / FallbackPanelKey",
            new KeyboardShortcut(KeyCode.None),
            "仅在未安装 LethalCompany_InputUtils 时生效的备用按键（默认不绑定）。\n" +
            "装了 InputUtils 请到游戏里“设置 → 按键绑定（Change keybinds）→ 白名单面板”自行绑定。\n" +
            "Fallback hotkey used only when LethalCompany_InputUtils is not installed (unbound by default).");
    }
}
