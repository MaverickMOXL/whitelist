// whitelist v1.1.0 · 作者：BiliBiliMOXL
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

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
            Plugin.Log?.LogWarning($"读取 {ModInfo.WhitelistFileName} 失败：{ex.Message}");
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
            Save();
            return true;
        }

        WhitelistEntry entry = new WhitelistEntry { SteamId = normalized, Name = cleanName };
        _entries.Add(entry);
        _index[normalized] = entry;
        Save();
        Plugin.Log?.LogInfo($"加入白名单：{cleanName}（{normalized}）");
        return true;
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
        Save();
        Plugin.Log?.LogInfo($"移出白名单：{entry.Name}（{normalized}）");
        return true;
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
        Save();
    }

    /// <summary>整体重写文件。</summary>
    internal void Save()
    {
        try
        {
            StringBuilder builder = new StringBuilder(96 + (_entries.Count * 40));
            builder.Append("# whitelist 模组 · 白名单（与插件 DLL 同目录）\n");
            builder.Append("# 每行一个玩家：steamid | 昵称（昵称可省略，仅用于显示）\n");
            builder.Append("# 也可以直接用面板按键登记，无需手写此文件\n");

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
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"写入 {ModInfo.WhitelistFileName} 失败：{ex.Message}");
        }
    }
}
