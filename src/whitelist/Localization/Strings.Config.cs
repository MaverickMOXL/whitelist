// whitelist 1.0.0 · 作者：BiliBiliMOXL
using System.Collections.Generic;

namespace whitelist.Localization;

/// <summary>配置项、拦截提示、屏幕提示与文件头注释的文本表（顺序：简中 / 英 / 日 / 韩 / 俄）。</summary>
internal static partial class Strings
{
    private static void AddConfig(Dictionary<string, string[]> t)
    {
        // ── 语言本身 ────────────────────────────────────────────────────────

        // ── 配置项名称（面板与 LethalConfig 共用） ──────────────────────────
        Add(t, "cfg.recordPlayers.name",
            "记录玩家", "Record players", "プレイヤーを記録", "플레이어 기록", "Записывать игроков");

        Add(t, "cfg.enforceWhitelist.name",
            "启用白名单", "Enforce whitelist", "ホワイトリストを有効化", "화이트리스트 사용", "Включить белый список");

        Add(t, "cfg.enforceBlacklist.name",
            "启用黑名单", "Enforce blacklist", "ブラックリストを有効化", "블랙리스트 사용", "Включить чёрный список");

        Add(t, "cfg.recordHost.name",
            "记录房主自己", "Record the host", "ホスト自身も記録", "호스트도 기록", "Записывать хоста");

        Add(t, "cfg.notifyOnKick.name",
            "名单提示", "List alerts", "リスト通知", "목록 알림", "Оповещения списков");

        Add(t, "cfg.pauseIntercept.name",
            "暂停名单拦截", "Pause blocking", "遮断を一時停止", "차단 일시 중지", "Пауза блокировки");

        Add(t, "cfg.rejectUnidentified.name",
            "认不出身份也拒绝", "Reject unknown IDs", "身元不明も拒否", "신원 불명도 거부", "Отклонять неизвестных");

        // ── 配置描述 ────────────────────────────────────────────────────────
        Add(t, "cfg.recordPlayers.desc",
            "是否把进入房间的玩家记录到同目录的 playerlist.txt。\n" +
            "记录依据是 SteamID（账号唯一标识）：同一玩家重复进房不会重复记录，改名只在备注里留一句曾用名。",
            "Record players who join your lobby into playerlist.txt next to the plugin DLL.\n" +
            "Records are keyed by SteamID, so re-joining never duplicates an entry; a rename is noted in the remarks.",
            "ロビーに入ったプレイヤーを同じフォルダの playerlist.txt に記録します。\n" +
            "記録の基準は SteamID です。再入室しても重複せず、改名は備考に残ります。",
            "로비에 들어온 플레이어를 같은 폴더의 playerlist.txt에 기록합니다.\n" +
            "기록 기준은 SteamID이며, 재입장해도 중복되지 않고 이름 변경은 비고에 남습니다.",
            "Записывать входящих в лобби игроков в playerlist.txt рядом с DLL.\n" +
            "Записи по SteamID: повторный вход не дублируется, смена имени попадает в примечание.");

        Add(t, "cfg.enforceWhitelist.desc",
            "是否只允许白名单里的玩家进入房间。\n" +
            "名单外的玩家会在连接握手阶段被直接拒绝：对方停在加载界面、进不了房间，不是先进来再被踢出去。\n" +
            "注意：刚装上模组时白名单是空的，先把自己人或朋友登记进来再开放房间。",
            "Only allow whitelisted players to join.\n" +
            "Outsiders are rejected during the connection handshake — they stop at the loading screen instead of being kicked later.\n" +
            "The list is empty on a fresh install: register yourself or friends first.",
            "ホワイトリストのプレイヤーだけ入室を許可します。\n" +
            "リスト外のプレイヤーは接続ハンドシェイクの段階で拒否され、ロビーには入れません。\n" +
            "導入直後はリストが空なので、先に自分やフレンドを登録してください。",
            "화이트리스트에 있는 플레이어만 입장을 허용합니다.\n" +
            "목록에 없는 플레이어는 연결 핸드셰이크 단계에서 거부되어 로비에 들어오지 못합니다.\n" +
            "설치 직후에는 목록이 비어 있으니 본인이나 친구를 먼저 등록하세요.",
            "Разрешать вход только игрокам из белого списка.\n" +
            "Остальные отклоняются на этапе рукопожатия и в лобби не попадают.\n" +
            "После установки список пуст — сначала добавьте себя или друзей.");

        Add(t, "cfg.enforceBlacklist.desc",
            "是否把黑名单（同目录的 blacklist.txt）里的玩家拒之门外。\n" +
            "同样是连接阶段拒绝：对方连房间都进不来，理由里会带上房主填的拉黑原因。\n" +
            "黑名单优先级高于白名单：同一个人两边都写了，按黑名单处理。",
            "Reject players listed in blacklist.txt (next to the plugin DLL).\n" +
            "Also rejected at the handshake stage, with your ban reason attached.\n" +
            "The blacklist wins when a SteamID appears in both lists.",
            "ブラックリスト（同じフォルダの blacklist.txt）のプレイヤーを拒否します。\n" +
            "こちらも接続段階で拒否し、記入した理由が添えられます。\n" +
            "両方に載っている場合はブラックリストが優先されます。",
            "blacklist.txt(같은 폴더)에 있는 플레이어를 거부합니다.\n" +
            "역시 연결 단계에서 거부되며, 입력한 차단 사유가 함께 전달됩니다.\n" +
            "양쪽에 모두 있으면 블랙리스트가 우선입니다.",
            "Отклонять игроков из blacklist.txt (рядом с DLL).\n" +
            "Тоже на этапе рукопожатия, с указанной причиной.\n" +
            "Приоритет у чёрного списка, если SteamID есть в обоих.");

        Add(t, "cfg.recordHost.desc",
            "是否把房主本人也写进 playerlist.txt（默认关闭，名单通常只需要外人）。",
            "Also write the host itself into playerlist.txt (off by default).",
            "ホスト自身も playerlist.txt に記録します（既定はオフ）。",
            "호스트 본인도 playerlist.txt에 기록합니다(기본 꺼짐).",
            "Записывать и самого хоста в playerlist.txt (по умолчанию выкл.).");

        Add(t, "cfg.pauseIntercept.desc",
            "临时关闭名单拦截：白名单之外的玩家不再被拦，黑名单玩家也不再被拒。\n" +
            "名单照旧保留，只是暂时不生效；恢复后，下一个连接进来的人才会按名单重新判定。",
            "Temporarily disable list blocking: outsiders get in and blacklisted players are not refused.\n" +
            "The lists stay intact; after resuming, the next connection is judged again.",
            "リスト遮断を一時的に停止します。リスト外もブラックリストも通します。\n" +
            "リストは保持され、再開後の次の接続から再び判定されます。",
            "목록 차단을 일시 중지합니다. 목록 밖 플레이어도, 블랙리스트도 통과합니다.\n" +
            "목록은 그대로 유지되며, 재개 후 다음 연결부터 다시 판정합니다.",
            "Временно отключить блокировку: проходят и чужие, и заблокированные.\n" +
            "Списки сохраняются; после возобновления решение принимается заново.");

        Add(t, "cfg.notifyOnKick.desc",
            "当有人本该被拦却出现在房间里（连接阶段没拦住）时，是否在房主屏幕上弹一条提示。\n" +
            "这只是排查用的提示，不是踢人，模组不会自动踢人。",
            "Show a HUD tip on the host screen when someone the lists should have blocked got in anyway.\n" +
            "This is a diagnostic tip only — the mod never kicks automatically.",
            "本来ブロックされるはずのプレイヤーが入室していた場合に、ホスト画面へ通知します。\n" +
            "あくまで診断用で、自動キックは行いません。",
            "차단되어야 할 플레이어가 입장해 있는 경우 호스트 화면에 알림을 표시합니다.\n" +
            "진단용 알림일 뿐이며 자동으로 내보내지 않습니다.",
            "Показывать подсказку хосту, если в лобби оказался тот, кого списки должны были отсечь.\n" +
            "Это только диагностика, автоматического кика нет.");

        Add(t, "cfg.rejectUnidentified.desc",
            "连接阶段读不到对方 SteamID 时，是否照样拒绝这次连接（默认开启）。\n" +
            "开启后效果最干脆：读不到身份的人进不来。关掉后这类人会直接进房，名单管不到他。",
            "Reject connections whose SteamID cannot be read (on by default).\n" +
            "If disabled, such players join and the lists cannot cover them.",
            "接続時に SteamID を取得できない場合も拒否します（既定はオン）。\n" +
            "オフにすると、そうした相手はそのまま入室でき、リストの対象外になります。",
            "연결 단계에서 SteamID를 읽을 수 없을 때도 거부합니다(기본 켜짐).\n" +
            "끄면 이런 플레이어는 그대로 입장하며 목록이 적용되지 않습니다.",
            "Отклонять подключения, у которых не удалось прочитать SteamID (вкл. по умолчанию).\n" +
            "Если выключить, такие игроки заходят и списки их не покрывают.");

        Add(t, "cfg.whitelistMessage.desc",
            "白名单之外的玩家连接时，对方屏幕上看到的那句话。\n" +
            "留空表示使用当前语言的默认提示；太长会被截断，避免写坏游戏的定长字段。",
            "Message shown to players rejected by the whitelist.\n" +
            "Empty means the built-in default for the current language; overly long text is truncated.",
            "ホワイトリスト外のプレイヤーに表示する文言。\n" +
            "空欄なら現在の言語の既定文言を使います。長すぎる場合は切り詰めます。",
            "화이트리스트에 없는 플레이어에게 표시할 문구입니다.\n" +
            "비우면 현재 언어의 기본 문구를 사용하며, 너무 길면 잘립니다.",
            "Сообщение для отклонённых по белому списку.\n" +
            "Пусто — стандартный текст текущего языка; слишком длинный текст обрезается.");

        Add(t, "cfg.blacklistMessage.desc",
            "黑名单玩家连接时，对方屏幕上看到的那句话。\n" +
            "拉黑时填了原因，模组会把原因接在这句后面；留空表示使用当前语言的默认提示。",
            "Message shown to blacklisted players.\n" +
            "The ban reason, if any, is appended after it; empty means the built-in default.",
            "ブラックリストのプレイヤーに表示する文言。\n" +
            "理由が入力されていれば、この後に付加されます。空欄なら既定の文言です。",
            "블랙리스트 플레이어에게 표시할 문구입니다.\n" +
            "차단 사유가 있으면 뒤에 붙습니다. 비우면 기본 문구를 사용합니다.",
            "Сообщение для заблокированных игроков.\n" +
            "Причина, если указана, добавляется после. Пусто — стандартный текст.");

        Add(t, "cfg.panelKey.desc",
            "仅在未安装 LethalCompany_InputUtils 时生效的备用按键（默认不绑定）。\n" +
            "装了 InputUtils 请到游戏里「设置 → 按键绑定」→「打开白名单面板」自行绑定。",
            "Fallback hotkey used only when LethalCompany_InputUtils is not installed (unbound by default).\n" +
            "With InputUtils installed, bind it under Settings → Change keybinds → Open whitelist panel.",
            "LethalCompany_InputUtils 未導入時のみ有効な代替キー（既定は未割当）。\n" +
            "導入済みなら「設定 → キーバインド」→「ホワイトリストパネルを開く」で割り当ててください。",
            "LethalCompany_InputUtils가 없을 때만 쓰는 대체 키입니다(기본 미할당).\n" +
            "설치했다면 설정 → 키 바인드 → '화이트리스트 패널 열기'에서 지정하세요.",
            "Резервная клавиша, если LethalCompany_InputUtils не установлен (по умолчанию не назначена).\n" +
            "С InputUtils назначьте в Настройки → Клавиши → Открыть панель списков.");

        // ── 拒绝提示（发给对方看，非本国语言时保留英文对照） ────────────────
        Add(t, "reject.default",
            "你不是该玩家的好友 / You are not a friend of this player",
            "You are not a friend of this player",
            "このプレイヤーのフレンドではありません / You are not a friend of this player",
            "이 플레이어의 친구가 아닙니다 / You are not a friend of this player",
            "Вы не в списке друзей этого игрока / You are not a friend of this player");

        Add(t, "reject.unidentified",
            "该房间启用了白名单，但房主端无法确认你的 SteamID，已拒绝连接 / Connection refused: the host could not read your SteamID.",
            "Connection refused: this lobby uses a whitelist and the host could not read your SteamID.",
            "ホワイトリストが有効ですが、ホスト側で SteamID を確認できず接続を拒否しました / Connection refused: the host could not read your SteamID.",
            "화이트리스트가 켜져 있지만 호스트가 SteamID를 확인할 수 없어 연결을 거부했습니다 / Connection refused: the host could not read your SteamID.",
            "В лобби включён белый список, но хост не смог прочитать ваш SteamID / Connection refused: the host could not read your SteamID.");

        Add(t, "reject.reasonPrefix",
            " 原因：",
            " Reason: ",
            " 理由：",
            " 사유: ",
            " Причина: ");

        // ── 踢出与巡检（屏幕提示 / 面板反馈） ──────────────────────────────
        Add(t, "kick.playerLeft",
            "玩家已离开", "player already left", "プレイヤーは退出済み", "이미 나간 플레이어", "игрок уже вышел");

        Add(t, "kick.hostOnly",
            "只有房主可以踢人", "only the host can kick", "キックできるのはホストのみ", "호스트만 내보낼 수 있음", "кикать может только хост");

        Add(t, "kick.notReady",
            "大厅尚未就绪", "lobby is not ready", "ロビーの準備ができていません", "로비가 아직 준비되지 않음", "лобби не готово");

        Add(t, "kick.self",
            "不能踢出自己", "cannot kick yourself", "自分はキックできません", "자신은 내보낼 수 없음", "нельзя кикнуть себя");

        Add(t, "kick.ok",
            "已踢出", "was kicked", "キックしました", "내보냈습니다", "исключён");

        Add(t, "kick.failed",
            "踢出失败：{0}", "kick failed: {0}", "キック失敗：{0}", "내보내기 실패: {0}", "ошибка кика: {0}");

        Add(t, "inspect.title",
            "名单巡检", "List check", "リスト監査", "목록 점검", "Проверка списков");

        Add(t, "inspect.why.blacklist",
            "在黑名单中", "is on the blacklist", "ブラックリストに載っています", "블랙리스트에 있습니다", "числится в чёрном списке");

        Add(t, "inspect.why.whitelist",
            "不在白名单中", "is not on the whitelist", "ホワイトリストにありません", "화이트리스트에 없습니다", "отсутствует в белом списке");

        Add(t, "inspect.body",
            "{0} {1}，但已经进房（连接阶段没拦住，请查看日志）。",
            "{0} {1} but is already in the lobby (the handshake did not block it — check the log).",
            "{0} は{1}が、すでに入室しています（接続段階で止められていません。ログを確認してください）。",
            "{0} {1}이지만 이미 입장했습니다(연결 단계에서 차단되지 않았습니다. 로그를 확인하세요).",
            "{0}: {1}, но игрок уже в лобби (на этапе подключения не отсечён — смотрите лог).");

        // ── 按键绑定 ────────────────────────────────────────────────────────

        // 三个名单文件的表头注释固定为「中文行 + 英文行」双语，与界面语言无关，
        // 文本直接定义在 Core\ListFileHeaders.cs，不再从这里按语言取。
        // （原来 header.whitelist.* / header.blacklist.* / header.playerlist.* 八个键已随之移除。）

        // ── 一键清空（LethalConfig 的按钮项与游戏内面板共用）──────────────────
        Add(t, "cfg.clearWhite.name",
            "一键清空白名单列表", "Clear the whole whitelist", "ホワイトリストを一括クリア", "화이트리스트 전체 비우기", "Очистить белый список");

        Add(t, "cfg.clearWhite.desc",
            "点一次进入待确认状态，10 秒内再点一次才真的清空；超过 10 秒自动取消。\n" +
            "清空前会先把 whitelist.txt 复制成带时间戳的 .bak（同一秒内重复清空会补 -1、-2，不会覆盖旧备份）。\n" +
            "备份失败就不清：宁可点不动，也不会把你的白名单烧掉。",
            "First click asks for confirmation; click again within 10 seconds to really clear it. After 10 seconds it cancels itself.\n" +
            "Before clearing, whitelist.txt is copied to a timestamped .bak (repeat clears in the same second get -1, -2; old backups are never overwritten).\n" +
            "If the backup fails, nothing is cleared — the whitelist is never lost.",
            "1 回目のクリックで確認待ちになり、10 秒以内にもう一度クリックすると実際にクリアします。10 秒を過ぎると自動で取り消されます。\n" +
            "クリア前に whitelist.txt をタイムスタンプ付きの .bak にコピーします（同じ秒に繰り返すと -1、-2 が付き、古いバックアップは上書きしません）。\n" +
            "バックアップに失敗した場合はクリアしません。ホワイトリストを失うことはありません。",
            "한 번 누르면 확인 대기 상태가 되고, 10초 안에 다시 누르면 실제로 비웁니다. 10초가 지나면 자동으로 취소됩니다.\n" +
            "비우기 전에 whitelist.txt를 타임스탬프가 붙은 .bak으로 복사합니다(같은 초에 반복하면 -1, -2가 붙고 이전 백업은 덮어쓰지 않습니다).\n" +
            "백업에 실패하면 비우지 않습니다. 화이트리스트를 잃는 일은 없습니다.",
            "Первый клик запрашивает подтверждение, второй в течение 10 секунд действительно очищает список; через 10 секунд запрос отменяется сам.\n" +
            "Перед очисткой whitelist.txt копируется в .bak с отметкой времени (повтор в ту же секунду получает -1, -2; старые копии не перезаписываются).\n" +
            "Если копия не удалась, очистка не выполняется — белый список не потеряется.");

        Add(t, "cfg.clearBlack.name",
            "一键清空黑名单列表", "Clear the whole blacklist", "ブラックリストを一括クリア", "블랙리스트 전체 비우기", "Очистить чёрный список");

        Add(t, "cfg.clearBlack.desc",
            "点一次进入待确认状态，10 秒内再点一次才真的清空；超过 10 秒自动取消。\n" +
            "清空前会先把 blacklist.txt 复制成带时间戳的 .bak（同一秒内重复清空会补 -1、-2，不会覆盖旧备份）。\n" +
            "备份失败就不清。注意：清空等于把所有人都解除拉黑，被拉黑的人可以重新进房。",
            "First click asks for confirmation; click again within 10 seconds to really clear it. After 10 seconds it cancels itself.\n" +
            "Before clearing, blacklist.txt is copied to a timestamped .bak (repeat clears in the same second get -1, -2; old backups are never overwritten).\n" +
            "If the backup fails, nothing is cleared. Note: clearing un-bans everyone on the list.",
            "1 回目のクリックで確認待ちになり、10 秒以内にもう一度クリックすると実際にクリアします。10 秒を過ぎると自動で取り消されます。\n" +
            "クリア前に blacklist.txt をタイムスタンプ付きの .bak にコピーします（同じ秒に繰り返すと -1、-2 が付き、古いバックアップは上書きしません）。\n" +
            "バックアップに失敗した場合はクリアしません。クリアすると全員のブロックが解除されます。",
            "한 번 누르면 확인 대기 상태가 되고, 10초 안에 다시 누르면 실제로 비웁니다. 10초가 지나면 자동으로 취소됩니다.\n" +
            "비우기 전에 blacklist.txt를 타임스탬프가 붙은 .bak으로 복사합니다(같은 초에 반복하면 -1, -2가 붙고 이전 백업은 덮어쓰지 않습니다).\n" +
            "백업에 실패하면 비우지 않습니다. 비우면 모든 차단이 풀립니다.",
            "Первый клик запрашивает подтверждение, второй в течение 10 секунд действительно очищает список; через 10 секунд запрос отменяется сам.\n" +
            "Перед очисткой blacklist.txt копируется в .bak с отметкой времени (повтор в ту же секунду получает -1, -2; старые копии не перезаписываются).\n" +
            "Если копия не удалась, очистка не выполняется. Учтите: очистка снимает блокировку со всех.");

        // ── 时间格式 ────────────────────────────────────────────────────────
        // 五个语言统一成同一串：记录时间是落在文件里的长期数据，不跟着界面语言变形，
        // 谁在哪个客户端打开 playerlist.txt / blacklist.txt，看到的都是同一个样子。
        // 纯数字加点，不用「年/月/日/时/分/秒」这类字面量，也不留空格，方便按 . 切开排序。
        Add(t, "time.format",
            "yyyy.MM.dd.HH.mm.ss",
            "yyyy.MM.dd.HH.mm.ss",
            "yyyy.MM.dd.HH.mm.ss",
            "yyyy.MM.dd.HH.mm.ss",
            "yyyy.MM.dd.HH.mm.ss");
    }
}
