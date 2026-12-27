// whitelist 1.0.0 · 作者：BiliBiliMOXL
using System;
using System.Collections.Generic;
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

    /// <summary>勾选框未选中的描边色。</summary>
    internal static readonly Color CheckBorder = new Color32(0x6E, 0x80, 0x99, 0xFF);

    /// <summary>勾选框悬停时的描边色（比常态亮，鼠标一过去就知道瞄对了）。</summary>
    internal static readonly Color CheckBorderHot = new Color32(0xF2, 0xB3, 0x3D, 0xFF);

    /// <summary>勾选框已选中的填充色。</summary>
    internal static readonly Color CheckFill = new Color32(0xF2, 0xB3, 0x3D, 0xFF);

    /// <summary>已勾选行的整行底色（普通行底上叠一层暖色，未选/已选一眼分开）。</summary>
    internal static readonly Color RowActive = new Color32(0x3A, 0x31, 0x1C, 0xF2);

    // ── 第二轮美化新增令牌：卡片 / 描边 / 胶囊 / 空态 ──────────────────────
    // 颜色只在贴图生成时用一次，改这里就能整体换色，绘制代码里不再出现字面色值。

    /// <summary>列表行卡片底（奇数行）。</summary>
    internal static readonly Color CardA = new Color32(0x18, 0x21, 0x2D, 0xF6);

    /// <summary>列表行卡片底（偶数行，略亮一档，形成斑马纹层次）。</summary>
    internal static readonly Color CardB = new Color32(0x1C, 0x26, 0x34, 0xF6);

    /// <summary>列表行卡片底（鼠标悬停）。</summary>
    internal static readonly Color CardHot = new Color32(0x24, 0x32, 0x44, 0xFF);

    /// <summary>列表行卡片底（已勾选，暖色系，与勾选框强调色同族）。</summary>
    internal static readonly Color CardActive = new Color32(0x3A, 0x31, 0x1C, 0xFF);

    /// <summary>卡片描边色（常态）。</summary>
    internal static readonly Color CardEdge = new Color32(0x26, 0x33, 0x45, 0xFF);

    /// <summary>卡片描边色（悬停提亮）。</summary>
    internal static readonly Color CardEdgeHot = new Color32(0x44, 0x58, 0x72, 0xFF);

    /// <summary>卡片描边色（已勾选，琥珀）。</summary>
    internal static readonly Color CardEdgeActive = new Color32(0xB8, 0x88, 0x2C, 0xFF);

    /// <summary>分组容器底（比列表卡片更暗，用来把一组内容框在一起）。</summary>
    internal static readonly Color GroupFill = new Color32(0x15, 0x1D, 0x28, 0xB4);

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

    /// <summary>行内方形勾选框（未选：细描边空心）。</summary>
    internal static GUIStyle CheckBox { get; private set; } = null!;

    /// <summary>行内方形勾选框（未选 + 鼠标悬停：描边转强调色）。</summary>
    internal static GUIStyle CheckBoxHot { get; private set; } = null!;

    /// <summary>行内方形勾选框（已选：实心填充，对勾另外叠画）。</summary>
    internal static GUIStyle CheckBoxOn { get; private set; } = null!;

    /// <summary>已勾选行的整行底色。</summary>
    internal static GUIStyle RowSelected { get; private set; } = null!;

    /// <summary>按钮排不下时自动降级用的小字号按钮（保证长文案不被裁掉）。</summary>
    internal static GUIStyle ButtonSmall { get; private set; } = null!;

    internal static GUIStyle ButtonPrimarySmall { get; private set; } = null!;

    internal static GUIStyle ButtonDangerSmall { get; private set; } = null!;

    /// <summary>已选勾选框里叠画的深色对勾。</summary>
    internal static Texture2D CheckMark { get; private set; } = null!;

    // ── 第二轮美化新增样式 ───────────────────────────────────────────────

    /// <summary>面板外阴影（比本体大一圈、更暗，拉开与游戏画面的层次）。</summary>
    internal static GUIStyle PanelShadow { get; private set; } = null!;

    /// <summary>列表行卡片（奇数行 / 偶数行 / 悬停 / 已勾选）。</summary>
    internal static GUIStyle RowCard { get; private set; } = null!;

    internal static GUIStyle RowCardAlt { get; private set; } = null!;

    internal static GUIStyle RowCardHot { get; private set; } = null!;

    internal static GUIStyle RowCardSelected { get; private set; } = null!;

    /// <summary>分组容器：把一组内容（设置分组、空态提示）框成一块。</summary>
    internal static GUIStyle GroupCard { get; private set; } = null!;

    /// <summary>分组标题（比正文更重，左侧配一条强调竖条）。</summary>
    internal static GUIStyle GroupTitle { get; private set; } = null!;

    /// <summary>标题前的琥珀强调竖条。</summary>
    internal static GUIStyle AccentBar { get; private set; } = null!;

    /// <summary>输入框聚焦时压在底部的强调下划线。</summary>
    internal static GUIStyle FocusLine { get; private set; } = null!;

    /// <summary>标签页选中态下方的强调线。</summary>
    internal static GUIStyle TabUnderline { get; private set; } = null!;

    /// <summary>细分隔线（卡片之间、页脚上方）。</summary>
    internal static GUIStyle ThinLine { get; private set; } = null!;

    /// <summary>状态胶囊：白名单（绿）/ 黑名单（红）/ 提示（蓝）/ 名单外（灰）。</summary>
    internal static GUIStyle BadgeGood { get; private set; } = null!;

    internal static GUIStyle BadgeWarn { get; private set; } = null!;

    internal static GUIStyle BadgeInfo { get; private set; } = null!;

    internal static GUIStyle BadgeNeutral { get; private set; } = null!;

    /// <summary>竖向滚动条宽度：列表内容宽度按它预留，避免出现横向溢出。</summary>
    internal const float ScrollWidth = 10f;

    private static Font? _font;
    private static bool _ready;

    /// <summary>细滚动条专用 skin（只在滚动视图里临时换上，不影响其它控件外观）。</summary>
    private static GUISkin? _scrollSkin;

    /// <summary>懒惰初始化（第一次 OnGUI 时执行一次）。</summary>
    internal static void Ensure()
    {
        if (_ready)
        {
            return;
        }

        _ready = true;
        _font = ResolveFont();

        // 皮肤重建时字体实例也换了，旧的测量结果不再作数，整批丢掉重算
        MeasureCache.Clear();
        EllipsisCache.Clear();
        _measuredStyle = null;
        _measuredStyleKey = 0;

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

        RowSelected = Box(RowActive, 6);
        CheckBox = CheckBoxStyle(CheckBorder, null);
        CheckBoxHot = CheckBoxStyle(CheckBorderHot, null);
        CheckBoxOn = CheckBoxStyle(CheckFill, CheckFill);
        CheckMark = CheckMarkTexture(24, Color(0x14, 0x1B, 0x24, 0xFF), 0.17f);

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

        ButtonSmall = ButtonBase(11, TextMain, Color(0x28, 0x33, 0x45, 0xFF), Color(0x35, 0x43, 0x59, 0xFF), 6);
        ButtonSmall.padding = new RectOffset(6, 6, 3, 3);
        ButtonPrimarySmall = ButtonBase(11, Color(0x14, 0x1B, 0x24, 0xFF), Accent, Color(0xC9, 0x8F, 0x26, 0xFF), 6);
        ButtonPrimarySmall.padding = new RectOffset(6, 6, 3, 3);
        ButtonDangerSmall = ButtonBase(11, Color(0x2A, 0x14, 0x11, 0xFF), Color(0x6B, 0x2E, 0x24, 0xFF), Color(0x8A, 0x39, 0x2B, 0xFF), 6);
        ButtonDangerSmall.padding = new RectOffset(6, 6, 3, 3);

        InitExtras();
    }

    /// <summary>
    /// 第二轮视觉令牌初始化：卡片、胶囊、分组容器、聚焦下划线、细滚动条，
    /// 以及标签页选中/未选中的区分。统一在这里建一次，绘制期只取引用。
    /// </summary>
    private static void InitExtras()
    {
        PanelShadow = Box(Color(0x00, 0x00, 0x00, 0x5A), 14);

        RowCard = CardStyle(CardA, CardEdge);
        RowCardAlt = CardStyle(CardB, CardEdge);
        RowCardHot = CardStyle(CardHot, CardEdgeHot);
        RowCardSelected = CardStyle(CardActive, CardEdgeActive);

        GroupCard = CardStyle(GroupFill, Color(0x25, 0x31, 0x42, 0xFF));

        GroupTitle = Text(13, TextMain, FontStyle.Bold, TextAnchor.MiddleLeft);
        AccentBar = Box(Accent, 1);
        ThinLine = Box(Color(0x2A, 0x37, 0x49, 0xC0), 1);
        FocusLine = Box(Accent, 1);
        TabUnderline = Box(Accent, 1);

        BadgeGood = BadgeStyle(Good);
        BadgeWarn = BadgeStyle(Warn);
        BadgeInfo = BadgeStyle(Info);
        BadgeNeutral = BadgeStyle(TextMuted);

        // 标签页：未选中透明底、悬停给一层淡底；选中态深一档底 + 主字色，状态区分交给下方强调线。
        // 原来选中态是深色字压在亮灰底上，五语字号一缩小就发糊，这里改成亮字深底 + 琥珀下划线。
        TabOff = ButtonBase(14, TextMuted, Color(0x17, 0x1F, 0x2B, 0x00), Color(0x1F, 0x29, 0x38, 0xFF), 6);
        TabOn = ButtonBase(14, TextMain, Color(0x28, 0x34, 0x46, 0xFF), Color(0x2C, 0x3A, 0x4E, 0xFF), 6);

        BuildScrollSkin();
    }

    /// <summary>卡片样式：圆角 8 的填充 + 1 像素描边，四态共用同一张贴图。</summary>
    private static GUIStyle CardStyle(Color fill, Color border)
    {
        GUIStyle style = new GUIStyle(GUI.skin.box)
        {
            border = new RectOffset(8, 8, 8, 8),
            padding = new RectOffset(0, 0, 0, 0),
            margin = new RectOffset(0, 0, 0, 0),
            overflow = new RectOffset(0, 0, 0, 0),
        };

        Texture2D texture = CardTex(8, fill, border);
        style.normal.background = texture;
        style.hover.background = texture;
        style.active.background = texture;
        style.focused.background = texture;
        return style;
    }

    /// <summary>状态胶囊：半透明同色底 + 同色描边 + 同色文字，宽度由调用方按文字实测。</summary>
    private static GUIStyle BadgeStyle(Color tint)
    {
        GUIStyle style = new GUIStyle(GUI.skin.box)
        {
            fontSize = 11,
            fontStyle = FontStyle.Normal,
            alignment = TextAnchor.MiddleCenter,
            richText = false,
            wordWrap = false,
            clipping = TextClipping.Clip,
            border = new RectOffset(10, 10, 10, 10),
            padding = new RectOffset(10, 10, 0, 1),
            margin = new RectOffset(0, 0, 0, 0),
            overflow = new RectOffset(0, 0, 0, 0),
        };

        if (_font != null)
        {
            style.font = _font;
        }

        Texture2D texture = CardTex(10, new UnityEngine.Color(tint.r, tint.g, tint.b, 0.16f), new UnityEngine.Color(tint.r, tint.g, tint.b, 0.45f));
        style.normal.background = texture;
        style.hover.background = texture;
        style.active.background = texture;
        style.focused.background = texture;

        style.normal.textColor = tint;
        style.hover.textColor = tint;
        style.active.textColor = tint;
        style.focused.textColor = tint;
        return style;
    }

    /// <summary>圆角带 1 像素描边的九宫格贴图（卡片 / 胶囊共用）。</summary>
    private static Texture2D CardTex(int radius, Color fill, Color border)
    {
        int size = (radius * 2) + 4;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear,
            hideFlags = HideFlags.HideAndDontSave,
        };

        Color clear = new UnityEngine.Color(0f, 0f, 0f, 0f);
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
                float inside = (dx == 0f && dy == 0f) ? 1f : Mathf.Clamp01((radius - distance) + 0.5f);
                if (inside <= 0f)
                {
                    texture.SetPixel(x, y, clear);
                    continue;
                }

                // 最外一圈走描边色，内侧走填充色
                bool edge = x == 0 || y == 0 || x == size - 1 || y == size - 1;
                Color pixel = edge ? border : fill;
                pixel.a *= inside;
                texture.SetPixel(x, y, pixel);
            }
        }

        texture.Apply();
        return texture;
    }

    /// <summary>
    /// 细滚动条：Unity 原生滚动条是 15px 宽的系统主题贴图，压在深色面板上很扎眼。
    /// 这里复制一份 GUI.skin，只替换滚动条与滑块，滚动视图期间临时换上，其它控件外观不变。
    /// </summary>
    private static void BuildScrollSkin()
    {
        try
        {
            GUISkin source = GUI.skin;
            if (source == null)
            {
                return;
            }

            GUISkin skin = UnityEngine.Object.Instantiate(source);
            if (skin == null)
            {
                return;
            }

            skin.hideFlags = HideFlags.HideAndDontSave;

            GUIStyle empty = new GUIStyle();
            empty.fixedWidth = 0f;
            empty.fixedHeight = 0f;

            Texture2D trackTex = Rounded(5, Color(0x0B, 0x10, 0x17, 0x70));
            GUIStyle track = new GUIStyle(source.verticalScrollbar)
            {
                border = new RectOffset(0, 0, 0, 0),
                margin = new RectOffset(0, 0, 0, 0),
                fixedWidth = ScrollWidth,
                fixedHeight = 0f,
            };
            track.normal.background = trackTex;
            track.hover.background = trackTex;
            track.active.background = trackTex;
            track.focused.background = trackTex;
            skin.verticalScrollbar = track;

            GUIStyle thumb = new GUIStyle(source.verticalScrollbarThumb)
            {
                border = new RectOffset(5, 5, 5, 5),
                margin = new RectOffset(1, 1, 2, 2),
                fixedWidth = ScrollWidth - 2f,
            };
            thumb.normal.background = Rounded(5, Color(0x3C, 0x4B, 0x60, 0xE0));
            thumb.hover.background = Rounded(5, Color(0x4E, 0x62, 0x7C, 0xF0));
            thumb.active.background = Rounded(5, Accent);
            thumb.focused.background = thumb.normal.background;
            skin.verticalScrollbarThumb = thumb;

            skin.verticalScrollbarUpButton = empty;
            skin.verticalScrollbarDownButton = empty;

            Texture2D hTrackTex = Rounded(5, Color(0x0B, 0x10, 0x17, 0x70));
            GUIStyle hTrack = new GUIStyle(source.horizontalScrollbar)
            {
                border = new RectOffset(0, 0, 0, 0),
                margin = new RectOffset(0, 0, 0, 0),
                fixedHeight = ScrollWidth,
                fixedWidth = 0f,
            };
            hTrack.normal.background = hTrackTex;
            hTrack.hover.background = hTrackTex;
            hTrack.active.background = hTrackTex;
            skin.horizontalScrollbar = hTrack;

            GUIStyle hThumb = new GUIStyle(source.horizontalScrollbarThumb)
            {
                border = new RectOffset(5, 5, 5, 5),
                margin = new RectOffset(2, 2, 1, 1),
                fixedHeight = ScrollWidth - 2f,
            };
            hThumb.normal.background = Rounded(5, Color(0x3C, 0x4B, 0x60, 0xE0));
            hThumb.hover.background = Rounded(5, Color(0x4E, 0x62, 0x7C, 0xF0));
            hThumb.active.background = Rounded(5, Accent);
            skin.horizontalScrollbarThumb = hThumb;

            skin.horizontalScrollbarLeftButton = empty;
            skin.horizontalScrollbarRightButton = empty;

            _scrollSkin = skin;
        }
        catch (Exception exception)
        {
            // 换皮肤失败就继续用原生滚动条，不影响功能（只是没那么细）
            _scrollSkin = null;
            Plugin.Log?.LogDebug("[UiSkin] 细滚动条样式构建失败，回退原生滚动条: " + exception.Message);
        }
    }

    /// <summary>进入滚动视图前换上细滚动条 skin，返回原 skin 供 PopSkin 还原。</summary>
    internal static GUISkin? PushSkin()
    {
        GUISkin? previous = GUI.skin;
        if (_scrollSkin != null)
        {
            GUI.skin = _scrollSkin;
        }

        return previous;
    }

    /// <summary>还原 skin。</summary>
    internal static void PopSkin(GUISkin? previous)
    {
        if (previous != null)
        {
            GUI.skin = previous;
        }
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

    /// <summary>勾选框样式：外一圈描边，fill 传 null 就是空心。</summary>
    private static GUIStyle CheckBoxStyle(Color border, Color? fill)
    {
        GUIStyle style = new GUIStyle(GUI.skin.box)
        {
            fontSize = 0,
            alignment = TextAnchor.MiddleCenter,
            richText = false,
            wordWrap = false,
            border = new RectOffset(3, 3, 3, 3),
            padding = new RectOffset(0, 0, 0, 0),
            margin = new RectOffset(0, 0, 0, 0),
            overflow = new RectOffset(0, 0, 0, 0),
        };

        Texture2D texture = Framed(border, fill ?? new UnityEngine.Color(border.r, border.g, border.b, 0f));
        style.normal.background = texture;
        style.hover.background = texture;
        style.active.background = texture;
        style.focused.background = texture;
        style.onNormal.background = texture;
        return style;
    }

    /// <summary>方形描边贴图：最外两圈是描边色，内部是填充色，四角按圆角收边。</summary>
    private static Texture2D Framed(Color border, Color fill)
    {
        const int radius = 3;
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
                float inside = (dx == 0f && dy == 0f) ? 1f : Mathf.Clamp01((radius - distance) + 0.5f);

                // 最外两圈走描边色（九宫格拉伸后仍然是 2px），内部走填充色
                bool edge = x < 2 || y < 2 || x >= size - 2 || y >= size - 2;
                Color pixel = edge ? border : fill;
                pixel.a *= inside;
                texture.SetPixel(x, y, pixel);
            }
        }

        texture.Apply();
        return texture;
    }

    /// <summary>对勾贴图：透明底上画一条折线，做"已勾选"的确认符号。</summary>
    private static Texture2D CheckMarkTexture(int size, Color color, float thickness)
    {
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear,
            hideFlags = HideFlags.HideAndDontSave,
        };

        // 归一化坐标（y 轴朝上）：左短下探 → 谷底 → 右上拉长，就是屏幕上那个勾
        Vector2[] points =
        {
            new Vector2(0.22f, 0.54f),
            new Vector2(0.42f, 0.30f),
            new Vector2(0.78f, 0.74f),
        };

        Color clear = new UnityEngine.Color(color.r, color.g, color.b, 0f);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float px = (x + 0.5f) / size;
                float py = 1f - ((y + 0.5f) / size); // 贴图行序是从上往下，翻一次才对得上屏幕方向
                float best = float.MaxValue;

                for (int i = 0; i < points.Length - 1; i++)
                {
                    best = Mathf.Min(best, DistanceToSegment(new Vector2(px, py), points[i], points[i + 1]));
                }

                float alpha = Mathf.Clamp01((thickness - best) * size);
                Color pixel = color;
                pixel.a *= alpha;
                texture.SetPixel(x, y, alpha <= 0f ? clear : pixel);
            }
        }

        texture.Apply();
        return texture;
    }

    private static float DistanceToSegment(Vector2 point, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float lengthSquared = ab.sqrMagnitude;
        if (lengthSquared <= 0.0001f)
        {
            return Vector2.Distance(point, a);
        }

        float t = Mathf.Clamp01(Vector2.Dot(point - a, ab) / lengthSquared);
        return Vector2.Distance(point, a + (ab * t));
    }

    /// <summary>
    /// 一个按钮按文字实测需要的宽度（字形宽度 + 样式左右 padding + 两端余量）。
    /// 之前按钮宽度全是按字数拍出来的硬编码（104f/146f），中文 7 个字就要 111px，
    /// 于是「批量加入白名单」被裁成「批量加入白...」，这里改成量出来再给。
    /// </summary>
    internal static float ButtonWidth(string? label, GUIStyle style, float min = 76f, float pad = 10f)
    {
        if (string.IsNullOrEmpty(label))
        {
            return min;
        }

        // 走带缓存的 TextWidth，别再为一次测量新建 GUIContent
        float width = TextWidth(label, style) + style.padding.left + style.padding.right + pad;
        return Mathf.Max(min, Mathf.Ceil(width));
    }

    /// <summary>取同色系的降级小字号按钮（工具条排不下时用，宁可字小一点也不裁字）。</summary>
    internal static GUIStyle SmallOf(GUIStyle style)
    {
        if (ReferenceEquals(style, ButtonPrimary))
        {
            return ButtonPrimarySmall;
        }

        if (ReferenceEquals(style, ButtonDanger))
        {
            return ButtonDangerSmall;
        }

        return ButtonSmall;
    }

    // 复用一个 GUIContent 量宽度，避免每帧为测量新建对象
    private static readonly GUIContent Measurer = new GUIContent();

    // 文本宽度缓存：key =（样式指纹, 文案）。CalcSize 要走字体度量，是面板里最贵的调用之一，
    // 而 IMGUI 每帧都会重复问同一批文案多宽，量一次就够。
    // 语言切换时文案本身变了，自然落到新 key；字号/字体/内边距变化会改变样式指纹，旧值不会被误用。
    private const int MeasureCacheLimit = 2048;
    private static readonly Dictionary<(int Style, string Text), float> MeasureCache = new(256);
    private static GUIStyle? _measuredStyle;
    private static int _measuredStyleKey;

    /// <summary>样式指纹：只取影响字形宽度与内边距的字段，避免每帧重复算。</summary>
    private static int StyleKey(GUIStyle style)
    {
        if (ReferenceEquals(style, _measuredStyle))
        {
            return _measuredStyleKey;
        }

        Font? font = style.font;
        string? fontName = font != null ? font.name : null;
        int key = unchecked((style.fontSize * 31)
                            ^ ((int)style.fontStyle * 17)
                            ^ (style.padding.left * 7)
                            ^ (style.padding.right * 11)
                            ^ (fontName != null ? fontName.GetHashCode() : 0));
        _measuredStyle = style;
        _measuredStyleKey = key;
        return key;
    }

    /// <summary>纯文字在给定样式下的像素宽度（用于所有"按文案留位置"的地方）。</summary>
    internal static float TextWidth(string? text, GUIStyle style)
    {
        if (string.IsNullOrEmpty(text) || style == null)
        {
            return 0f;
        }

        var key = (StyleKey(style), text);
        if (MeasureCache.TryGetValue(key, out float cached))
        {
            return cached;
        }

        Measurer.text = text;
        Measurer.tooltip = string.Empty;
        Measurer.image = null;
        float width = style.CalcSize(Measurer).x;

        // 文案量级本来就有限，真涨到上限就整表清空，比做 LRU 省心也不会泄漏
        if (MeasureCache.Count >= MeasureCacheLimit)
        {
            MeasureCache.Clear();
        }

        MeasureCache[key] = width;
        return width;
    }

    // 截断结果缓存：key =（样式指纹, 原文, 宽度桶）。行列表每帧都会问同一批长昵称，
    // 缓存后点击命中就不必再反复 Substring + 拼接（每帧几十个小字符串分配就是这么来的）。
    private static readonly Dictionary<(int Style, string Text, int Bucket), string> EllipsisCache = new(256);

    /// <summary>
    /// 文字超宽时按实测宽度截断并补「…」，返回的字符串与原文是同一个引用就表示没截断，
    /// 调用方用 ReferenceEquals 判断即可决定要不要挂 tooltip 显示全名。
    /// </summary>
    internal static string Ellipsis(string? text, GUIStyle style, float maxWidth)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        float full = TextWidth(text, style);
        if (full <= maxWidth || maxWidth <= 10f)
        {
            return text!;
        }

        // 0.25px 一档：正常布局下宽度稳定能命中，拖动窗口时又不会每像素建一个新条目
        var key = (StyleKey(style), text, Mathf.RoundToInt(maxWidth * 4f));
        if (EllipsisCache.TryGetValue(key, out string? hit))
        {
            return hit;
        }

        string result = EllipsisUncached(text, style, maxWidth);
        if (EllipsisCache.Count >= MeasureCacheLimit)
        {
            EllipsisCache.Clear();
        }

        EllipsisCache[key] = result;
        return result;
    }

    private static string EllipsisUncached(string text, GUIStyle style, float maxWidth)
    {

        const string dots = "…";
        float budget = maxWidth - TextWidth(dots, style);
        if (budget <= 0f)
        {
            return dots;
        }

        // 二分找最长能塞进预算的前缀：每次测量都走缓存，n 个字符最多 log2(n) 次测量，
        // 比"按比例估一次再逐个加减"更稳（长昵称原本可能连测十几次）
        int low = 0;
        int high = text!.Length - 1;
        while (low < high)
        {
            int mid = (low + high + 1) / 2;
            if (TextWidth(text.Substring(0, mid), style) <= budget)
            {
                low = mid;
            }
            else
            {
                high = mid - 1;
            }
        }

        return low <= 0 ? dots : text.Substring(0, low) + dots;
    }

    /// <summary>状态胶囊按文字实测的宽度（含胶囊左右内边距），徽标列就按它预留。</summary>
    internal static float BadgeWidth(string? text, GUIStyle style)
    {
        return Mathf.Max(46f, Mathf.Ceil(TextWidth(text, style)) + 2f);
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
                texture.SetPixel(x, y, color.a == 0f ? new UnityEngine.Color(color.r, color.g, color.b, 0f) : pixel);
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
