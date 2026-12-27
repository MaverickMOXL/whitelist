// whitelist 1.0.0 · 作者：BiliBiliMOXL
using System;
using BepInEx.Configuration;
using UnityEngine;

namespace whitelist.Localization;

/// <summary>
/// 界面语言。配置里默认 Auto：跟随游戏/系统语言，认不出来就用英语。
/// 顺序不能乱改，配置文件里存的是数字（Auto=0、简中=1、英=2、日=3、韩=4、俄=5）。
/// </summary>
internal enum UiLang
{
    Auto = 0,
    ChineseSimplified = 1,
    English = 2,
    Japanese = 3,
    Korean = 4,
    Russian = 5,
}

/// <summary>
/// 本地化入口：面板、配置描述、拦截提示、屏幕提示都从这里取文本。
///
/// 设计上刻意只做"查表 + 格式化"两件事：
///  - 语言在启动时解析一次（Loc.Bind），运行中改配置再调用 Loc.Refresh() 立刻生效；
///  - 表里缺 key 时回落到 key 本身并写一条警告，不会让面板因为漏翻一句就画不出来。
/// </summary>
internal static class Loc
{
    private static ConfigEntry<UiLang>? _setting;
    private static UiLang _current = UiLang.ChineseSimplified;

    /// <summary>当前实际生效的语言（Auto 已经解析成具体的一种）。</summary>
    internal static UiLang Current => _current;

    /// <summary>
    /// 语言版本号：每解析一次语言就 +1。
    /// 面板里那些"文案已经拼好、可以整帧复用"的缓存就是靠它判断要不要重建，避免每帧重新查表/格式化。
    /// </summary>
    internal static int Revision { get; private set; }

    /// <summary>把配置项接进来：之后每次 Refresh 都以它为准。</summary>
    internal static void Bind(ConfigEntry<UiLang> setting)
    {
        _setting = setting;
        Refresh();
    }

    /// <summary>重新解析语言（改配置后调用）。</summary>
    internal static void Refresh()
    {
        UiLang requested = _setting == null ? UiLang.Auto : _setting.Value;
        _current = requested == UiLang.Auto ? Detect() : requested;

        // 语言变了，面板里那些按 Revision 缓存的文案要整批重建。
        Revision++;
    }

    /// <summary>取一句文本。</summary>
    internal static string T(string key) => Strings.Get(key, _current);

    /// <summary>取一句带占位符的文本并格式化；参数数量对不上时原样返回模板，绝不抛异常。</summary>
    internal static string F(string key, params object?[] args)
    {
        string template = T(key);
        try
        {
            return string.Format(template, args);
        }
        catch (FormatException)
        {
            Plugin.Log?.LogWarning($"本地化模板占位符不匹配：{key}");
            return template;
        }
    }

    /// <summary>按游戏语言猜一个：简繁中文都落到简体（暂不区分），其余认不出的用英语。</summary>
    private static UiLang Detect()
    {
        try
        {
            switch (Application.systemLanguage)
            {
                case SystemLanguage.Chinese:
                case SystemLanguage.ChineseSimplified:
                case SystemLanguage.ChineseTraditional:
                    return UiLang.ChineseSimplified;
                case SystemLanguage.Japanese:
                    return UiLang.Japanese;
                case SystemLanguage.Korean:
                    return UiLang.Korean;
                case SystemLanguage.Russian:
                    return UiLang.Russian;
                default:
                    return UiLang.English;
            }
        }
        catch (Exception)
        {
            return UiLang.ChineseSimplified;
        }
    }
}
