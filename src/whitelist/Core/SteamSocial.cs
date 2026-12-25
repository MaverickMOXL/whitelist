// whitelist v1.1.7 · 作者：BiliBiliMOXL
using System;
using System.Collections.Generic;

namespace whitelist.Core;

/// <summary>一条从 Steam 读到的社交条目：可能是好友，也可能是与我同处某个群组的好友。</summary>
internal sealed class SteamSocialEntry
{
    /// <summary>SteamID64（唯一键）。</summary>
    internal ulong SteamId { get; set; }

    /// <summary>Steam 昵称（读不到时为空字符串）。</summary>
    internal string Name { get; set; } = string.Empty;

    /// <summary>是否在我的好友列表里。</summary>
    internal bool IsFriend { get; set; }

    /// <summary>是否与我同处至少一个 Steam 群组。</summary>
    internal bool IsClanMember { get; set; }
}

/// <summary>
/// 手动读取当前登录 Steam 账号的好友与同群好友。
///
/// 设计约定（和模组其它 Steam 相关代码保持同一种谨慎）：
///  - 只在玩家点按钮时读一次，不在启动时读、不做定时轮询——不点就不碰 Steam；
///  - 只用 Facepunch.Steamworks 的公开高层接口（SteamFriends.GetFriends / GetFriendsClanMembers），
///    编译期就能校验签名，读失败最多是空列表或者一条错误提示，不会把游戏带崩；
///  - 群组方面：这套封装没有“按群组列出成员”的公开入口，所以给的是
///    “好友中与我同处至少一个群组的人”合集，具体限制在面板上写明；
///    不去调内部包装器或原生 vtable 强凑“我加入的群组”列表，那种玩法有崩游戏的风险；
///  - 结果只放内存，不写盘：谁进白名单/黑名单仍然由 whitelist.txt、blacklist.txt 决定。
/// </summary>
internal static class SteamSocial
{
    /// <summary>单次最多保留的条目数，好友特别多时也不至于把面板撑爆。</summary>
    private const int MaxEntries = 800;

    private static readonly List<SteamSocialEntry> Items = new List<SteamSocialEntry>();
    private static readonly Dictionary<ulong, SteamSocialEntry> Index = new Dictionary<ulong, SteamSocialEntry>();

    /// <summary>好友/同群好友条目（同群好友排前面，其余按昵称排序）。</summary>
    internal static IReadOnlyList<SteamSocialEntry> Entries => Items;

    /// <summary>本次读到的好友人数。</summary>
    internal static int FriendCount { get; private set; }

    /// <summary>本次读到的同群好友人数（好友中与我同处至少一个群组的人）。</summary>
    internal static int ClanMemberCount { get; private set; }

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
        Index.Clear();
        FriendCount = 0;
        ClanMemberCount = 0;
        ErrorKey = null;
        ErrorDetail = null;
        HasFetched = true;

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
                Collect(friend, friend.IsFriend, false);
            }

            // 同群好友单独读一遍：这一步失败不影响上面已经拿到的好友列表
            try
            {
                // ClanMember 标记是「和我在同一个群组」，不保证是好友，所以这里按真实标记来
                foreach (Steamworks.Friend friend in Steamworks.SteamFriends.GetFriendsClanMembers())
                {
                    Collect(friend, friend.IsFriend, true);
                }
            }
            catch (Exception ex)
            {
                Plugin.Log?.LogWarning($"SteamSocial: clan-mate friends read failed - {ex.Message}");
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

    /// <summary>把一条 Friend 并进结果集（同一人可能既在好友列表又在同群列表里）。</summary>
    private static void Collect(Steamworks.Friend friend, bool isFriend, bool isClanMember)
    {
        ulong steamId = friend.Id.Value;
        if (steamId == 0UL || steamId == Steamworks.SteamClient.SteamId.Value)
        {
            return; // 0 是坏数据，自己那条不列出来——给自己加名单没意义
        }

        if (!Index.TryGetValue(steamId, out SteamSocialEntry? entry))
        {
            if (Items.Count >= MaxEntries)
            {
                return;
            }

            entry = new SteamSocialEntry
            {
                SteamId = steamId,
                Name = friend.Name ?? string.Empty,
            };
            Index[steamId] = entry;
            Items.Add(entry);
        }

        if (isFriend)
        {
            entry.IsFriend = true;
        }

        if (isClanMember)
        {
            entry.IsClanMember = true;
        }

        if (!entry.IsFriend && !entry.IsClanMember)
        {
            // 两种来源都不是（理论上不会走到），别留一条没有出处的空条目
            Index.Remove(steamId);
            Items.Remove(entry);
        }
    }

    /// <summary>排序并统计：同群好友在前（更可能是想拉进白名单的人），其余按昵称排序。</summary>
    private static void Finish()
    {
        Items.Sort(static (a, b) =>
        {
            int byClan = b.IsClanMember.CompareTo(a.IsClanMember);
            if (byClan != 0)
            {
                return byClan;
            }

            return StringComparer.OrdinalIgnoreCase.Compare(a.Name, b.Name);
        });

        int friends = 0;
        int clanMembers = 0;
        for (int i = 0; i < Items.Count; i++)
        {
            if (Items[i].IsFriend)
            {
                friends++;
            }

            if (Items[i].IsClanMember)
            {
                clanMembers++;
            }
        }

        FriendCount = friends;
        ClanMemberCount = clanMembers;
    }
}
