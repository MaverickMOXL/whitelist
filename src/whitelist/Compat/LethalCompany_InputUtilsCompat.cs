// whitelist v1.1.7 · 作者：BiliBiliMOXL
using System;
using System.Runtime.CompilerServices;
using BepInEx.Bootstrap;
using LethalCompanyInputUtils.Api;
using LethalCompanyInputUtils.BindingPathEnums;
using UnityEngine.InputSystem;
using whitelist.UI;

using whitelist.Localization;

namespace whitelist.Compat;

/// <summary>
/// LethalCompany_InputUtils 的接入层。
///
/// 关键点：这是"软依赖"。没装的情况下，本类里任何一行业务代码都不能被执行到，
/// 否则 JIT 在解析方法时就会因为找不到参照程序集而抛 TypeLoadException。
/// 做法是把真正碰 InputUtils 类型的代码全部挪进 <see cref="InputUtilsBootstrap"/>，
/// 并在入口方法上打 NoInlining + NoOptimization，确保只有确认"已安装"才会被 JIT 编译。
/// </summary>
internal static class InputUtilsCompat
{
    /// <summary>InputUtils 是否已安装。</summary>
    internal static bool Available { get; private set; }

    /// <summary>面板快捷键是否已经交给 InputUtils 管理（true 时插件不再轮询备用键）。</summary>
    internal static bool HasKeybind { get; private set; }

    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    internal static void Initialize()
    {
        try
        {
            Available = Chainloader.PluginInfos.ContainsKey(ModInfo.InputUtilsGuid);
        }
        catch (Exception)
        {
            Available = false;
        }

        if (!Available)
        {
            Plugin.Log?.LogInfo("LethalCompany_InputUtils not found: the panel can only be opened with the fallback key in the config file (unbound by default).");
            return;
        }

        try
        {
            InputUtilsBootstrap.Ensure();
            HasKeybind = true;
            Plugin.Log?.LogInfo("LethalCompany_InputUtils detected: find the panel action under Settings -> Key bindings.");
        }
        catch (Exception ex)
        {
            HasKeybind = false;
            Plugin.Log?.LogWarning($"InputUtils key registration failed, falling back to the config key: {ex.Message}");
        }
    }
}

/// <summary>真正引用 InputUtils 类型的隔离类（未安装时不会被加载）。</summary>
internal static class InputUtilsBootstrap
{
    private static Keybinds? _keybinds;

    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    internal static void Ensure()
    {
        if (_keybinds != null)
        {
            return;
        }

        _keybinds = new Keybinds();
        _keybinds.OpenPanel.performed += OnOpenPanel;
    }

    private static void OnOpenPanel(InputAction.CallbackContext context)
    {
        WhitelistPanel.Instance?.Toggle();
    }
}

/// <summary>
/// 面板快捷键声明。默认不绑定任何键（KeyboardControl.None / GamepadControl.None），
/// 由玩家自己在按键绑定界面设置，避免和别人的整合包抢键位。
/// </summary>
internal sealed class Keybinds : LcInputActions
{
    /// <summary>按键绑定界面里的分组名。</summary>
    public const string Section = "白名单 / Whitelist";

    /// <summary>打开/关闭白名单面板。</summary>
    [InputAction(KeyboardControl.None, Name = "打开白名单面板 / Open whitelist panel", GamepadControl = GamepadControl.None)]
    public InputAction OpenPanel { get; set; } = null!;
}
