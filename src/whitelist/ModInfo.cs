// whitelist 1.0.0 · 作者：BiliBiliMOXL
using System;
using System.Globalization;
using System.IO;

using whitelist.Localization;

namespace whitelist;

/// <summary>
/// 模组级常量与运行时路径。
///
/// 数据文件的位置刻意与插件 DLL 保持同目录（BepInEx/plugins/&lt;作者-模组&gt;/），
/// 这样玩家搬运/备份整个模组文件夹时，名单也会一起被带走，不会散落到 AppData 里。
/// </summary>
internal static class ModInfo
{
    /// <summary>LethalCompany_InputUtils 的真实插件 GUID（软依赖，缺失时退化为 BepInEx 自带快捷键）。</summary>
    internal const string InputUtilsGuid = "com.rune580.LethalCompanyInputUtils";

    /// <summary>LethalConfig 的插件 GUID（软依赖，缺失时只影响图形化配置页，不影响功能）。</summary>
    internal const string LethalConfigGuid = "ainavt.lc.lethalconfig";

    /// <summary>玩家记录文件名（与插件 DLL 同目录）。</summary>
    internal const string PlayerListFileName = "playerlist.txt";

    /// <summary>白名单文件名（与插件 DLL 同目录）。</summary>
    internal const string WhitelistFileName = "whitelist.txt";

    /// <summary>黑名单文件名（与插件 DLL 同目录）。</summary>
    internal const string BlacklistFileName = "blacklist.txt";

    /// <summary>记录时间的显示格式：2026.12.27.20.49.10（年.月.日.时.分.秒，24 小时制）。</summary>
    internal static string TimeFormat => Loc.T("time.format");

    /// <summary>插件 DLL 所在目录；解析失败时退回到当前工作目录，保证不会抛异常。</summary>
    internal static string ModDirectory { get; } = ResolveModDirectory();

    /// <summary>玩家记录文件的绝对路径。</summary>
    internal static string PlayerListPath => Path.Combine(ModDirectory, PlayerListFileName);

    /// <summary>白名单文件的绝对路径。</summary>
    internal static string WhitelistPath => Path.Combine(ModDirectory, WhitelistFileName);

    /// <summary>黑名单文件的绝对路径。</summary>
    internal static string BlacklistPath => Path.Combine(ModDirectory, BlacklistFileName);

    /// <summary>
    /// 按当前本地时间生成一条记录时间文本，形如 2026.12.27.20.49.10。
    /// 用 DateTime.Now 而不是 UtcNow：DateTime.Now 取的就是本机所在时区的时间，
    /// 玩家在上海、东京还是柏林，写进文件的都是他自己墙上的钟点，不会被时区差成八小时前。
    /// </summary>
    internal static string Now() => DateTime.Now.ToString(TimeFormat, CultureInfo.InvariantCulture);

    private static string ResolveModDirectory()
    {
        try
        {
            string? location = typeof(ModInfo).Assembly.Location;
            if (!string.IsNullOrEmpty(location))
            {
                string? dir = Path.GetDirectoryName(location);
                if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                {
                    return dir;
                }
            }
        }
        catch (Exception)
        {
            // 忽略：个别加载方式下 Assembly.Location 为空，下面用工作目录兜底
        }

        try
        {
            return Directory.GetCurrentDirectory();
        }
        catch (Exception)
        {
            return ".";
        }
    }
}
