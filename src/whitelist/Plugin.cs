// whitelist 1.0.0 · 作者：BiliBiliMOXL
using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using whitelist.Compat;
using whitelist.Core;
using whitelist.Settings;
using whitelist.UI;

using whitelist.Localization;

namespace whitelist;

/// <summary>
/// 模组入口。装配顺序刻意做成"失败也不炸游戏"：
/// 读名单 → 打补丁 → 建面板 → 注册配置界面，任何一步出错都只写日志，不影响玩家进游戏。
/// </summary>
[BepInDependency("com.rune580.LethalCompanyInputUtils", BepInDependency.DependencyFlags.SoftDependency)]
[BepInDependency("ainavt.lc.lethalconfig", BepInDependency.DependencyFlags.SoftDependency)]
[BepInPlugin(MyPluginInfo.Id, MyPluginInfo.Name, MyPluginInfo.Version)]
[BepInDependency(ModInfo.InputUtilsGuid, BepInDependency.DependencyFlags.SoftDependency)]
[BepInDependency(ModInfo.LethalConfigGuid, BepInDependency.DependencyFlags.SoftDependency)]
[BepInProcess("Lethal Company.exe")]
public class Plugin : BaseUnityPlugin
{
    /// <summary>日志出口（供各个核心类直接使用）。</summary>
    internal static ManualLogSource Log { get; private set; } = null!;

    /// <summary>配置。</summary>
    internal static ModConfig Cfg { get; private set; } = null!;

    /// <summary>playerlist.txt 的记录仓库。</summary>
    internal static PlayerListStore Players { get; private set; } = null!;

    /// <summary>whitelist.txt 的白名单仓库。</summary>
    internal static WhitelistStore Whitelist { get; private set; } = null!;

    /// <summary>blacklist.txt 的黑名单仓库。</summary>
    internal static BlacklistStore Blacklist { get; private set; } = null!;

    private Harmony? _harmony;
    private float _fallbackKeyTimer;

    private void Awake()
    {
        Log = Logger;

        try
        {
            Cfg = new ModConfig(Config);

            Players = new PlayerListStore(ModInfo.PlayerListPath);
            Players.Load();

            Whitelist = new WhitelistStore(ModInfo.WhitelistPath);
            Whitelist.Load();

            Blacklist = new BlacklistStore(ModInfo.BlacklistPath);
            Blacklist.Load();
        }
        catch (Exception ex)
        {
            // 配置/文件层出问题时也必须让游戏能正常跑，这里只记录不抛出
            Log.LogError($"Initialization failed: {ex}");
            Cfg ??= new ModConfig(base.Config);
        }

        InstallPatches();
        InputUtilsCompat.Initialize();

        GameObject panelObject = new GameObject("whitelist_panel");
        panelObject.transform.SetParent(transform, false);
        panelObject.hideFlags = HideFlags.HideAndDontSave;
        panelObject.AddComponent<WhitelistPanel>();

        LethalConfigCompat.Register();

        Log.LogInfo($"whitelist v{MyPluginInfo.Version} loaded; data directory: {ModInfo.ModDirectory}");
        Log.LogInfo($"Whitelist {Whitelist.Count}, blacklist {(Blacklist == null ? 0 : Blacklist.Count)}, recorded players {Players.Count}; " +
                    $"record players {(Cfg.RecordPlayers.Value ? "on" : "off")}, whitelist enforcement {(Cfg.EnforceWhitelist.Value ? "on" : "off")}, " +
                    $"blacklist enforcement {(Cfg.EnforceBlacklist.Value ? "on" : "off")}.");

        if (Cfg.EnforceWhitelist.Value && Whitelist.Count == 0)
        {
            Log.LogWarning("Whitelist enforcement is on but the whitelist is empty: nobody can join. Add yourself or a friend (or register from the panel) before opening the lobby.");
        }
    }

    private void Update()
    {
        LobbyService.Tick(Time.unscaledDeltaTime);

        // LethalConfig 的清空按钮是「点两次」的：待确认态超时后要把按钮文字退回去
        LethalConfigCompat.Tick();

        WhitelistPanel? panel = WhitelistPanel.Instance;
        if (panel == null)
        {
            return;
        }

        // 没有 InputUtils 时用 BepInEx 备用键（默认未绑定，所以平时什么都不会发生）
        if (!InputUtilsCompat.HasKeybind)
        {
            _fallbackKeyTimer += Time.unscaledDeltaTime;
            if (_fallbackKeyTimer >= 0.1f)
            {
                _fallbackKeyTimer = 0f;
                KeyboardShortcut shortcut = Cfg.PanelKey.Value;
                if (shortcut.MainKey != KeyCode.None && shortcut.IsDown())
                {
                    panel.Toggle();
                }
            }
        }

        panel.Tick();
    }

    private void OnDestroy()
    {
        try
        {
            Players?.FlushIfDirty();
        }
        catch (Exception ex)
        {
            Log?.LogWarning($"Shutdown save failed: {ex.Message}");
        }

        try
        {
            _harmony?.UnpatchSelf();
        }
        catch (Exception)
        {
            // 忽略：卸载阶段补丁已随程序集一起卸载
        }
    }

    private void OnApplicationQuit()
    {
        try
        {
            Players?.FlushIfDirty();
        }
        catch (Exception)
        {
            // 忽略：退出阶段写盘失败不影响游戏退出
        }
    }

    /// <summary>安装 Harmony 补丁；失败时记录日志并继续跑（此时名单拦截不生效，房间内也不会自动踢人）。</summary>
    private void InstallPatches()
    {
        try
        {
            _harmony = new Harmony(MyPluginInfo.Id);
            _harmony.PatchAll(typeof(Plugin).Assembly);
        }
        catch (Exception ex)
        {
            Log.LogWarning($"Patch install failed, list blocking will not work (the mod never auto-kicks): {ex.Message}");
        }
    }
}
