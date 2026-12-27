// whitelist 1.0.0 · 作者：BiliBiliMOXL
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

using whitelist.Localization;

namespace whitelist.Core;

/// <summary>
/// 一条玩家记录（对应 playerlist.txt 里的一行）。
///
/// 设计取舍：记录时间只在"第一次见到这个 SteamID"时写入，之后即使玩家改名也不刷新时间，
/// 这样文件里那一列始终是"首次记录时间"，便于房主追溯"这人是哪天来的"。
/// </summary>
internal sealed class PlayerRecord
{
    /// <summary>玩家 SteamID64（唯一键）。</summary>
    internal ulong SteamId { get; set; }

    /// <summary>玩家当前昵称（会随改名刷新）。</summary>
    internal string Name { get; set; } = string.Empty;

    /// <summary>首次记录时间，本机当地时间文本形式（如 2026.12.16.23.10.00）。</summary>
    internal string TimeText { get; set; } = string.Empty;

    /// <summary>曾用名列表（按出现顺序，去重）。</summary>
    internal List<string> Aliases { get; } = new List<string>();

    /// <summary>来源标记：从 Steam 好友页加入名单。</summary>
    internal const string SourceSteamFriend = "steam_friend";

    /// <summary>来源标记：在面板里手动加入名单（房间内玩家页 / 已记录玩家页）。</summary>
    internal const string SourceManual = "manual";

    /// <summary>
    /// 这条记录是怎么进名单的（Steam好友 / 手动添加）。
    /// 空串表示进房自动记录：这类记录不是从名单入口写进来的，备注里自然没有 source 标记。
    /// </summary>
    internal string SourceKey { get; set; } = string.Empty;

    /// <summary>生成文件行尾的备注字段；既没有来源也没有曾用名时返回 null（此时行里不写备注列）。</summary>
    internal string? BuildNote()
    {
        bool hasSource = SourceKey.Length > 0;
        if (!hasSource && Aliases.Count == 0)
        {
            return null;
        }

        // 备注标记固定用英文写进文件：换界面语言后已有文件仍能解析，读取端也兼容中文标记。
        // 来源写在曾用名前面，"formerly known as" 之后的部分才全是别名，旧的解析行为不受影响。
        StringBuilder note = new StringBuilder(64);
        note.Append("note, ");
        if (hasSource)
        {
            note.Append("source: ").Append(SourceKey);
            if (Aliases.Count > 0)
            {
                note.Append("; ");
            }
        }

        if (Aliases.Count > 0)
        {
            note.Append("formerly known as: ").Append(string.Join(", ", Aliases));
        }

        return note.ToString();
    }
}

/// <summary>
/// playerlist.txt 的读写与"增量记录"逻辑。
///
/// 文件格式（纯文本，UTF-8）：
/// <code>
/// 玩家名 | steamid | 记录时间 | 备注（可选）
/// </code>
/// 说明：
///  - 少见的非法行不会被丢弃，会在重写文件时原样保留（房主手写的注释、备注都安全）；
///  - 只有内容真的发生变化时才落盘，避免每帧/每秒写文件；
///  - 昵称里的 <c>|</c> 会被替换成全角分隔符，保证列结构不被破坏。
/// </summary>
internal sealed class PlayerListStore
{
    private static readonly UTF8Encoding FileEncoding = new UTF8Encoding(true);

    /// <summary>备注列里来源标记的结束符（来源写在最前面，碰到这些符号就结束）。</summary>
    private static readonly char[] NoteSeparators = { ';', '；', ',' };

    private readonly string _path;
    private readonly List<PlayerRecord> _records = new List<PlayerRecord>();
    private readonly Dictionary<ulong, PlayerRecord> _index = new Dictionary<ulong, PlayerRecord>();
    private readonly List<string> _preservedLines = new List<string>();
    private bool _dirty;
    private bool _writeWarned;

    internal PlayerListStore(string path)
    {
        _path = path;
    }

    /// <summary>文件路径（面板底部展示用）。</summary>
    internal string Path => _path;

    /// <summary>已记录的玩家数。</summary>
    internal int Count => _records.Count;

    /// <summary>只读视图，供面板绘制使用。</summary>
    internal IReadOnlyList<PlayerRecord> Records => _records;

    /// <summary>
    /// 数据版本号：载入、新增玩家、改名时 +1。
    /// 面板据此判断"过滤结果、勾选裁剪、计数文案"是否还需要重算，没变就整段跳过。
    /// </summary>
    internal int Revision { get; private set; }

    /// <summary>按 SteamID 查记录，用于显示"是否已记录"。</summary>
    internal bool TryGet(ulong steamId, out PlayerRecord record) => _index.TryGetValue(steamId, out record!);

    /// <summary>从磁盘载入。文件不存在时静默返回（首次启动的正常状态）。</summary>
    internal void Load()
    {
        _records.Clear();
        _index.Clear();
        _preservedLines.Clear();
        Revision++;

        try
        {
            if (!File.Exists(_path))
            {
                return;
            }

            foreach (string rawLine in File.ReadAllLines(_path, Encoding.UTF8))
            {
                string line = rawLine.Trim();
                if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal))
                {
                    continue;
                }

                if (!TryParseLine(line, out PlayerRecord? record))
                {
                    _preservedLines.Add(rawLine);
                    continue;
                }

                if (_index.ContainsKey(record!.SteamId))
                {
                    continue; // 重复行：以第一条为准
                }

                _records.Add(record);
                _index[record.SteamId] = record;
            }
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"Failed to read {ModInfo.PlayerListFileName}: {ex.Message}");
        }
    }

    /// <summary>
    /// 记录一名玩家。返回 true 表示文件内容发生了变化（新增玩家或昵称更新），调用方据此决定是否落盘。
    /// 同一 SteamID 重复出现不会重复写入；昵称变化会刷新昵称并把旧名追加进备注。
    /// <paramref name="sourceKey"/> 只在新建记录时写入（Steam好友 / 手动添加），
    /// 已存在的记录不覆盖首次记录时间和原有备注。
    /// </summary>
    internal bool Record(ulong rawSteamId, string? name, string? sourceKey = null)
    {
        ulong steamId = SteamIds.Normalize(rawSteamId);
        if (steamId == 0UL)
        {
            return false;
        }

        string cleanName = SanitizeName(name);
        if (cleanName.Length == 0)
        {
            // 进房自动记录那条老路径保持原样：拿不到昵称就不记，避免出现一堆纯数字名字。
            if (string.IsNullOrEmpty(sourceKey))
            {
                return false;
            }

            // 名单入口拿不到昵称时（好友名为空 / 名字只有分隔符）用 SteamID 兜底，
            // 不能丢，丢了就是"名单加了、已记录玩家页查无此人"。
            cleanName = steamId.ToString();
        }

        if (!_index.TryGetValue(steamId, out PlayerRecord? record))
        {
            record = new PlayerRecord
            {
                SteamId = steamId,
                Name = cleanName,
                TimeText = ModInfo.Now(),
                SourceKey = sourceKey?.Trim() ?? string.Empty,
            };

            _records.Add(record);
            _index[steamId] = record;
            _dirty = true;
            Revision++;
            Plugin.Log?.LogInfo($"Recorded new player: {cleanName} ({steamId})");
            return true;
        }

        if (string.Equals(record.Name, cleanName, StringComparison.Ordinal))
        {
            return false; // 见过且没改名：什么都不做
        }

        string oldName = record.Name;
        if (oldName.Length > 0 && !record.Aliases.Contains(oldName))
        {
            record.Aliases.Add(oldName);
        }

        record.Name = cleanName;
        _dirty = true;
        Revision++;
        Plugin.Log?.LogInfo($"Player renamed: {oldName} -> {cleanName} ({steamId})");
        return true;
    }

    /// <summary>
    /// 删除一名玩家的记录。用户主动把人移出白名单时同步调用，
    /// 让「已记录玩家」页不再留下这个人（含 playerlist.txt 落盘）。
    /// 返回 true 表示原来有记录并已删除；false 表示本来就没有这条记录。
    /// </summary>
    internal bool Forget(ulong rawSteamId)
    {
        ulong steamId = SteamIds.Normalize(rawSteamId);
        if (steamId == 0UL || !_index.TryGetValue(steamId, out PlayerRecord? record))
        {
            return false;
        }

        _index.Remove(steamId);
        _records.Remove(record);
        _dirty = true;
        Revision++;
        Plugin.Log?.LogInfo($"Forgot player record: {record.Name} ({steamId})");
        return true;
    }

    /// <summary>如果存在未落盘的改动，则写入磁盘。写入失败只告警一次，不影响游戏。</summary>
    internal void FlushIfDirty()
    {
        if (!_dirty)
        {
            return;
        }

        try
        {
            StringBuilder builder = new StringBuilder(64 + (_records.Count * 96));
            builder.Append(ListFileHeaders.PlayerList);

            for (int i = 0; i < _records.Count; i++)
            {
                PlayerRecord record = _records[i];
                builder.Append(record.Name).Append(" | ")
                       .Append(record.SteamId).Append(" | ")
                       .Append(record.TimeText.Length == 0 ? ModInfo.Now() : record.TimeText);

                string? note = record.BuildNote();
                if (note != null)
                {
                    builder.Append(" | ").Append(note);
                }

                builder.Append('\n');
            }

            for (int i = 0; i < _preservedLines.Count; i++)
            {
                builder.Append(_preservedLines[i]).Append('\n');
            }

            File.WriteAllText(_path, builder.ToString(), FileEncoding);
            _dirty = false;
            _writeWarned = false;
        }
        catch (Exception ex)
        {
            if (!_writeWarned)
            {
                _writeWarned = true;
                Plugin.Log?.LogWarning($"Failed to write {ModInfo.PlayerListFileName}: {ex.Message}");
            }
        }
    }

    /// <summary>解析一行记录；格式不认识时返回 false（该行会被原样保留）。</summary>
    private static bool TryParseLine(string line, out PlayerRecord? record)
    {
        record = null;

        string[] parts = line.Split('|');
        if (parts.Length < 2)
        {
            return false;
        }

        string name = parts[0].Trim();
        ulong steamId = SteamIds.Normalize(parts[1].Trim());
        if (steamId == 0UL)
        {
            return false;
        }

        PlayerRecord parsed = new PlayerRecord
        {
            SteamId = steamId,
            Name = name.Length == 0 ? steamId.ToString() : name,
            TimeText = parts.Length > 2 ? parts[2].Trim() : ModInfo.Now(),
        };

        if (parts.Length > 3)
        {
            foreach (string note in parts[3].Split('|'))
            {
                string text = note.Trim();

                // 来源标记：source: steam_friend / source: manual。
                // 没有这一段的记录解析出来是空串，按进房自动记录处理。
                int sourceMarker = text.IndexOf("source:", StringComparison.OrdinalIgnoreCase);
                if (sourceMarker >= 0)
                {
                    string tail = text.Substring(sourceMarker + 7).Trim();
                    int cut = tail.IndexOfAny(NoteSeparators);
                    if (cut >= 0)
                    {
                        tail = tail.Substring(0, cut).Trim();
                    }

                    if (tail.Length > 0)
                    {
                        parsed.SourceKey = tail;
                    }
                }

                // 写文件用英文标记，读的时候中英两种都认
                int markerLength = 17;
                int marker = text.IndexOf("formerly known as", StringComparison.OrdinalIgnoreCase);
                if (marker < 0)
                {
                    marker = text.IndexOf("曾名为", StringComparison.Ordinal);
                    markerLength = 3;
                }

                if (marker < 0)
                {
                    continue;
                }

                // 标记后面跟的是 ": 名字" / "：名字"，冒号必须剥掉：
                // 否则别名从文件读回来会带着冒号，再次落盘就变成 "formerly known as: : 名字"，越攒越多。
                string chunk = text.Substring(marker + markerLength).TrimStart(' ', '\t', ':', '：');
                foreach (string piece in chunk.Split('、', ','))
                {
                    string alias = piece.Trim().TrimEnd(';', '；');
                    if (alias.Length > 0 && !string.Equals(alias, parsed.Name, StringComparison.Ordinal) && !parsed.Aliases.Contains(alias))
                    {
                        parsed.Aliases.Add(alias);
                    }
                }
            }
        }

        record = parsed;
        return true;
    }

    /// <summary>清洗昵称：抹掉换行与列分隔符，避免写坏文件结构。</summary>
    internal static string SanitizeName(string? name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return string.Empty;
        }

        StringBuilder builder = new StringBuilder(name.Length);
        foreach (char c in name)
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
