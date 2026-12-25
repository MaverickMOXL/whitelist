// whitelist v1.1.7 · 作者：BiliBiliMOXL
using System;
using System.Runtime.CompilerServices;
using BepInEx.Bootstrap;
using LethalConfig;
using LethalConfig.ConfigItems;

using whitelist.Localization;

namespace whitelist.Compat;

/// <summary>
/// LethalConfig 的接入层（软依赖）。
///
/// 目标很朴素：让玩家能在游戏内“LethalConfig → whitelist”里点勾选框改配置，而不用去翻 BepInEx 的 cfg 文件。
/// 没装 LethalConfig 时完全不影响功能，只是少了图形界面这一层。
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
}

/// <summary>真正引用 LethalConfig 类型的隔离类（未安装时不会被加载）。</summary>
internal static class LethalConfigBootstrap
{
    private static bool _registered;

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

        // 说明：PanelKey 是 KeyboardShortcut 类型，LethalConfig 没有对应的可视化控件，
        // 故意不注册（否则会显示成不可编辑项），玩家在 cfg 里改或用 InputUtils 绑键即可。
    }

    private static void AddText(BepInEx.Configuration.ConfigEntry<string> entry)
    {
        try
        {
            // TextInputFieldConfigItem 是 LethalConfig 1.4 之后才有的；老版本会抛异常，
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
