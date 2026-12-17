// whitelist v1.1.0 · 作者：BiliBiliMOXL
using System.Globalization;
using System.Text.RegularExpressions;

namespace whitelist.Core;

/// <summary>
/// SteamID 归一化工具。
///
/// 模组内部一律使用 SteamID64（17 位、以 7656 开头），因为它是账号唯一标识，
/// 不随昵称、头像、链接个性化而变化。玩家如果手动往文件里写 SteamID32（9 位以内），
/// 这里会换算成 SteamID64 再参与比对，避免"手写名单不生效"这种低级坑。
/// </summary>
internal static class SteamIds
{
    /// <summary>SteamID64 的固定偏移量：SteamID64 = SteamID32 + 该值。</summary>
    private const ulong SteamId64Base = 76561197960265728UL;

    /// <summary>SteamID64 的合法上界（地球人口＋账号数的保守上限），用于过滤明显不是 ID 的数字。</summary>
    private const ulong SteamId64Max = 76561202255233023UL;

    /// <summary>从任意文本里抓取第一个 SteamID64（用于解析连接载荷、日志、手写名单等场景）。</summary>
    private static readonly Regex SteamId64Pattern = new Regex("7656119[0-9]{10}", RegexOptions.Compiled);

    /// <summary>把用户输入（可能是 17 位 SteamID64，也可能是 9 位 SteamID32）归一化为 SteamID64；失败返回 0。</summary>
    internal static ulong Normalize(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return 0UL;
        }

        string text = raw.Trim();
        if (!ulong.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out ulong value))
        {
            return 0UL;
        }

        return Normalize(value);
    }

    /// <summary>把数值归一化为 SteamID64：已经是 64 位原样返回，32 位自动加偏移，其余视为无效。</summary>
    internal static ulong Normalize(ulong value)
    {
        if (value == 0UL)
        {
            return 0UL;
        }

        if (value >= SteamId64Base && value <= SteamId64Max)
        {
            return value;
        }

        // SteamID32 形态（账号编号，9 位以内）：加上固定偏移即可得到 SteamID64
        if (value < SteamId64Base)
        {
            ulong converted = value + SteamId64Base;
            return converted <= SteamId64Max ? converted : 0UL;
        }

        return 0UL;
    }

    /// <summary>判断一个数值本身是不是合法的 SteamID64（不做换算）。</summary>
    internal static bool IsSteamId64(ulong value) => value >= SteamId64Base && value <= SteamId64Max;

    /// <summary>
    /// 从连接载荷里提取 SteamID64。不同传输层塞进 Payload 的内容不一样
    /// （可能是 ASCII 数字串，也可能是二进制结构），这里做"文本 + 原始字节"两路扫描，
    /// 抓不到就返回 0，由调用方按"身份不明"处理。
    /// </summary>
    internal static ulong ExtractFromPayload(byte[]? payload)
    {
        if (payload == null || payload.Length == 0)
        {
            return 0UL;
        }

        // 1) 直接按 UTF8/ASCII 文本解析：载荷里出现连续 17 位数字时最快命中
        string text = System.Text.Encoding.UTF8.GetString(payload);
        Match match = SteamId64Pattern.Match(text);
        if (match.Success && ulong.TryParse(match.Value, NumberStyles.None, CultureInfo.InvariantCulture, out ulong fromText))
        {
            return Normalize(fromText);
        }

        // 2) 按小端 64 位整数窗口扫描：二进制载荷里 SteamID64 通常以 ulong 明文存放
        for (int offset = 0; offset + 8 <= payload.Length; offset++)
        {
            ulong candidate = 0UL;
            for (int i = 7; i >= 0; i--)
            {
                candidate = (candidate << 8) | payload[offset + i];
            }

            if (IsSteamId64(candidate))
            {
                return candidate;
            }
        }

        return 0UL;
    }
}
