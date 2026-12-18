// whitelist v1.1.6 · 作者：BiliBiliMOXL
using BepInEx.Configuration;
using UnityEngine;
using whitelist.Localization;

namespace whitelist.Settings;

/// <summary>
/// 模组配置（BepInEx 原生 cfg，LethalConfig 可用时会被注册成图形界面项）。
///
/// 配置项的 Key 采用"中文 / English"双写，保证玩家在 cfg 文件里手改、或在 LethalConfig 界面里看都读得懂；
/// 分组只保留三个：语言、基础（日常要用的）、高级（可能碰到兼容问题的）。
///
/// 1.1.6 起描述文本不再写死在源码里，而是走 Localization：语言项先绑定，后面每一项的描述
/// 再按当前语言取表，所以切换语言后 cfg 里新写入的注释就是对应语言。
/// 注意：Key 一个都不能改名，否则老玩家已有的配置会被当成新项重置。
/// </summary>
internal sealed class ModConfig
{
    /// <summary>界面语言（Auto = 跟随游戏/系统语言）。</summary>
    internal ConfigEntry<UiLang> Language { get; }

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
        // 语言项自己不能依赖语言，所以描述写成中英双语固定文本
        Language = file.Bind(
            "0. 语言 / Language",
            "界面语言 / Language",
            UiLang.Auto,
            "面板、配置描述、拦截提示使用的语言。\n" +
            "Language of the panel, config descriptions and reject messages.\n" +
            "Auto = 跟随游戏/系统语言（简体中文、英语、日语、韩语、俄语）；认不出来时用英语。\n" +
            "Auto follows the game system language; English is used when it cannot be detected.");

        // 从这里开始，后面的描述都要按当前语言取
        Loc.Bind(Language);

        RecordPlayers = file.Bind(
            "1. 基础 / General",
            "记录玩家 / RecordPlayers",
            true,
            Loc.T("cfg.recordPlayers.desc"));

        EnforceWhitelist = file.Bind(
            "1. 基础 / General",
            "启用白名单 / EnforceWhitelist",
            true,
            Loc.T("cfg.enforceWhitelist.desc"));

        EnforceBlacklist = file.Bind(
            "1. 基础 / General",
            "启用黑名单 / EnforceBlacklist",
            true,
            Loc.T("cfg.enforceBlacklist.desc"));

        RecordHost = file.Bind(
            "1. 基础 / General",
            "记录房主自己 / RecordHost",
            false,
            Loc.T("cfg.recordHost.desc"));

        PauseIntercept = file.Bind(
            "1. 基础 / General",
            "暂停名单拦截 / PauseIntercept",
            false,
            Loc.T("cfg.pauseIntercept.desc"));

        NotifyOnKick = file.Bind(
            "1. 基础 / General",
            "名单提示 / NotifyOnKick",
            true,
            Loc.T("cfg.notifyOnKick.desc"));

        RejectUnidentified = file.Bind(
            "2. 高级 / Advanced",
            "认不出身份也拒绝 / RejectUnidentified",
            true,
            Loc.T("cfg.rejectUnidentified.desc"));

        WhitelistRejectMessage = file.Bind(
            "1. 基础 / General",
            "白名单拦截提示 / WhitelistRejectMessage",
            Loc.T("reject.default"),
            Loc.T("cfg.whitelistMessage.desc"));

        BlacklistRejectMessage = file.Bind(
            "1. 基础 / General",
            "黑名单拦截提示 / BlacklistRejectMessage",
            Loc.T("reject.default"),
            Loc.T("cfg.blacklistMessage.desc"));

        PanelKey = file.Bind(
            "2. 高级 / Advanced",
            "备用呼出键 / FallbackPanelKey",
            new KeyboardShortcut(KeyCode.None),
            Loc.T("cfg.panelKey.desc"));

        // 玩家在游戏里改完语言，cfg 已经写盘；这里接一下事件，让面板立刻换语言
        Language.SettingChanged += (_, _) => Loc.Refresh();
    }
}
