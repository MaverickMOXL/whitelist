// whitelist 1.0.0 · 作者：BiliBiliMOXL
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

using whitelist.Localization;

namespace whitelist.Core;

/// <summary>一条白名单项。</summary>
internal sealed class WhitelistEntry
{
    /// <summary>玩家 SteamID64。</summary>
    internal ulong SteamId { get; set; }

    /// <summary>玩家昵称（仅用于面板显示，不参与判定）。</summary>
    internal string Name { get; set; } = string.Empty;
}

/// <summary>
/// whitelist.txt 的读写。判定只看 SteamID，昵称纯粹是给人看的备注，
/// 所以玩家改名不会导致白名单失效，也不会因为有人冒用同名而混进来。
///
/// 文件格式：每行 <c>steamid | 昵称</c>，昵称可省略（只写 steamid 也完全可用）。
/// 以 # 开头的行视为注释。
/// </summary>
internal sealed class WhitelistStore
{
    private static readonly UTF8Encoding FileEncoding = new UTF8Encoding(true);

    private readonly string _path;

    /// <summary>
    /// 最近一次写盘失败的原因，成功后清空。
    /// 以前 Save 失败只往 BepInEx 日志里写一行警告，面板照样提示"已加入白名单"，
    /// 于是磁盘没写成功时表现就是"加了但名单里没有"，现在把这个状态交给 UI 判断。
    /// </summary>
    internal string? LastSaveError { get; private set; }

    /// <summary>
    /// 名单内容版本号，每次内存里的条目真正变了一次就 +1。
    /// 面板用它判断「要不要重算行文案 / 页脚人数」，不然点了加入、移出之后
    /// 缓存还停留在上一版，界面要等重开面板才更新。
    /// </summary>
    internal int Revision { get; private set; }
    private readonly List<WhitelistEntry> _entries = new List<WhitelistEntry>();
    private readonly Dictionary<ulong, WhitelistEntry> _index = new Dictionary<ulong, WhitelistEntry>();

    internal WhitelistStore(string path)
    {
        _path = path;
    }

    /// <summary>文件路径（面板底部展示用）。</summary>
    internal string Path => _path;

    /// <summary>白名单人数。</summary>
    internal int Count => _entries.Count;

    /// <summary>只读视图，供面板绘制使用。</summary>
    internal IReadOnlyList<WhitelistEntry> Entries => _entries;

    /// <summary>是否在白名单内（唯一判定入口）。</summary>
    internal bool Contains(ulong steamId) => steamId != 0UL && _index.ContainsKey(SteamIds.Normalize(steamId));

    /// <summary>从磁盘载入；文件不存在时创建一个带说明的表头，方便房主直接手写。</summary>
    internal void Load()
    {
        _entries.Clear();
        _index.Clear();
        Revision++;

        try
        {
            if (!File.Exists(_path))
            {
                Save();
                return;
            }

            foreach (string rawLine in File.ReadAllLines(_path, Encoding.UTF8))
            {
                string line = rawLine.Trim();
                if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal))
                {
                    continue;
                }

                string[] parts = line.Split('|');
                ulong steamId = SteamIds.Normalize(parts[0].Trim());
                if (steamId == 0UL || _index.ContainsKey(steamId))
                {
                    continue;
                }

                WhitelistEntry entry = new WhitelistEntry
                {
                    SteamId = steamId,
                    Name = parts.Length > 1 ? PlayerListStore.SanitizeName(parts[1]) : string.Empty,
                };

                _entries.Add(entry);
                _index[steamId] = entry;
            }
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"Failed to read {ModInfo.WhitelistFileName}: {ex.Message}");
        }
    }

    /// <summary>把玩家加入白名单。已存在时只更新昵称，返回 false 表示没有任何变化。</summary>
    internal bool Add(ulong steamId, string? name)
    {
        ulong normalized = SteamIds.Normalize(steamId);
        if (normalized == 0UL)
        {
            return false;
        }

        string cleanName = PlayerListStore.SanitizeName(name);

        if (_index.TryGetValue(normalized, out WhitelistEntry? existing))
        {
            if (existing.Name == cleanName)
            {
                return false;
            }

            existing.Name = cleanName;
            Revision++;
            Save();
            return true;
        }

        WhitelistEntry entry = new WhitelistEntry { SteamId = normalized, Name = cleanName };
        _entries.Add(entry);
        _index[normalized] = entry;
        Revision++;
        Save();
        Plugin.Log?.LogInfo($"Added to whitelist: {cleanName} ({normalized})");
        return true;
    }

    /// <summary>
    /// 批量加入白名单（Steam 好友页多选 + 工具条批量按钮用）：先全部改内存，最后只落盘一次。
    /// 返回真正新增的条目数；已在名单里的只更新昵称，不算新增。
    /// </summary>
    internal int AddMany(IReadOnlyList<(ulong SteamId, string? Name)> items)
    {
        if (items == null || items.Count == 0)
        {
            return 0;
        }

        int added = 0;
        bool changed = false;

        for (int i = 0; i < items.Count; i++)
        {
            ulong normalized = SteamIds.Normalize(items[i].SteamId);
            if (normalized == 0UL)
            {
                continue;
            }

            string cleanName = PlayerListStore.SanitizeName(items[i].Name);

            if (_index.TryGetValue(normalized, out WhitelistEntry? existing))
            {
                if (!string.Equals(existing.Name, cleanName, StringComparison.Ordinal))
                {
                    existing.Name = cleanName;
                    changed = true;
                }

                continue;
            }

            WhitelistEntry entry = new WhitelistEntry { SteamId = normalized, Name = cleanName };
            _entries.Add(entry);
            _index[normalized] = entry;
            added++;
            changed = true;
        }

        if (changed)
        {
            Revision++;
            Save();
            Plugin.Log?.LogInfo($"Whitelist bulk add: +{added}, total {_entries.Count}");
        }

        return added;
    }

    /// <summary>把玩家移出白名单。返回 false 表示本来就不在名单里。</summary>
    internal bool Remove(ulong steamId)
    {
        ulong normalized = SteamIds.Normalize(steamId);
        if (normalized == 0UL || !_index.TryGetValue(normalized, out WhitelistEntry? entry))
        {
            return false;
        }

        _index.Remove(normalized);
        _entries.Remove(entry);
        Revision++;
        Save();
        Plugin.Log?.LogInfo($"Removed from whitelist: {entry.Name} ({normalized})");
        return true;
    }

    /// <summary>
    /// 批量移出白名单（一键拉黑时用）：先全部改内存，最后只落盘一次。
    /// 返回真正被移出的条目数；本来不在名单里的直接跳过。
    /// </summary>
    internal int RemoveMany(IReadOnlyList<ulong> steamIds)
    {
        if (steamIds == null || steamIds.Count == 0)
        {
            return 0;
        }

        int removed = 0;

        for (int i = 0; i < steamIds.Count; i++)
        {
            ulong normalized = SteamIds.Normalize(steamIds[i]);
            if (normalized == 0UL || !_index.TryGetValue(normalized, out WhitelistEntry? entry))
            {
                continue;
            }

            _index.Remove(normalized);
            _entries.Remove(entry);
            removed++;
        }

        if (removed > 0)
        {
            Revision++;
            Save();
            Plugin.Log?.LogInfo($"Whitelist bulk remove: -{removed}, total {_entries.Count}");
        }

        return removed;
    }

    /// <summary>
    /// 清空白名单（面板 / LethalConfig 的「一键清空」用）：
    /// 先清内存，再整体重写一次文件，返回真正清掉的条目数。
    /// 备份由 <see cref="ListMaintenance"/> 在调用本方法之前完成。
    /// </summary>
    internal int Clear()
    {
        int removed = _entries.Count;
        if (removed == 0)
        {
            return 0;
        }

        _entries.Clear();
        _index.Clear();
        Revision++;
        Save();
        Plugin.Log?.LogInfo($"Whitelist cleared: -{removed}, total 0");
        return removed;
    }

    /// <summary>新增成员时顺手把昵称补全（玩家改名后打开面板点一下即可刷新备注）。</summary>
    internal void Touch(ulong steamId, string? name)
    {
        ulong normalized = SteamIds.Normalize(steamId);
        if (normalized == 0UL || !_index.TryGetValue(normalized, out WhitelistEntry? entry))
        {
            return;
        }

        string cleanName = PlayerListStore.SanitizeName(name);
        if (cleanName.Length == 0 || entry.Name == cleanName)
        {
            return;
        }

        entry.Name = cleanName;
        Revision++;
        Save();
    }

    /// <summary>整体重写文件；返回 false 表示没写进去（原因见 <see cref="LastSaveError"/>）。</summary>
    internal bool Save()
    {
        try
        {
            StringBuilder builder = new StringBuilder(96 + (_entries.Count * 40));
            builder.Append(ListFileHeaders.Whitelist);

            for (int i = 0; i < _entries.Count; i++)
            {
                WhitelistEntry entry = _entries[i];
                builder.Append(entry.SteamId);
                if (entry.Name.Length > 0)
                {
                    builder.Append(" | ").Append(entry.Name);
                }

                builder.Append('\n');
            }

            File.WriteAllText(_path, builder.ToString(), FileEncoding);
            LastSaveError = null;
            return true;
        }
        catch (Exception ex)
        {
            LastSaveError = ex.Message;
            Plugin.Log?.LogWarning($"Failed to write {ModInfo.WhitelistFileName}: {ex.Message}");
            return false;
        }
    }
}
