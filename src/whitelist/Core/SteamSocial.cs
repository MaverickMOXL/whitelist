// whitelist 1.0.0 · 作者：BiliBiliMOXL
using System;
using System.Collections.Generic;

namespace whitelist.Core;

/// <summary>一条从 Steam 读到的社交条目：当前只有一个来源，就是我的 Steam 好友列表。</summary>
internal sealed class SteamSocialEntry
{
    /// <summary>SteamID64（唯一键）。</summary>
    internal ulong SteamId { get; set; }

    /// <summary>Steam 昵称（读不到时为空字符串）。</summary>
    internal string Name { get; set; } = string.Empty;

    /// <summary>是否在我的好友列表里（好友列表读到的条目恒为 true）。</summary>
    internal bool IsFriend { get; set; }
}

/// <summary>
/// 手动读取当前登录 Steam 账号的好友。
///
/// 设计约定（和模组其它 Steam 相关代码保持同一种谨慎）：
///  - 只在玩家点按钮时读一次，不在启动时读、不做定时轮询，不点就不碰 Steam；
///  - 只用 Facepunch.Steamworks 的公开高层接口 SteamFriends.GetFriends，
///    编译期就能校验签名，读失败最多是空列表或者一条错误提示，不会把游戏带崩；
///  - 只读好友，不读群组：群组成员本来就不该成为白名单依据，这套封装也没有可靠的
///    “我加入的群组/群成员”公开入口，硬凑要靠内部包装器或原生 vtable，有崩游戏的风险；
///  - 结果只放内存，不写盘：谁进白名单/黑名单仍然由 whitelist.txt、blacklist.txt 决定。
/// </summary>
internal static class SteamSocial
{
    /// <summary>单次最多保留的条目数，好友特别多时也不至于把面板撑爆。</summary>
    private const int MaxEntries = 800;

    private static readonly List<SteamSocialEntry> Items = new List<SteamSocialEntry>();
    private static readonly HashSet<ulong> Seen = new HashSet<ulong>();

    /// <summary>好友条目（按昵称排序）。</summary>
    internal static IReadOnlyList<SteamSocialEntry> Entries => Items;

    /// <summary>本次读到的好友人数。</summary>
    internal static int FriendCount { get; private set; }

    /// <summary>
    /// 数据版本号：每次重新读取 +1。
    /// 面板拿它判断"勾选的 SteamID 还需不需要重新裁剪""状态行文案要不要重算"，省掉每帧空转。
    /// </summary>
    internal static int Revision { get; private set; }

    /// <summary>是否已经点过按钮读过一次（决定按钮显示“读取”还是“重新读取”）。</summary>
    internal static bool HasFetched { get; private set; }

    /// <summary>失败时的本地化文案 key（null 表示这次没有差错）。</summary>
    internal static string? ErrorKey { get; private set; }

    /// <summary>失败细节（用于 steam.err.failed 的占位符，也写进日志）。</summary>
    internal static string? ErrorDetail { get; private set; }

    /// <summary>手动读取一次：清空旧结果后重新请求 Steam，失败只记录原因，不抛异常。</summary>
    internal static void Refresh()
    {
        Items.Clear();
        Seen.Clear();
        FriendCount = 0;
        ErrorKey = null;
        ErrorDetail = null;
        HasFetched = true;
        Revision++;

        try
        {
            // Steam 客户端没起来（或者当前账号没登录）时先别去问，省得后面一串空结果
            if (!Steamworks.SteamClient.IsValid)
            {
                ErrorKey = "steam.err.notReady";
                Plugin.Log?.LogWarning("SteamSocial: Steam client is not ready.");
                return;
            }

            foreach (Steamworks.Friend friend in Steamworks.SteamFriends.GetFriends())
            {
                // 好友列表里本来就是好友，但 IsFriend 也照实读，避免把「已拉黑/已删除」的人算成好友
                Collect(friend, friend.IsFriend);
            }

            Finish();
        }
        catch (Exception ex)
        {
            ErrorKey = "steam.err.failed";
            ErrorDetail = ex.GetType().Name + ": " + ex.Message;
            Plugin.Log?.LogWarning($"SteamSocial: refresh failed - {ex}");
            Finish();
        }
    }

    /// <summary>把一条 Friend 并进结果集（同一个 SteamID 只留一条）。</summary>
    private static void Collect(Steamworks.Friend friend, bool isFriend)
    {
        ulong steamId = friend.Id.Value;
        if (steamId == 0UL || steamId == Steamworks.SteamClient.SteamId.Value)
        {
            return; // 0 是坏数据，自己那条不列出来，给自己加名单没意义
        }

        if (!isFriend)
        {
            return; // 只认好友列表里读到的条目，其它来源一律不收
        }

        if (Seen.Contains(steamId))
        {
            return;
        }

        if (Items.Count >= MaxEntries)
        {
            return;
        }

        Seen.Add(steamId);
        Items.Add(new SteamSocialEntry
        {
            SteamId = steamId,
            Name = friend.Name ?? string.Empty,
            IsFriend = true,
        });
    }

    /// <summary>排序并统计：好友按昵称排序，人数就是列表长度。</summary>
    private static void Finish()
    {
        Items.Sort(static (a, b) => StringComparer.OrdinalIgnoreCase.Compare(a.Name, b.Name));
        FriendCount = Items.Count;
    }
}
