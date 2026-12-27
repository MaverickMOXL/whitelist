// whitelist 1.0.0 · 作者：BiliBiliMOXL
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

using whitelist.Localization;

namespace whitelist.Core;

/// <summary>一条黑名单项（对应 blacklist.txt 里的一行）。</summary>
internal sealed class BlacklistEntry
{
    /// <summary>玩家 SteamID64（唯一键）。</summary>
    internal ulong SteamId { get; set; }

    /// <summary>拉黑时的昵称（仅用于面板显示，玩家改名也不影响判定）。</summary>
    internal string Name { get; set; } = string.Empty;

    /// <summary>拉黑时间，文本形式（如 2026年12月17日09时30分00秒）。</summary>
    internal string TimeText { get; set; } = string.Empty;

    /// <summary>拉黑原因（房主自己写的备注，可以留空）。</summary>
    internal string Reason { get; set; } = string.Empty;
}

/// <summary>
/// blacklist.txt 的读写。
///
/// 判定和白名单一致：只看 SteamID，昵称和原因都只是给人看的备注，
/// 所以被拉黑的人改名、换头像、换 Steam 名字都绕不过去。
///
/// 文件格式：每行 <c>steamid | 昵称 | 拉黑时间 | 原因</c>，
/// 后三列都可省略（只写一个 steamid 也生效）；以 # 开头的行视为注释。
/// </summary>
internal sealed class BlacklistStore
{
    private static readonly UTF8Encoding FileEncoding = new UTF8Encoding(true);

    private readonly string _path;
    private readonly List<BlacklistEntry> _entries = new List<BlacklistEntry>();
    private readonly Dictionary<ulong, BlacklistEntry> _index = new Dictionary<ulong, BlacklistEntry>();

    internal BlacklistStore(string path)
    {
        _path = path;
    }

    /// <summary>文件路径（面板底部展示用）。</summary>
    internal string Path => _path;

    /// <summary>黑名单人数。</summary>
    internal int Count => _entries.Count;

    /// <summary>只读视图，供面板绘制使用。</summary>
    internal IReadOnlyList<BlacklistEntry> Entries => _entries;

    /// <summary>
    /// 数据版本号：每次整体落盘 +1（增删改、清空、载入都会经过 Save）。
    /// 面板用它判断"勾选裁剪、摘要文案"是否需要重算。
    /// </summary>
    internal int Revision { get; private set; }

    /// <summary>是否在黑名单内（唯一判定入口）。</summary>
    internal bool Contains(ulong steamId) => steamId != 0UL && _index.ContainsKey(SteamIds.Normalize(steamId));

    /// <summary>按 SteamID 取黑名单条目（用于读取拉黑原因）。</summary>
    internal bool TryGet(ulong steamId, out BlacklistEntry entry)
    {
        ulong normalized = SteamIds.Normalize(steamId);
        if (normalized != 0UL && _index.TryGetValue(normalized, out BlacklistEntry? found))
        {
            entry = found;
            return true;
        }

        entry = null!;
        return false;
    }

    /// <summary>从磁盘载入；文件不存在时先写一份带说明的表头，方便房主直接手写。</summary>
    internal void Load()
    {
        _entries.Clear();
        _index.Clear();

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

                BlacklistEntry entry = new BlacklistEntry
                {
                    SteamId = steamId,
                    Name = parts.Length > 1 ? PlayerListStore.SanitizeName(parts[1]) : string.Empty,
                    TimeText = parts.Length > 2 ? parts[2].Trim() : string.Empty,
                    Reason = parts.Length > 3 ? SanitizeReason(parts[3]) : string.Empty,
                };

                _entries.Add(entry);
                _index[steamId] = entry;
            }
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"Failed to read {ModInfo.BlacklistFileName}: {ex.Message}");
        }

        // 载入也算一次数据变更：文件存在时不会经过 Save，这里补一次版本号，
        // 让面板的黑名单副标题缓存与勾选裁剪能随载入刷新。
        Revision++;
    }

    /// <summary>
    /// 把玩家拉黑。已在名单里时只更新昵称/原因（原因非空才覆盖），返回 false 表示这次没有新增条目。
    /// </summary>
    internal bool Add(ulong steamId, string? name, string? reason)
    {
        ulong normalized = SteamIds.Normalize(steamId);
        if (normalized == 0UL)
        {
            return false;
        }

        string cleanName = PlayerListStore.SanitizeName(name);
        string cleanReason = SanitizeReason(reason);

        if (_index.TryGetValue(normalized, out BlacklistEntry? existing))
        {
            bool changed = UpdateFields(existing, cleanName, cleanReason);
            if (changed)
            {
                Save();
            }

            return false;
        }

        BlacklistEntry entry = new BlacklistEntry
        {
            SteamId = normalized,
            Name = cleanName,
            TimeText = ModInfo.Now(),
            Reason = cleanReason,
        };

        _entries.Add(entry);
        _index[normalized] = entry;
        Save();
        Plugin.Log?.LogInfo($"Blacklisted {cleanName} ({normalized}); reason: {(cleanReason.Length == 0 ? "none" : cleanReason)}");
        return true;
    }

    /// <summary>
    /// 批量拉黑（Steam 好友页多选 + 工具条批量按钮用）：先全部改内存，最后只落盘一次。
    /// 返回真正新增的条目数；已在名单里的只更新昵称/原因，不算新增。
    /// 不负责移出白名单，那一步由调用方一次性处理。
    /// </summary>
    internal int AddMany(IReadOnlyList<(ulong SteamId, string? Name)> items, string? reason)
    {
        if (items == null || items.Count == 0)
        {
            return 0;
        }

        string cleanReason = SanitizeReason(reason);
        string timeText = ModInfo.Now();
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

            if (_index.TryGetValue(normalized, out BlacklistEntry? existing))
            {
                if (UpdateFields(existing, cleanName, cleanReason))
                {
                    changed = true;
                }

                continue;
            }

            BlacklistEntry entry = new BlacklistEntry
            {
                SteamId = normalized,
                Name = cleanName,
                TimeText = timeText,
                Reason = cleanReason,
            };
            _entries.Add(entry);
            _index[normalized] = entry;
            added++;
            changed = true;
        }

        if (changed)
        {
            Save();
            Plugin.Log?.LogInfo($"Blacklist bulk add: +{added}, total {_entries.Count}");
        }

        return added;
    }

    /// <summary>修改拉黑原因。返回 false 表示没有变化或玩家不在名单里。</summary>
    internal bool SetReason(ulong steamId, string? reason)
    {
        ulong normalized = SteamIds.Normalize(steamId);
        if (normalized == 0UL || !_index.TryGetValue(normalized, out BlacklistEntry? entry))
        {
            return false;
        }

        string cleanReason = SanitizeReason(reason);
        if (string.Equals(entry.Reason, cleanReason, StringComparison.Ordinal))
        {
            return false;
        }

        entry.Reason = cleanReason;
        Save();
        return true;
    }

    /// <summary>解除拉黑。返回 false 表示本来就不在黑名单里。</summary>
    internal bool Remove(ulong steamId)
    {
        ulong normalized = SteamIds.Normalize(steamId);
        if (normalized == 0UL || !_index.TryGetValue(normalized, out BlacklistEntry? entry))
        {
            return false;
        }

        _index.Remove(normalized);
        _entries.Remove(entry);
        Save();
        Plugin.Log?.LogInfo($"Removed from blacklist: {entry.Name} ({normalized})");
        return true;
    }

    /// <summary>
    /// 批量解除拉黑（多选「批量移出黑名单」用）：先全部改内存，最后只落盘一次。
    /// 返回真正移除的条目数，本来就不在名单里的直接跳过。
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
            if (normalized == 0UL || !_index.TryGetValue(normalized, out BlacklistEntry? entry))
            {
                continue;
            }

            _index.Remove(normalized);
            _entries.Remove(entry);
            removed++;
        }

        if (removed > 0)
        {
            Save();
            Plugin.Log?.LogInfo($"Blacklist bulk remove: -{removed}, total {_entries.Count}");
        }

        return removed;
    }

    /// <summary>
    /// 清空黑名单（面板 / LethalConfig 的「一键清空」用）：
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
        Save();
        Plugin.Log?.LogInfo($"Blacklist cleared: -{removed}, total 0");
        return removed;
    }

    /// <summary>整体重写文件。</summary>
    internal void Save()
    {
        // 版本号跟内存状态走：即使写盘抛异常，面板也能知道"数据已经变了"，不会复用旧缓存。
        Revision++;

        try
        {
            StringBuilder builder = new StringBuilder(128 + (_entries.Count * 64));
            builder.Append(ListFileHeaders.Blacklist);

            for (int i = 0; i < _entries.Count; i++)
            {
                BlacklistEntry entry = _entries[i];
                builder.Append(entry.SteamId);

                if (entry.Name.Length > 0 || entry.TimeText.Length > 0 || entry.Reason.Length > 0)
                {
                    builder.Append(" | ").Append(entry.Name);
                }

                if (entry.TimeText.Length > 0 || entry.Reason.Length > 0)
                {
                    builder.Append(" | ").Append(entry.TimeText);
                }

                if (entry.Reason.Length > 0)
                {
                    builder.Append(" | ").Append(entry.Reason);
                }

                builder.Append('\n');
            }

            File.WriteAllText(_path, builder.ToString(), FileEncoding);
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"Failed to write {ModInfo.BlacklistFileName}: {ex.Message}");
        }
    }

    /// <summary>昵称/原因有变化时写回对象，返回是否发生变化。</summary>
    private static bool UpdateFields(BlacklistEntry entry, string cleanName, string cleanReason)
    {
        bool changed = false;

        if (cleanName.Length > 0 && !string.Equals(entry.Name, cleanName, StringComparison.Ordinal))
        {
            entry.Name = cleanName;
            changed = true;
        }

        if (cleanReason.Length > 0 && !string.Equals(entry.Reason, cleanReason, StringComparison.Ordinal))
        {
            entry.Reason = cleanReason;
            changed = true;
        }

        if (entry.TimeText.Length == 0)
        {
            entry.TimeText = ModInfo.Now();
            changed = true;
        }

        return changed;
    }

    /// <summary>清洗原因文本：抹掉换行和列分隔符，避免手误写坏文件结构。</summary>
    internal static string SanitizeReason(string? reason)
    {
        if (string.IsNullOrEmpty(reason))
        {
            return string.Empty;
        }

        StringBuilder builder = new StringBuilder(reason.Length);
        foreach (char c in reason)
        {
            if (c == '\r' || c == '\n')
            {
                continue;
            }

            builder.Append(c == '|' ? '｜' : c);
        }

        return builder.ToString().Trim();
    }
}
