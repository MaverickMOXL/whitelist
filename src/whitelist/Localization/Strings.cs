// whitelist v1.1.6 · 作者：BiliBiliMOXL
using System;
using System.Collections.Generic;

namespace whitelist.Localization;

/// <summary>
/// 多语言文本表。每行 5 条文本，顺序固定：
/// [0] 简体中文　[1] English　[2] 日本語　[3] 한국어　[4] Русский
///
/// 内容分两个文件放（Strings.Ui.cs 面板与提示、Strings.Config.cs 配置与拦截语），
/// 这里只负责查表与兜底。
/// </summary>
internal static partial class Strings
{
    private const int LangCount = 5;

    private static readonly Dictionary<string, string[]> Table = Build();

    /// <summary>已经警告过的缺失 key，避免每帧刷日志。</summary>
    private static readonly HashSet<string> Warned = new HashSet<string>(StringComparer.Ordinal);

    private static Dictionary<string, string[]> Build()
    {
        Dictionary<string, string[]> table = new Dictionary<string, string[]>(200, StringComparer.Ordinal);
        AddUi(table);
        AddConfig(table);
        return table;
    }

    /// <summary>取一句文本：缺 key 回落到 key 本身并记一次警告，缺语言回落到中文。</summary>
    internal static string Get(string key, UiLang lang)
    {
        if (!Table.TryGetValue(key, out string[]? row) || row.Length == 0)
        {
            if (Warned.Add(key))
            {
                Plugin.Log?.LogWarning($"缺少本地化文本：{key}");
            }

            return key;
        }

        int index = Index(lang);
        if (index < 0 || index >= row.Length)
        {
            index = 0;
        }

        return row[index];
    }

    private static int Index(UiLang lang) => lang switch
    {
        UiLang.ChineseSimplified => 0,
        UiLang.English => 1,
        UiLang.Japanese => 2,
        UiLang.Korean => 3,
        UiLang.Russian => 4,
        _ => 1, // Auto 在 Loc 里已经解析掉了，走到这里只可能是没初始化，用英语最稳
    };

    /// <summary>登记一条文本；五个值必须给满，少一个就抛出来（编译期查不出来，运行时第一时间炸）。</summary>
    private static void Add(Dictionary<string, string[]> table, string key, string zh, string en, string ja, string ko, string ru)
    {
        table[key] = new[] { zh, en, ja, ko, ru };
        if (table[key].Length != LangCount)
        {
            throw new InvalidOperationException("本地化文本数量不一致：" + key);
        }
    }
}
