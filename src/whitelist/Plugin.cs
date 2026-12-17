// whitelist v1.1.0 · 作者：BiliBiliMOXL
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
            Log.LogError($"初始化失败：{ex}");
            Cfg ??= new ModConfig(base.Config);
        }

        InstallPatches();
        InputUtilsCompat.Initialize();

        GameObject panelObject = new GameObject("whitelist_panel");
        panelObject.transform.SetParent(transform, false);
        panelObject.hideFlags = HideFlags.HideAndDontSave;
        panelObject.AddComponent<WhitelistPanel>();

        LethalConfigCompat.Register();

        Log.LogInfo($"whitelist v{MyPluginInfo.Version} 已加载：数据目录 {ModInfo.ModDirectory}");
        Log.LogInfo($"当前白名单 {Whitelist.Count} 人、黑名单 {(Blacklist == null ? 0 : Blacklist.Count)} 人，已记录玩家 {Players.Count} 人；" +
                    $"记录功能 {(Cfg.RecordPlayers.Value ? "开" : "关")}，白名单拦截 {(Cfg.EnforceWhitelist.Value ? "开" : "关")}，" +
                    $"黑名单拦截 {(Cfg.EnforceBlacklist.Value ? "开" : "关")}。");

        if (Cfg.EnforceWhitelist.Value && Whitelist.Count == 0)
        {
            Log.LogWarning("白名单拦截已开启但名单是空的：现在任何人都进不来。先用自己的账号或朋友试一次，或用面板登记后再开放房间。");
        }
    }

    private void Update()
    {
        LobbyService.Tick(Time.unscaledDeltaTime);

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
            Log?.LogWarning($"收尾写入失败：{ex.Message}");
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
            Log.LogWarning($"补丁安装失败，名单拦截将不生效（模组不会自动踢人）：{ex.Message}");
        }
    }
}
