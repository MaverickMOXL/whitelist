// whitelist v1.1.6 · 作者：BiliBiliMOXL
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using GameNetcodeStuff;
using HarmonyLib;

using whitelist.Localization;

namespace whitelist.Core;

/// <summary>
/// 连接阶段"认人"：从 Steam 传输层里问出"当前这条连接是谁"。
///
/// 背景：Lethal Company 的 <c>ConnectionApprovalRequest</c> 只给了客户端网络 ID 和一段载荷，
/// 都不保证带着 SteamID。但房主的 Steam 传输层（FacepunchTransport）在连接刚建立时，
/// 就已经把每条连接的 <c>connectionId → SteamId</c> 存进了自己的字典里。
/// 于是我们用反射读出整本字典，减掉"已经在房间里的人"，剩下的就是正在握手的那位。
///
/// 为什么用反射：传输层是第三方程序集，不同版本字段名/可见性都可能变。
/// 反射取不到只会让本模组少一条线索（记日志），不会让整份代码编译失败或让房主游戏崩掉。
/// </summary>
internal static class TransportSteamResolver
{
    private static Type? _networkManagerType;
    private static PropertyInfo? _singletonProperty;
    private static PropertyInfo? _networkConfigProperty;
    private static PropertyInfo? _networkTransportProperty;
    private static FieldInfo? _connectedClientsField;
    private static FieldInfo? _clientSteamIdField;
    private static PropertyInfo? _steamIdValueProperty;
    private static FieldInfo? _steamIdValueField;

    /// <summary>
    /// 解析"正在连接的人"的 SteamID。成功返回 SteamID64，失败返回 0 并在 <paramref name="detail"/> 里说明卡在哪一步。
    /// </summary>
    internal static ulong ResolveConnectingSteamId(out string detail)
    {
        detail = string.Empty;

        if (!TryReadConnections(out Dictionary<ulong, ulong> connections, out string why))
        {
            detail = why;
            return 0UL;
        }

        if (connections.Count == 0)
        {
            detail = "no connection recorded in the transport layer yet";
            return 0UL;
        }

        HashSet<ulong> known = CollectKnownSteamIds();
        ulong candidate = 0UL;
        int unknownCount = 0;

        foreach (KeyValuePair<ulong, ulong> pair in connections)
        {
            ulong steamId = pair.Value;
            if (steamId == 0UL || known.Contains(steamId))
            {
                continue;
            }

            candidate = steamId;
            unknownCount++;
        }

        if (unknownCount == 1)
        {
            detail = "derived by diffing transport connections against players in the lobby";
            return candidate;
        }

        detail = unknownCount == 0
            ? "no new connection outside the lobby in the transport layer"
            : $"{unknownCount} unknown connections in the transport layer, cannot tell which one";
        return 0UL;
    }

    /// <summary>采集"已经坐在房间里"的 SteamID，用于和传输层连接做差集。</summary>
    private static HashSet<ulong> CollectKnownSteamIds()
    {
        HashSet<ulong> known = new HashSet<ulong>();
        StartOfRound? round = StartOfRound.Instance;
        PlayerControllerB[]? all = round?.allPlayerScripts;
        if (all == null)
        {
            return known;
        }

        for (int i = 0; i < all.Length; i++)
        {
            PlayerControllerB player = all[i];
            if (player == null)
            {
                continue;
            }

            ulong steamId = SteamIds.Normalize(player.playerSteamId);
            if (steamId != 0UL)
            {
                known.Add(steamId);
            }
        }

        return known;
    }

    /// <summary>把传输层的 connectedClients 字典读成 connectionId → SteamID64。</summary>
    private static bool TryReadConnections(out Dictionary<ulong, ulong> map, out string why)
    {
        map = new Dictionary<ulong, ulong>();
        why = string.Empty;

        try
        {
            object? transport = GetTransport();
            if (transport == null)
            {
                why = "Steam transport object unavailable (network manager not ready or not a Steam transport)";
                return false;
            }

            _connectedClientsField ??= AccessTools.Field(transport.GetType(), "connectedClients");
            if (_connectedClientsField == null)
            {
                why = "connectedClients field not found on the Steam transport";
                return false;
            }

            if (_connectedClientsField.GetValue(transport) is not IDictionary dict)
            {
                why = "connectedClients is not an enumerable dictionary";
                return false;
            }

            foreach (DictionaryEntry entry in dict)
            {
                if (entry.Key is not ulong connectionId)
                {
                    continue;
                }

                ulong steamId = ReadSteamId(entry.Value);
                if (steamId != 0UL)
                {
                    map[connectionId] = steamId;
                }
            }

            return true;
        }
        catch (Exception ex)
        {
            why = "failed to read the Steam transport: " + ex.Message;
            return false;
        }
    }

    /// <summary>拿到当前使用的传输层实例（房主侧就是 FacepunchTransport）。</summary>
    private static object? GetTransport()
    {
        _networkManagerType ??= AccessTools.TypeByName("Unity.Netcode.NetworkManager");
        if (_networkManagerType == null)
        {
            return null;
        }

        _singletonProperty ??= _networkManagerType.GetProperty("Singleton", BindingFlags.Public | BindingFlags.Static);
        object? manager = _singletonProperty?.GetValue(null);
        if (manager == null)
        {
            return null;
        }

        _networkConfigProperty ??= manager.GetType().GetProperty("NetworkConfig");
        object? config = _networkConfigProperty?.GetValue(manager);
        if (config == null)
        {
            return null;
        }

        _networkTransportProperty ??= config.GetType().GetProperty("NetworkTransport");
        return _networkTransportProperty?.GetValue(config);
    }

    /// <summary>从一个连接条目里掏出 SteamID64（Facepunch 的 SteamId 是结构体，数字在它的 Value 里）。</summary>
    private static ulong ReadSteamId(object? client)
    {
        if (client == null)
        {
            return 0UL;
        }

        _clientSteamIdField ??= AccessTools.Field(client.GetType(), "steamId");
        object? raw = _clientSteamIdField?.GetValue(client);
        if (raw == null)
        {
            return 0UL;
        }

        if (raw is ulong direct)
        {
            return SteamIds.Normalize(direct);
        }

        Type rawType = raw.GetType();
        _steamIdValueProperty ??= rawType.GetProperty("Value", BindingFlags.Public | BindingFlags.Instance);
        if (_steamIdValueProperty?.GetValue(raw) is ulong fromProperty)
        {
            return SteamIds.Normalize(fromProperty);
        }

        _steamIdValueField ??= rawType.GetField("Value", BindingFlags.Public | BindingFlags.Instance);
        if (_steamIdValueField?.GetValue(raw) is ulong fromField)
        {
            return SteamIds.Normalize(fromField);
        }

        return SteamIds.Normalize(raw.ToString());
    }
}
