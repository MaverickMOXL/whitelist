// whitelist 1.0.0 · 作者：BiliBiliMOXL
using System;
using System.Globalization;
using System.IO;

namespace whitelist.Core;

/// <summary>
/// 一键清空名单的公共入口。
///
/// 面板和 LethalConfig 两边都会调到这里，保证「先备份、再清空」这一套顺序只写一份：
///  1. 名单本来就是空的 → 什么都不做，返回 WasEmpty；
///  2. 名单文件还在 → 复制一份带时间戳的 <c>名单文件.20261225-153000.bak</c>，复制成功才继续；
///  3. 备份失败 → 直接放弃清空，名单保持原样（宁可清不掉，也不能把玩家名单烧掉）。
///
/// 真正的清空动作落在 WhitelistStore.Clear() / BlacklistStore.Clear() 里，
/// 它们各自只整体重写一次文件，所以一次点击只落盘一次。
/// </summary>
internal static class ListMaintenance
{
    /// <summary>备份文件的后缀。</summary>
    internal const string BackupSuffix = ".bak";

    /// <summary>清空结果，供面板与 LethalConfig 拼提示文案。</summary>
    internal readonly struct ClearResult
    {
        internal ClearResult(bool success, bool wasEmpty, int removed, string backupPath)
        {
            Success = success;
            WasEmpty = wasEmpty;
            Removed = removed;
            BackupPath = backupPath;
        }

        /// <summary>备份与清空是否都成功（名单本来就是空的也算成功）。</summary>
        internal bool Success { get; }

        /// <summary>清空前名单本来就是空的（没有备份、也没写盘）。</summary>
        internal bool WasEmpty { get; }

        /// <summary>实际清掉的条目数。</summary>
        internal int Removed { get; }

        /// <summary>备份文件的完整路径；没有备份（空名单或文件还没生成）时为空串。</summary>
        internal string BackupPath { get; }

        internal static ClearResult Failure => new ClearResult(false, false, 0, string.Empty);
    }

    /// <summary>清空白名单：先备份 whitelist.txt，再一次性清空。</summary>
    internal static ClearResult ClearWhitelist()
    {
        WhitelistStore? store = Plugin.Whitelist;
        if (store == null)
        {
            return ClearResult.Failure;
        }

        return Clear(store.Path, store.Count, store.Clear, ModInfo.WhitelistFileName);
    }

    /// <summary>清空黑名单：先备份 blacklist.txt，再一次性清空。</summary>
    internal static ClearResult ClearBlacklist()
    {
        BlacklistStore? store = Plugin.Blacklist;
        if (store == null)
        {
            return ClearResult.Failure;
        }

        return Clear(store.Path, store.Count, store.Clear, ModInfo.BlacklistFileName);
    }

    private static ClearResult Clear(string path, int count, Func<int> clear, string fileName)
    {
        if (count <= 0)
        {
            Plugin.Log?.LogInfo($"One-click clear skipped: {fileName} is already empty.");
            return new ClearResult(true, true, 0, string.Empty);
        }

        if (!TryBackup(path, out string backupPath))
        {
            Plugin.Log?.LogWarning($"One-click clear aborted: failed to back up {fileName}; the list was left untouched.");
            return ClearResult.Failure;
        }

        int removed = clear();
        Plugin.Log?.LogInfo(
            $"One-click clear: {fileName} cleared, -{removed} (was {count}); backup: {(backupPath.Length == 0 ? "none" : Path.GetFileName(backupPath))}");

        return new ClearResult(true, false, removed, backupPath);
    }

    /// <summary>
    /// 复制一份带时间戳的备份。文件不存在时按「没什么可备份」处理（返回 true、路径为空）。
    /// 名字撞车时在后面补 -1、-2，绝不覆盖旧备份。
    /// </summary>
    private static bool TryBackup(string path, out string backupPath)
    {
        backupPath = string.Empty;

        try
        {
            if (!File.Exists(path))
            {
                return true;
            }

            string stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
            string candidate = path + "." + stamp + BackupSuffix;

            int serial = 1;
            while (File.Exists(candidate))
            {
                candidate = path + "." + stamp + "-" + serial.ToString(CultureInfo.InvariantCulture) + BackupSuffix;
                serial++;
            }

            File.Copy(path, candidate, false);
            backupPath = candidate;
            return true;
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"Backup failed for {Path.GetFileName(path)}: {ex.Message}");
            return false;
        }
    }
}
