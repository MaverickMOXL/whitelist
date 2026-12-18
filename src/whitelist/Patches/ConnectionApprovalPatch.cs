// whitelist v1.1.6 · 作者：BiliBiliMOXL
using System;
using System.Reflection;
using GameNetcodeStuff;
using HarmonyLib;
using whitelist.Core;

using whitelist.Localization;

namespace whitelist.Patches;

/// <summary>
/// 连接握手阶段的唯一闸门：名单外/黑名单玩家在这里直接被拒之门外，压根进不来房间。
///
/// 原理：房主收到别人的连接请求时会走 <c>GameNetworkManager.ConnectionApproval</c>，
/// 方法里的 <c>ConnectionApprovalResponse.Approved</c> 决定“放不放他进大厅”。
/// 我们在方法执行完之后看一眼结果：原本就被拒的不动，原本被放行的再查黑名单与白名单，
/// 该拦的把 Approved 改回 false，并附一句拒绝理由 —— 对方停在加载界面，进不了房间。
///
/// 刻意不做“先放进来再踢”：踢出有延迟、会留下进房记录、还会在结算/开局瞬间漏一下，
/// 体验上就是“我在房里被赶出去”，不是“我进不去”。所以模组只在连接阶段拦人，
/// 房间内的巡检只写日志提示，绝不自动踢人（面板上手动请出仍保留，那是房主的主动操作）。
///
/// 为什么只做 Postfix 而不是 Prefix：Prefix 需要自己造整份响应（出生位置、预制体哈希等），
/// 容易被游戏版本改崩；Postfix 只改一个布尔值，最坏情况也只是“没拦住”，不会让正常玩家进不来。
///
/// 为什么用参数下标 + 反射而不是直接写类型：连接审批的请求/响应类型由 Netcode 程序集提供，
/// 不同游戏版本里它的可见性与命名空间会变。用 __0 / __1 拿参数、用反射读写字段，
/// 编译期就不依赖这些类型，游戏更新后最多是“字段名变了 → 记一条日志”，不会连带整份代码编译失败。
/// </summary>
[HarmonyPatch]
internal static class ConnectionApprovalPatch
{
    private static FieldInfo? _approvedField;
    private static FieldInfo? _reasonField;
    private static FieldInfo? _clientIdField;
    private static FieldInfo? _payloadField;

    /// <summary>拦截提示的兜底默认值：中英双语，被拦的玩家不论看哪种语言都能读懂。</summary>
    private static string DefaultRejectMessage => Loc.T("reject.default");

    /// <summary>提示文本长度上限：对方的 Reason 有可能是定长字符串，塞太长会写不进去。</summary>
    private const int MaxMessageLength = 120;

    /// <summary>认不出对方身份时的拒绝理由（宁可在门外拦错，也不放进来再赶）。</summary>
    private static string UnidentifiedMessage => Loc.T("reject.unidentified");

    /// <summary>Harmony 通过这个方法找补丁目标；找不到就自动跳过，不影响其他功能。</summary>
    private static MethodBase? TargetMethod()
    {
        MethodInfo? method = AccessTools.Method(typeof(GameNetworkManager), "ConnectionApproval");
        if (method == null)
        {
            Plugin.Log?.LogWarning("GameNetworkManager.ConnectionApproval not found: the approval stage cannot reject unlisted players; the lists only record this session.");
        }

        return method;
    }

    [HarmonyPostfix]
    private static void Postfix(object __0, object __1)
    {
        try
        {
            if (Plugin.Cfg == null)
            {
                return;
            }

            bool enforceWhitelist = Plugin.Cfg.EnforceWhitelist.Value;
            bool enforceBlacklist = Plugin.Cfg.EnforceBlacklist.Value;
            // 暂停拦截：勾选后名单判定直接跳过，不拦人也不拒人；记录照常。
            if (Plugin.Cfg.PauseIntercept.Value || !enforceWhitelist && !enforceBlacklist)
            {
                return;
            }

            object response = __1;
            FieldInfo? approved = _approvedField ??= response.GetType().GetField("Approved");
            if (approved == null || !(approved.GetValue(response) is bool wasApproved) || !wasApproved)
            {
                return; // 游戏自己已经拒了，不插手
            }

            ulong steamId = ResolveSteamId(__0, out string source);
            if (steamId == 0UL)
            {
                // 认不出身份时不放人：本模组只有连接阶段这一道闸，放进房间就再也拦不住了
                if (!Plugin.Cfg.RejectUnidentified.Value)
                {
                    Plugin.Log?.LogWarning($"Could not identify the incoming player ({source}); allowed through per config, list blocking does not apply to them.");
                    return;
                }

                Reject(response, approved, UnidentifiedMessage);
                Plugin.Log?.LogWarning($"Could not identify the incoming player ({source}); connection rejected. If a friend was wrongly blocked, turn off the reject-unidentified option.");
                return;
            }

            // 黑名单优先：同一个人两边都写了也只按黑名单处理，绝不会因为"在白名单里"就混进来
            if (enforceBlacklist && Plugin.Blacklist != null && Plugin.Blacklist.TryGet(steamId, out BlacklistEntry banned))
            {
                Reject(response, approved, BuildBlacklistMessage(banned.Reason));
                Plugin.Log?.LogInfo($"Rejected blacklisted connection: {steamId} (source: {source}; reason: {(banned.Reason.Length == 0 ? "none" : banned.Reason)})");
                return;
            }

            if (!enforceWhitelist || Plugin.Whitelist.Contains(steamId))
            {
                return;
            }

            Reject(response, approved, BuildWhitelistMessage());
            Plugin.Log?.LogInfo($"Rejected unlisted connection: {steamId} (source: {source})");
        }
        catch (Exception ex)
        {
            // 补丁自身出错绝不能让房主的游戏崩掉；这里放行并留痕，方便排查是谁没拦住
            Plugin.Log?.LogWarning($"Connection approval patch error, allowing this connection through: {ex.Message}");
        }
    }

    /// <summary>把这次连接判为拒绝：先改 Approved，再写上给对面看的理由。</summary>
    private static void Reject(object response, FieldInfo approved, string message)
    {
        approved.SetValue(response, false);
        ApplyReason(response, message);
    }

    /// <summary>白名单拦截提示：房主在配置里改过就用房主那句，留空就用默认那句。</summary>
    private static string BuildWhitelistMessage()
    {
        return ResolveMessage(Plugin.Cfg?.WhitelistRejectMessage?.Value);
    }

    /// <summary>
    /// 黑名单拦截提示：同样以房主的自定义提示为主体；
    /// 拉黑时要是填了原因，就把原因接在后面 —— 对方既知道进不去，也知道为什么。
    /// </summary>
    private static string BuildBlacklistMessage(string? reason)
    {
        string head = ResolveMessage(Plugin.Cfg?.BlacklistRejectMessage?.Value);
        string text = reason == null ? string.Empty : BlacklistStore.SanitizeReason(reason);
        if (text.Length == 0)
        {
            return head;
        }

        const int MaxReasonLength = 40;
        if (text.Length > MaxReasonLength)
        {
            text = text.Substring(0, MaxReasonLength) + "…";
        }

        return ClampMessage(head + Loc.T("reject.reasonPrefix") + text);
    }

    /// <summary>把配置里的提示规整一下：空字符串或全空格一律回落到默认提示。</summary>
    private static string ResolveMessage(string? configured)
    {
        string text = configured == null ? string.Empty : configured.Trim();
        return ClampMessage(text.Length == 0 ? DefaultRejectMessage : text);
    }

    /// <summary>超长截断，避免往定长字符串字段里塞不下导致整句丢失。</summary>
    private static string ClampMessage(string text)
    {
        return text.Length <= MaxMessageLength ? text : text.Substring(0, MaxMessageLength) + "…";
    }

    /// <summary>
    /// 三级认人：客户端网络 ID → 连接载荷 → Steam 传输层连接表。
    /// <paramref name="source"/> 会带回"这次是从哪一级认出来的"，方便房主看日志定位问题。
    /// </summary>
    private static ulong ResolveSteamId(object request, out string source)
    {
        // 第一级：客户端网络 ID —— 某些传输层直接把它填成 SteamID
        _clientIdField ??= request.GetType().GetField("ClientNetworkId");
        if (_clientIdField != null && _clientIdField.GetValue(request) is ulong clientId && SteamIds.IsSteamId64(clientId))
        {
            source = "client network id";
            return clientId;
        }

        // 第二级：连接载荷 —— 客户端可能把自己的 SteamID 一起塞进来
        _payloadField ??= request.GetType().GetField("Payload");
        if (_payloadField != null && _payloadField.GetValue(request) is byte[] payload)
        {
            ulong fromPayload = SteamIds.ExtractFromPayload(payload);
            if (fromPayload != 0UL)
            {
                source = "connection payload";
                return fromPayload;
            }
        }

        // 第三级：Steam 传输层里"房外的那条连接"就是这位正在握手的人
        ulong fromTransport = TransportSteamResolver.ResolveConnectingSteamId(out string detail);
        source = string.IsNullOrEmpty(detail) ? "Steam transport" : "Steam transport: " + detail;
        return fromTransport;
    }

    /// <summary>填写拒绝理由。字段类型随游戏版本可能是 string 或定长字符串，这里统一按最接近的类型塞进去。</summary>
    private static void ApplyReason(object response, string message)
    {
        try
        {
            _reasonField ??= response.GetType().GetField("Reason");
            if (_reasonField == null)
            {
                return;
            }

            object? value = _reasonField.FieldType == typeof(string)
                ? message
                : Activator.CreateInstance(_reasonField.FieldType, message);
            _reasonField.SetValue(response, value);
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"Failed to write the reject reason (the rejection itself still applies): {ex.Message}");
        }
    }
}
