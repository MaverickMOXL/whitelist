// whitelist 1.0.0 · 作者：BiliBiliMOXL
using System;
using System.IO;
using System.Runtime.CompilerServices;
using BepInEx.Bootstrap;
using LethalConfig;
using LethalConfig.ConfigItems;
using UnityEngine;

using whitelist.Core;
using whitelist.Localization;

namespace whitelist.Compat;

/// <summary>
/// LethalConfig 的接入层（软依赖）。
///
/// 目标很朴素：让玩家能在游戏内“LethalConfig → whitelist”里点勾选框改配置，而不用去翻 BepInEx 的 cfg 文件。
/// 没装 LethalConfig 时完全不影响功能，只是少了图形界面这一层。
///
/// 这里还挂了两个按钮项（LethalConfig 的 GenericButtonConfigItem）：
/// 「一键清空白名单列表」「一键清空黑名单列表」，第一次点进待确认态（按钮文字变成确认提示），
/// 10 秒内再点一次才真清空，超时自动回到初始文字，不用再额外塞一个确认开关进 cfg。
/// </summary>
internal static class LethalConfigCompat
{
    /// <summary>LethalConfig 是否已安装。</summary>
    internal static bool Available { get; private set; }

    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    internal static void Register()
    {
        try
        {
            Available = Chainloader.PluginInfos.ContainsKey(ModInfo.LethalConfigGuid);
        }
        catch (Exception)
        {
            Available = false;
        }

        if (!Available)
        {
            Plugin.Log?.LogInfo("LethalConfig not found: edit BepInEx/config/maverickmoxl.whitelist.cfg instead; functionality is unaffected.");
            return;
        }

        try
        {
            LethalConfigBootstrap.Register();
            Plugin.Log?.LogInfo("Registered config entries with LethalConfig.");
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"LethalConfig registration failed, please edit the cfg file: {ex.Message}");
        }
    }

    /// <summary>
    /// 每帧调用一次：清空按钮的待确认态超时后把按钮文字改回原样，避免一直挂着「再点一次确认」。
    /// 没装 LethalConfig 时直接返回，不会碰到任何 LethalConfig 类型。
    /// </summary>
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    internal static void Tick()
    {
        if (!Available)
        {
            return;
        }

        try
        {
            LethalConfigBootstrap.Tick();
        }
        catch (Exception)
        {
            // 面板刷新失败不值得刷屏：按钮文字退不回去也只是显示问题
        }
    }
}

/// <summary>真正引用 LethalConfig 类型的隔离类（未安装时不会被加载）。</summary>
internal static class LethalConfigBootstrap
{
    /// <summary>「再点一次确认」的有效时间（秒），超时自动取消。</summary>
    private const float ClearConfirmSeconds = 10f;

    private static bool _registered;

    private static GenericButtonConfigItem? _clearWhitelistButton;
    private static GenericButtonConfigItem? _clearBlacklistButton;
    private static float _whitelistPendingUntil;
    private static float _blacklistPendingUntil;

    /// <summary>上次写到按钮上的剩余秒数：只在秒数变化时才改按钮文字，免得每帧都碰 UI。</summary>
    private static int _whiteCountdown = -1;
    private static int _blackCountdown = -1;

    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    internal static void Register()
    {
        if (_registered)
        {
            return;
        }

        _registered = true;

        // 每一项单独 try：某一项因为 LethalConfig 版本差异注册失败时，其余项照常出现
        AddBool(Plugin.Cfg.RecordPlayers);
        AddBool(Plugin.Cfg.EnforceWhitelist);
        AddBool(Plugin.Cfg.EnforceBlacklist);
        AddBool(Plugin.Cfg.RecordHost);
        AddBool(Plugin.Cfg.NotifyOnKick);
        AddBool(Plugin.Cfg.RejectUnidentified);
        AddText(Plugin.Cfg.WhitelistRejectMessage);
        AddText(Plugin.Cfg.BlacklistRejectMessage);
        AddClearButtons();

        // 说明：PanelKey 是 KeyboardShortcut 类型，LethalConfig 没有对应的可视化控件，
        // 故意不注册（否则会显示成不可编辑项），玩家在 cfg 里改或用 InputUtils 绑键即可。
    }

    /// <summary>待确认态：每秒把按钮上的剩余秒数往下数，超时自动取消并复位成普通文字。</summary>
    internal static void Tick()
    {
        float now = Time.realtimeSinceStartup;

        if (_whitelistPendingUntil > 0f)
        {
            if (now >= _whitelistPendingUntil)
            {
                _whitelistPendingUntil = 0f;
                _whiteCountdown = -1;
                RefreshButtonText(whitelist: true);
            }
            else
            {
                int left = Mathf.CeilToInt(_whitelistPendingUntil - now);
                if (left != _whiteCountdown)
                {
                    _whiteCountdown = left;
                    RefreshButtonText(whitelist: true);
                }
            }
        }

        if (_blacklistPendingUntil > 0f)
        {
            if (now >= _blacklistPendingUntil)
            {
                _blacklistPendingUntil = 0f;
                _blackCountdown = -1;
                RefreshButtonText(whitelist: false);
            }
            else
            {
                int left = Mathf.CeilToInt(_blacklistPendingUntil - now);
                if (left != _blackCountdown)
                {
                    _blackCountdown = left;
                    RefreshButtonText(whitelist: false);
                }
            }
        }
    }

    private static void AddClearButtons()
    {
        // 用和开关同一组 section，玩家在同一个分组里就能看到清空按钮
        string section = Plugin.Cfg.RecordPlayers.Definition.Section;

        _clearWhitelistButton = AddButton(
            section,
            Loc.T("cfg.clearWhite.name"),
            Loc.T("cfg.clearWhite.desc"),
            Loc.T("clear.button.white"),
            OnClearWhitelistClicked);

        _clearBlacklistButton = AddButton(
            section,
            Loc.T("cfg.clearBlack.name"),
            Loc.T("cfg.clearBlack.desc"),
            Loc.T("clear.button.black"),
            OnClearBlacklistClicked);
    }

    private static GenericButtonConfigItem? AddButton(
        string section,
        string name,
        string description,
        string buttonText,
        Action onClick)
    {
        try
        {
            GenericButtonConfigItem item = new GenericButtonConfigItem(
                section,
                name,
                description,
                buttonText,
                onClick.Invoke);

            LethalConfigManager.AddConfigItem(item);
            return item;
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"LethalConfig button registration failed ({name}): {ex.Message}");
            return null;
        }
    }

    private static void OnClearWhitelistClicked()
    {
        if (_whitelistPendingUntil > 0f && Time.realtimeSinceStartup < _whitelistPendingUntil)
        {
            _whitelistPendingUntil = 0f;
            ClearWhitelistNow();
            return;
        }

        _whitelistPendingUntil = Time.realtimeSinceStartup + ClearConfirmSeconds;
        RefreshButtonText(whitelist: true);
        LobbyService.Notify(Loc.T("clear.confirm.title"), Loc.F("clear.confirm.white", (int)ClearConfirmSeconds));
    }

    private static void OnClearBlacklistClicked()
    {
        if (_blacklistPendingUntil > 0f && Time.realtimeSinceStartup < _blacklistPendingUntil)
        {
            _blacklistPendingUntil = 0f;
            ClearBlacklistNow();
            return;
        }

        _blacklistPendingUntil = Time.realtimeSinceStartup + ClearConfirmSeconds;
        RefreshButtonText(whitelist: false);
        LobbyService.Notify(Loc.T("clear.confirm.title"), Loc.F("clear.confirm.black", (int)ClearConfirmSeconds));
    }

    private static void ClearWhitelistNow()
    {
        ListMaintenance.ClearResult result = ListMaintenance.ClearWhitelist();
        RefreshButtonText(whitelist: true);

        if (!result.Success)
        {
            LobbyService.Notify(Loc.T("clear.confirm.title"), Loc.T("clear.failed"));
            return;
        }

        if (result.WasEmpty)
        {
            LobbyService.Notify(Loc.T("clear.confirm.title"), Loc.T("clear.empty"));
            return;
        }

        LobbyService.Notify(
            Loc.T("clear.confirm.title"),
            Loc.F("clear.done.white", result.Removed, BackupName(result.BackupPath)));
    }

    private static void ClearBlacklistNow()
    {
        ListMaintenance.ClearResult result = ListMaintenance.ClearBlacklist();
        RefreshButtonText(whitelist: false);

        if (!result.Success)
        {
            LobbyService.Notify(Loc.T("clear.confirm.title"), Loc.T("clear.failed"));
            return;
        }

        if (result.WasEmpty)
        {
            LobbyService.Notify(Loc.T("clear.confirm.title"), Loc.T("clear.empty"));
            return;
        }

        LobbyService.Notify(
            Loc.T("clear.confirm.title"),
            Loc.F("clear.done.black", result.Removed, BackupName(result.BackupPath)));
    }

    private static string BackupName(string backupPath) =>
        backupPath.Length == 0 ? Loc.T("clear.backup.none") : Path.GetFileName(backupPath);

    private static void RefreshButtonText(bool whitelist)
    {
        GenericButtonConfigItem? item = whitelist ? _clearWhitelistButton : _clearBlacklistButton;
        if (item == null)
        {
            return;
        }

        float until = whitelist ? _whitelistPendingUntil : _blacklistPendingUntil;
        float left = until - Time.realtimeSinceStartup;
        bool pending = until > 0f && left > 0f;

        try
        {
            item.ButtonOptions.ButtonText = pending
                ? Loc.F(
                    whitelist ? "clear.button.white.pending" : "clear.button.black.pending",
                    Mathf.Max(1, Mathf.CeilToInt(left)))
                : Loc.T(whitelist ? "clear.button.white" : "clear.button.black");
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"LethalConfig button refresh failed: {ex.Message}");
        }
    }

    private static void AddText(BepInEx.Configuration.ConfigEntry<string> entry)
    {
        try
        {
            // TextInputFieldConfigItem 是 LethalConfig 1.4 之后才有的；版本较低的装了会抛异常，
            // 被这里接住，玩家改 cfg 或面板「设置」页照样能编辑。
            LethalConfigManager.AddConfigItem(new TextInputFieldConfigItem(entry));
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"LethalConfig text entry registration failed ({entry.Definition.Key}): {ex.Message}");
        }
    }

    private static void AddBool(BepInEx.Configuration.ConfigEntry<bool> entry)
    {
        try
        {
            LethalConfigManager.AddConfigItem(new BoolCheckBoxConfigItem(entry));
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"LethalConfig entry registration failed ({entry.Definition.Key}): {ex.Message}");
        }
    }
}
