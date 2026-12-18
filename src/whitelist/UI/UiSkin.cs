// whitelist v1.1.6 · 作者：BiliBiliMOXL
using System;
using UnityEngine;

namespace whitelist.UI;

/// <summary>
/// 面板视觉层：一次性生成字体与样式，之后所有绘制复用，不在 OnGUI 里做任何 new。
///
/// 风格取向：深色半透明底 + 琥珀色强调色，圆角矩形 9 宫格贴图，信息按"主标题—次要信息—操作"三层排布，
/// 目标是"安静但清楚"，不喧宾夺主地糊在游戏画面上。
///
/// 中文字形处理：Unity 内置 Arial 不含汉字，直接画会全是方块。这里用系统字体动态创建
/// （优先微软雅黑），找不到就遍历系统已装字体找一个带 CJK 的，全部失败时退回内置字体（此时英文仍可读）。
/// </summary>
internal static class UiSkin
{
    // ── 配色 ─────────────────────────────────────────────────────────────

    /// <summary>面板主背景。</summary>
    internal static readonly Color Background = new Color32(0x10, 0x17, 0x21, 0xF4);

    /// <summary>强调色（标题短线、选中标签、主按钮）。</summary>
    internal static readonly Color Accent = new Color32(0xF2, 0xB3, 0x3D, 0xFF);

    /// <summary>主文字色。</summary>
    internal static readonly Color TextMain = new Color32(0xE9, 0xEF, 0xF7, 0xFF);

    /// <summary>次要文字色（SteamID、时间、说明）。</summary>
    internal static readonly Color TextMuted = new Color32(0x93, 0xA2, 0xB6, 0xFF);

    /// <summary>正常/已授权状态色。</summary>
    internal static readonly Color Good = new Color32(0x5F, 0xD1, 0x8A, 0xFF);

    /// <summary>警告/未授权状态色。</summary>
    internal static readonly Color Warn = new Color32(0xF2, 0x6D, 0x4B, 0xFF);

    /// <summary>本机玩家的标记色。</summary>
    internal static readonly Color Info = new Color32(0x6F, 0xB7, 0xFF, 0xFF);

    // ── 样式 ─────────────────────────────────────────────────────────────

    internal static GUIStyle Panel { get; private set; } = null!;

    internal static GUIStyle Title { get; private set; } = null!;

    internal static GUIStyle Subtitle { get; private set; } = null!;

    internal static GUIStyle TabOff { get; private set; } = null!;

    internal static GUIStyle TabOn { get; private set; } = null!;

    internal static GUIStyle Name { get; private set; } = null!;

    internal static GUIStyle Meta { get; private set; } = null!;

    internal static GUIStyle Hint { get; private set; } = null!;

    internal static GUIStyle Row { get; private set; } = null!;

    internal static GUIStyle RowAlt { get; private set; } = null!;

    internal static GUIStyle Button { get; private set; } = null!;

    internal static GUIStyle ButtonPrimary { get; private set; } = null!;

    internal static GUIStyle ButtonDanger { get; private set; } = null!;

    internal static GUIStyle Field { get; private set; } = null!;

    internal static GUIStyle Footer { get; private set; } = null!;

    /// <summary>底部「提示状态」行的文字样式（允许换行，长提示不至于被裁掉）。</summary>
    internal static GUIStyle TipText { get; private set; } = null!;

    internal static GUIStyle Divider { get; private set; } = null!;

    /// <summary>行内右侧的状态文字（右对齐，如"白名单 / 名单外"）。</summary>
    internal static GUIStyle Status { get; private set; } = null!;

    private static Font? _font;
    private static bool _ready;

    /// <summary>懒惰初始化（第一次 OnGUI 时执行一次）。</summary>
    internal static void Ensure()
    {
        if (_ready)
        {
            return;
        }

        _ready = true;
        _font = ResolveFont();

        Panel = Box(Color(0x10, 0x17, 0x21, 0xF4), 10);
        Row = Box(Color(0x1B, 0x25, 0x33, 0xF0), 6);
        RowAlt = Box(Color(0x21, 0x2D, 0x3D, 0xF0), 6);
        Divider = Box(Color(0x2A, 0x37, 0x49, 0xFF), 1);

        Title = Text(20, TextMain, FontStyle.Bold, TextAnchor.MiddleLeft);
        Subtitle = Text(12, TextMuted, FontStyle.Normal, TextAnchor.MiddleLeft);
        Name = Text(15, TextMain, FontStyle.Bold, TextAnchor.MiddleLeft);
        Meta = Text(11, TextMuted, FontStyle.Normal, TextAnchor.MiddleLeft);
        Hint = Text(13, TextMuted, FontStyle.Normal, TextAnchor.MiddleCenter);
        Footer = Text(12, TextMuted, FontStyle.Normal, TextAnchor.MiddleLeft);

        TipText = Text(12, TextMain, FontStyle.Normal, TextAnchor.UpperLeft);
        TipText.wordWrap = true;
        TipText.clipping = TextClipping.Clip;
        TipText.padding = new RectOffset(0, 0, 2, 0);
        Status = Text(12, TextMuted, FontStyle.Bold, TextAnchor.MiddleRight);

        TabOff = ButtonBase(14, TextMuted, Color(0x17, 0x1F, 0x2B, 0x00), Color(0x24, 0x30, 0x42, 0xFF), 6);
        TabOn = ButtonBase(14, Color(0x10, 0x17, 0x21, 0xFF), Color(0x2C, 0x3A, 0x4E, 0xFF), Color(0x2C, 0x3A, 0x4E, 0xFF), 6);
        Button = ButtonBase(13, TextMain, Color(0x28, 0x33, 0x45, 0xFF), Color(0x35, 0x43, 0x59, 0xFF), 6);
        ButtonPrimary = ButtonBase(13, Color(0x14, 0x1B, 0x24, 0xFF), Accent, Color(0xC9, 0x8F, 0x26, 0xFF), 6);
        ButtonDanger = ButtonBase(13, Color(0x2A, 0x14, 0x11, 0xFF), Color(0x6B, 0x2E, 0x24, 0xFF), Color(0x8A, 0x39, 0x2B, 0xFF), 6);

        Field = Text(13, TextMain, FontStyle.Normal, TextAnchor.MiddleLeft);
        Field.padding = new RectOffset(10, 10, 0, 0);
        Field.normal.background = Rounded(6, Color(0x17, 0x20, 0x2C, 0xFF));
        Field.focused.background = Rounded(6, Color(0x1D, 0x28, 0x36, 0xFF));
        Field.border = new RectOffset(6, 6, 6, 6);
        Field.clipping = TextClipping.Clip;
    }

    // ── 构造工具 ─────────────────────────────────────────────────────────

    private static Color Color(int r, int g, int b, int a) => new Color32((byte)r, (byte)g, (byte)b, (byte)a);

    private static GUIStyle Text(int size, Color color, FontStyle fontStyle, TextAnchor anchor)
    {
        GUIStyle style = new GUIStyle(GUI.skin.label)
        {
            fontSize = size,
            fontStyle = fontStyle,
            alignment = anchor,
            richText = true,
            wordWrap = false,
            clipping = TextClipping.Clip,
            padding = new RectOffset(0, 0, 0, 0),
            margin = new RectOffset(0, 0, 0, 0),
        };

        if (_font != null)
        {
            style.font = _font;
        }

        style.normal.textColor = color;
        style.hover.textColor = color;
        style.active.textColor = color;
        style.focused.textColor = color;
        return style;
    }

    private static GUIStyle Box(Color fill, int radius)
    {
        GUIStyle style = new GUIStyle(GUI.skin.box)
        {
            border = new RectOffset(radius, radius, radius, radius),
            padding = new RectOffset(0, 0, 0, 0),
            margin = new RectOffset(0, 0, 0, 0),
            overflow = new RectOffset(0, 0, 0, 0),
        };

        style.normal.background = Rounded(radius, fill);
        return style;
    }

    private static GUIStyle ButtonBase(int size, Color textColor, Color normal, Color hover, int radius)
    {
        GUIStyle style = new GUIStyle(GUI.skin.button)
        {
            fontSize = size,
            alignment = TextAnchor.MiddleCenter,
            richText = false,
            wordWrap = false,
            border = new RectOffset(radius, radius, radius, radius),
            padding = new RectOffset(10, 10, 4, 4),
            margin = new RectOffset(0, 0, 0, 0),
        };

        if (_font != null)
        {
            style.font = _font;
        }

        style.normal.background = Rounded(radius, normal);
        style.hover.background = Rounded(radius, hover);
        style.active.background = Rounded(radius, hover);
        style.focused.background = Rounded(radius, normal);

        style.normal.textColor = textColor;
        style.hover.textColor = textColor;
        style.active.textColor = textColor;
        style.focused.textColor = textColor;
        style.onNormal.textColor = textColor;
        return style;
    }

    /// <summary>生成一张圆角矩形贴图（配合 border 做九宫格拉伸，缩放时不糊角）。</summary>
    private static Texture2D Rounded(int radius, Color color)
    {
        int size = (radius * 2) + 4;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear,
            hideFlags = HideFlags.HideAndDontSave,
        };

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = 0f;
                float dy = 0f;

                if (x < radius)
                {
                    dx = radius - x - 0.5f;
                }
                else if (x >= size - radius)
                {
                    dx = x - (size - radius) + 0.5f;
                }

                if (y < radius)
                {
                    dy = radius - y - 0.5f;
                }
                else if (y >= size - radius)
                {
                    dy = y - (size - radius) + 0.5f;
                }

                float distance = Mathf.Sqrt((dx * dx) + (dy * dy));
                float alpha = (dx == 0f && dy == 0f) ? 1f : Mathf.Clamp01((radius - distance) + 0.5f);

                Color pixel = color;
                pixel.a *= alpha;
                texture.SetPixel(x, y, color.a == 0f ? new Color(color.r, color.g, color.b, 0f) : pixel);
            }
        }

        texture.Apply();
        return texture;
    }

    /// <summary>
    /// 找一个能同时显示中文、日文、韩文、俄文的字体。
    ///
    /// 做法：先按"字体链"申请一次（Unity 的动态字体在某个字体缺字形时，会按数组顺序往后面的字体找），
    /// 这样中日韩俄混排也不会出现方块；字体链建不出来再逐个名字试，
    /// 最后遍历系统字体名用关键字兜底。全部失败返回 null（此时用内置字体，至少英文可读）。
    /// </summary>
    private static Font? ResolveFont()
    {
        // 顺序有讲究：先中文（最常用），再韩文（Malgun Gothic）、日文（Yu Gothic / Meiryo），最后西里尔
        string[] preferred =
        {
            "Microsoft YaHei UI",
            "Microsoft YaHei",
            "微软雅黑",
            "Malgun Gothic",
            "Yu Gothic UI",
            "Meiryo",
            "メイリオ",
            "MS Gothic",
            "Noto Sans CJK SC",
            "Noto Sans CJK JP",
            "Noto Sans CJK KR",
            "Noto Sans SC",
            "Source Han Sans CN",
            "PingFang SC",
            "Hiragino Sans GB",
            "Segoe UI",
            "Tahoma",
            "SimHei",
            "黑体",
            "SimSun",
            "WenQuanYi Micro Hei",
            "Arial Unicode MS",
        };

        Font? chain = TryCreateChain(preferred);
        if (chain != null)
        {
            return chain;
        }

        for (int i = 0; i < preferred.Length; i++)
        {
            Font? font = TryCreate(preferred[i]);
            if (font != null)
            {
                return font;
            }
        }

        try
        {
            string[] installed = Font.GetOSInstalledFontNames();
            for (int i = 0; i < installed.Length; i++)
            {
                string candidate = installed[i];
                if (candidate.IndexOf("YaHei", StringComparison.OrdinalIgnoreCase) >= 0
                    || candidate.IndexOf("雅黑", StringComparison.Ordinal) >= 0
                    || candidate.IndexOf("Hei", StringComparison.OrdinalIgnoreCase) >= 0
                    || candidate.IndexOf("CJK", StringComparison.OrdinalIgnoreCase) >= 0
                    || candidate.IndexOf("Song", StringComparison.OrdinalIgnoreCase) >= 0
                    || candidate.IndexOf("Gothic", StringComparison.OrdinalIgnoreCase) >= 0
                    || candidate.IndexOf("Mincho", StringComparison.OrdinalIgnoreCase) >= 0
                    || candidate.IndexOf("Meiryo", StringComparison.OrdinalIgnoreCase) >= 0
                    || candidate.IndexOf("Malgun", StringComparison.OrdinalIgnoreCase) >= 0
                    || candidate.IndexOf("Gulim", StringComparison.OrdinalIgnoreCase) >= 0
                    || candidate.IndexOf("Batang", StringComparison.OrdinalIgnoreCase) >= 0
                    || candidate.IndexOf("Nanum", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    Font? font = TryCreate(candidate);
                    if (font != null)
                    {
                        return font;
                    }
                }
            }
        }
        catch (Exception)
        {
            // 忽略：取系统字体列表失败时退回内置字体
        }

        return null;
    }

    /// <summary>申请一条字体链：某个字体缺字形时，Unity 会按数组顺序往后面的字体找。</summary>
    private static Font? TryCreateChain(string[] names)
    {
        try
        {
            Font font = Font.CreateDynamicFontFromOSFont(names, 16);
            // 名称能取到才认为真的建成了，避免拿到一个空字体让面板整体变成空白
            return string.IsNullOrEmpty(font.name) ? null : font;
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static Font? TryCreate(string name)
    {
        try
        {
            Font font = Font.CreateDynamicFontFromOSFont(name, 16);
            return font;
        }
        catch (Exception)
        {
            return null;
        }
    }
}
