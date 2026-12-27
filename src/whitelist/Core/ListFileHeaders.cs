// whitelist 1.0.0 · 作者：BiliBiliMOXL
namespace whitelist.Core;

/// <summary>
/// 三个名单文件（whitelist.txt / blacklist.txt / playerlist.txt）首次创建时写进去的表头注释。
///
/// 这里刻意不走 Loc：文件是落在磁盘上的长期产物，谁拿到这个 txt 都要能读，
/// 不该因为房主当前用的是哪种界面语言就变成另一种语言。所以固定「中文一行 + 英文一行」，
/// 英文紧跟对应的中文行，全部以 # 开头，不管谁打开，至少能看懂其中一半。
///
/// 只在文件不存在时写表头；已经存在的文件不会被改写，玩家自己写的注释也不会被清掉。
/// </summary>
internal static class ListFileHeaders
{
    /// <summary>whitelist.txt 的表头（三组，中英各一行）。</summary>
    internal const string Whitelist =
        "# whitelist 模组 · 白名单（与插件 DLL 同目录）\n" +
        "# whitelist mod · whitelist (next to the plugin DLL)\n" +
        "# 每行一个玩家：steamid | 昵称（昵称可省略，仅用于显示）\n" +
        "# One player per line: steamid | nickname (nickname optional, display only)\n" +
        "# 也可以直接用面板按键登记，无需手写此文件\n" +
        "# You can also register players from the panel — no need to edit this file by hand\n";

    /// <summary>blacklist.txt 的表头（三组，中英各一行）。</summary>
    internal const string Blacklist =
        "# whitelist 模组 · 黑名单（与插件 DLL 同目录）\n" +
        "# whitelist mod · blacklist (next to the plugin DLL)\n" +
        "# 格式：steamid | 昵称 | 拉黑时间 | 原因（后三列可省略）\n" +
        "# Format: steamid | nickname | banned time | reason (last three optional)\n" +
        "# 名单里的玩家连接会被直接拒绝、进不了房间；也可以直接用面板的“拉黑”按键登记\n" +
        "# Listed players are refused at the door; you can also use the Blacklist button in the panel\n";

    /// <summary>playerlist.txt 的表头（两组，中英各一行）。</summary>
    internal const string PlayerList =
        "# whitelist 模组 · 进房玩家记录（与插件 DLL 同目录）\n" +
        "# whitelist mod · players who joined (next to the plugin DLL)\n" +
        "# 格式：玩家名 | steamid | 记录时间 | 备注（有曾用名时才写备注列）\n" +
        "# Format: player name | steamid | recorded time | note (note only when a former name exists)\n";
}
