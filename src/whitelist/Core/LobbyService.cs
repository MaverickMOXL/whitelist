// whitelist v1.1.0 · 作者：BiliBiliMOXL
using System;
using System.Collections.Generic;
using GameNetcodeStuff;
using UnityEngine;

namespace whitelist.Core;

/// <summary>房间内的一名玩家（面板绘制用的轻量快照，不持有任何需要释放的资源）。</summary>
internal struct LobbyPlayer
{
    /// <summary>玩家控制器；可能为空（槽位空闲/已离开）。</summary>
    internal PlayerControllerB? Controller;

    /// <summary>当前昵称。</summary>
    internal string Name;

    /// <summary>SteamID64（0 表示暂未取到）。</summary>
    internal ulong SteamId;

    /// <summary>是否是房主本人。</summary>
    internal bool IsHost;

    /// <summary>是否是本机玩家。</summary>
    internal bool IsLocal;

    /// <summary>是否已经死亡（死了也照样列出来，只是标一下）。</summary>
    internal bool IsDead;

    /// <summary>
    /// 这名玩家在游戏自带的玩家列表里是否会出现。
    /// 原版列表是按 isPlayerControlled 决定显不显示的，为 false 就属于"游戏内看不到、面板能看到"。
    /// </summary>
    internal bool InGameListVisible;

    /// <summary>名字在游戏里是否看不到（空名、整串遮蔽字符，或头顶名牌被压成透明）。</summary>
    internal bool NameHidden;
}

/// <summary>
/// 房间观察者：负责三件事
///  1. 每 0.5 秒刷新一次"房间内玩家"快照，给面板使用；
///  2. 房主在场且开启记录功能时，把新进房的玩家追加到 playerlist.txt；
///  3. 名单巡检：万一有人在连接阶段被漏过，只在房主屏幕上和日志里提示，绝不自动踢人。
///
/// 注意本类不负责"把谁请出去"：拦截发生在连接握手阶段（ConnectionApprovalPatch），
/// 也就是对方压根进不来。房间内踢人只剩面板上的手动操作（TryKick），由房主亲自点。
///
/// 为什么用轮询而不是监听进房事件：Lethal Company 的进房入口分散（大厅加入、邀请、重连、
/// 中途重进），轮询玩家数组更稳，且玩家最多 4 个，开销可以忽略。
/// </summary>
internal static class LobbyService
{
    private const float RefreshInterval = 0.5f;

    private static readonly List<LobbyPlayer> Snapshot = new List<LobbyPlayer>(4);
    private static readonly HashSet<ulong> WarnedThisRound = new HashSet<ulong>();
    private static float _timer;

    /// <summary>房间内玩家快照（外部只读）。</summary>
    internal static IReadOnlyList<LobbyPlayer> Players => Snapshot;

    /// <summary>当前是否由本机担任房主。</summary>
    internal static bool IsHosting
    {
        get
        {
            GameNetworkManager? manager = GameNetworkManager.Instance;
            return manager != null && manager.isHostingGame;
        }
    }

    /// <summary>由 Plugin.Update 驱动的定时刷新。</summary>
    internal static void Tick(float deltaTime)
    {
        _timer += deltaTime;
        if (_timer < RefreshInterval)
        {
            return;
        }

        _timer = 0f;
        RefreshSnapshot();
        RecordPlayers();
        AuditLists();
    }

    /// <summary>立刻刷新一次快照（面板打开时调用，避免刚开局要等半秒）。</summary>
    internal static void ForceRefresh()
    {
        _timer = 0f;
        RefreshSnapshot();
    }

    /// <summary>重新采集房间内玩家。</summary>
    private static void RefreshSnapshot()
    {
        Snapshot.Clear();

        StartOfRound? round = StartOfRound.Instance;
        if (round == null)
        {
            return;
        }

        PlayerControllerB[]? all = round.allPlayerScripts;
        if (all == null)
        {
            return;
        }

        PlayerControllerB? local = round.localPlayerController;
        bool hosting = IsHosting;

        for (int i = 0; i < all.Length; i++)
        {
            PlayerControllerB player = all[i];
            if (player == null)
            {
                continue;
            }

            // 已断开/未激活的对象不计入（LC 会把离开玩家的对象置为不激活）
            if (player.gameObject == null || !player.gameObject.activeInHierarchy)
            {
                continue;
            }

            // 判定"槽位上到底有没有人"：受控中、已死亡、或已经上报了 SteamID（正在连进来）
            // 三者满足任一就列出来。这里刻意不再只认 isPlayerControlled：
            // 死亡的人、以及被游戏列表隐藏起来的人，在面板里都要能看到，不做任何存活过滤。
            bool controlled = player.isPlayerControlled;
            bool dead = player.isPlayerDead;
            bool isLocal = local != null && player == local;
            ulong steamId = SteamIds.Normalize(player.playerSteamId);

            if (!controlled && !dead && !isLocal && steamId == 0UL)
            {
                continue; // 空槽位：没人占着，不列
            }

            Snapshot.Add(new LobbyPlayer
            {
                Controller = player,
                Name = PlayerListStore.SanitizeName(player.playerUsername),
                SteamId = steamId,
                IsHost = hosting && isLocal,
                IsLocal = isLocal,
                IsDead = dead,
                InGameListVisible = controlled,
                NameHidden = IsNameHiddenInGame(player, local, player.playerUsername),
            });
        }
    }

    /// <summary>
    /// 这名玩家的名字在游戏里是否看不到。游戏内玩家列表和头顶名牌读的都是 playerUsername，
    /// 所以空名、整串问号/星号这类遮蔽字符，以及头顶名牌被压到透明（usernameAlpha ≈ 0），
    /// 在游戏里表现就是"看不到名字"，而面板照样能拿到真名。
    /// </summary>
    private static bool IsNameHiddenInGame(PlayerControllerB player, PlayerControllerB? local, string? rawName)
    {
        if (string.IsNullOrWhiteSpace(rawName) || IsMaskedName(rawName!))
        {
            return true;
        }

        // 本机自己的头顶名牌本来就是隐藏的，不算"被隐藏"
        if (local != null && player == local)
        {
            return false;
        }

        // 名牌透明度：接近 0 说明名字在这个玩家头上不显示
        CanvasGroup? alpha = player.usernameAlpha;
        return alpha != null && alpha.alpha <= 0.01f;
    }

    /// <summary>整串都是问号/星号/方块这类遮蔽字符时返回 true（如 "***"、"???"、"。***"）。</summary>
    private static bool IsMaskedName(string raw)
    {
        bool sawVisible = false;
        for (int i = 0; i < raw.Length; i++)
        {
            char c = raw[i];
            switch (c)
            {
                case ' ':
                case '?':
                case '？':
                case '*':
                case '＊':
                case '#':
                case '＃':
                case '□':
                case '■':
                case '…':
                case '.':
                case '_':
                case '-':
                    continue;
                default:
                    sawVisible = true;
                    break;
            }

            if (sawVisible)
            {
                return false;
            }
        }

        return true; // 全是遮蔽字符
    }

    /// <summary>把房间内的玩家写进 playerlist.txt（记录开关关闭时直接跳过）。</summary>
    private static void RecordPlayers()
    {
        if (Plugin.Cfg == null || !Plugin.Cfg.RecordPlayers.Value)
        {
            return;
        }

        if (!IsHosting)
        {
            return; // 只有房主需要记录，客户端不落盘
        }

        bool recordHost = Plugin.Cfg.RecordHost.Value;
        bool changed = false;

        for (int i = 0; i < Snapshot.Count; i++)
        {
            LobbyPlayer player = Snapshot[i];
            if (player.IsLocal && !recordHost)
            {
                continue;
            }

            if (Plugin.Players.Record(player.SteamId, player.Name))
            {
                changed = true;
            }
        }

        if (changed)
        {
            Plugin.Players.FlushIfDirty();
        }
    }

    /// <summary>
    /// 名单巡检（只提示，不踢人）：拦截已经在连接阶段做完了，这里只是"万一漏进来"的观测点。
    /// 名字/ID 都来自客户端上报，拿不到 SteamID（0）时一律跳过，绝不误判。
    /// </summary>
    private static void AuditLists()
    {
        if (Plugin.Cfg == null || !IsHosting)
        {
            WarnedThisRound.Clear();
            return;
        }

        bool enforceWhitelist = Plugin.Cfg.EnforceWhitelist.Value;
        bool enforceBlacklist = Plugin.Cfg.EnforceBlacklist.Value;
        // 暂停拦截时跳过巡检提示（名单照旧保留）；两个名单开关都关时也跳过。
        if (Plugin.Cfg.PauseIntercept.Value || !enforceWhitelist && !enforceBlacklist)
        {
            WarnedThisRound.Clear();
            return;
        }

        for (int i = 0; i < Snapshot.Count; i++)
        {
            LobbyPlayer player = Snapshot[i];
            if (player.IsLocal || player.SteamId == 0UL)
            {
                continue;
            }

            bool banned = enforceBlacklist
                          && Plugin.Blacklist != null
                          && Plugin.Blacklist.TryGet(player.SteamId, out _);

            bool outside = enforceWhitelist && !Plugin.Whitelist.Contains(player.SteamId);
            if (!banned && !outside)
            {
                WarnedThisRound.Remove(player.SteamId);
                continue;
            }

            if (!WarnedThisRound.Add(player.SteamId))
            {
                continue; // 这一局已经提示过，别刷屏
            }

            string why = banned ? "在黑名单中" : "不在白名单中";
            Plugin.Log?.LogWarning($"名单巡检：{player.Name}（{player.SteamId}）{why}，但已经进入房间。说明连接阶段没拦住，请把日志反馈给作者。");
            Notify("名单巡检", $"{player.Name} {why}，但已经进房（连接阶段没拦住，请查看日志）。");
        }
    }

    /// <summary>
    /// 把玩家踢出房间。只有房主能执行；失败时给出原因，供面板提示。
    /// </summary>
    internal static bool TryKick(PlayerControllerB? player, out string reason)
    {
        if (player == null)
        {
            reason = "玩家已离开";
            return false;
        }

        if (!IsHosting)
        {
            reason = "只有房主可以踢人";
            return false;
        }

        StartOfRound? round = StartOfRound.Instance;
        if (round == null)
        {
            reason = "大厅尚未就绪";
            return false;
        }

        if (round.localPlayerController == player)
        {
            reason = "不能踢出自己";
            return false;
        }

        try
        {
            // playerClientId 是 ulong（0~3 的槽位号），KickPlayer 收 int，直接窄化即可
            round.KickPlayer((int)player.playerClientId);
            reason = "已踢出";
            return true;
        }
        catch (Exception ex)
        {
            reason = "踢出失败：" + ex.Message;
            return false;
        }
    }

    /// <summary>
    /// 在房主屏幕上弹一条 HUD 提示（可在配置里关掉）。
    /// 失败不抛异常：HUD 未就绪时静默跳过，功能本身不受影响。
    /// </summary>
    internal static void Notify(string title, string message)
    {
        if (Plugin.Cfg != null && !Plugin.Cfg.NotifyOnKick.Value)
        {
            return;
        }

        try
        {
            HUDManager? hud = HUDManager.Instance;
            if (hud != null)
            {
                hud.DisplayTip(title, message, false, false, string.Empty);
            }
        }
        catch (Exception)
        {
            // 忽略：HUD 尚未初始化
        }
    }

    /// <summary>清空快照（离开大厅/切场景时调用）。</summary>
    internal static void Clear()
    {
        Snapshot.Clear();
        WarnedThisRound.Clear();
        _timer = 0f;
    }
}
