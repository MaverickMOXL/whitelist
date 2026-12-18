// whitelist v1.1.6 · 作者：BiliBiliMOXL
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
            "这只是排查用的提示，不是踢人 —— 模组不会自动踢人。",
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

        // ── 名单文件头注释 ──────────────────────────────────────────────────
        Add(t, "header.whitelist.1",
            "# whitelist 模组 · 白名单（与插件 DLL 同目录）\n",
            "# whitelist mod · whitelist (next to the plugin DLL)\n",
            "# whitelist モッド · ホワイトリスト（プラグイン DLL と同じフォルダ）\n",
            "# whitelist 모드 · 화이트리스트 (플러그인 DLL과 같은 폴더)\n",
            "# Мод whitelist · белый список (рядом с DLL плагина)\n");

        Add(t, "header.whitelist.2",
            "# 每行一个玩家：steamid | 昵称（昵称可省略，仅用于显示）\n",
            "# One player per line: steamid | nickname (nickname optional, display only)\n",
            "# 1 行 1 人：steamid | ニックネーム（ニックネームは省略可、表示用）\n",
            "# 한 줄에 한 명: steamid | 닉네임 (닉네임은 생략 가능, 표시용)\n",
            "# Один игрок на строку: steamid | ник (ник необязателен)\n");

        Add(t, "header.whitelist.3",
            "# 也可以直接用面板按键登记，无需手写此文件\n",
            "# You can also register players from the panel — no need to edit this file by hand\n",
            "# パネルのボタンから登録することもできます（手書き不要）\n",
            "# 패널 버튼으로 등록할 수 있으니 직접 편집할 필요는 없습니다\n",
            "# Можно добавлять игроков из панели — вручную править файл не обязательно\n");

        Add(t, "header.blacklist.1",
            "# whitelist 模组 · 黑名单（与插件 DLL 同目录）\n",
            "# whitelist mod · blacklist (next to the plugin DLL)\n",
            "# whitelist モッド · ブラックリスト（プラグイン DLL と同じフォルダ）\n",
            "# whitelist 모드 · 블랙리스트 (플러그인 DLL과 같은 폴더)\n",
            "# Мод whitelist · чёрный список (рядом с DLL плагина)\n");

        Add(t, "header.blacklist.2",
            "# 格式：steamid | 昵称 | 拉黑时间 | 原因（后三列可省略）\n",
            "# Format: steamid | nickname | banned time | reason (last three optional)\n",
            "# 形式：steamid | ニックネーム | 登録日時 | 理由（後ろ 3 列は省略可）\n",
            "# 형식: steamid | 닉네임 | 차단 시각 | 사유 (뒤 세 칸은 생략 가능)\n",
            "# Формат: steamid | ник | время | причина (последние три необязательны)\n");

        Add(t, "header.blacklist.3",
            "# 名单里的玩家连接会被直接拒绝、进不了房间；也可以直接用面板的“拉黑”按键登记\n",
            "# Listed players are refused at the door; you can also use the Blacklist button in the panel\n",
            "# ここに載っているプレイヤーは入室できません。パネルの「ブラックリスト入り」からも登録できます\n",
            "# 여기 있는 플레이어는 입장이 거부됩니다. 패널의 차단 버튼으로도 등록할 수 있습니다\n",
            "# Игроки из списка не могут войти; можно добавлять их кнопкой в панели\n");

        // ── 玩家记录文件（playerlist.txt）────────────────────────────────────
        Add(t, "header.playerlist.1",
            "# whitelist 模组 · 进房玩家记录（与插件 DLL 同目录）\n",
            "# whitelist mod · players who joined (next to the plugin DLL)\n",
            "# whitelist モッド · 入室プレイヤー記録（プラグイン DLL と同じフォルダ）\n",
            "# whitelist 모드 · 입장한 플레이어 기록 (플러그인 DLL과 같은 폴더)\n",
            "# Мод whitelist · записи о входивших игроках (рядом с DLL плагина)\n");

        Add(t, "header.playerlist.2",
            "# 格式：玩家名 | steamid | 记录时间 | 备注（有曾用名时才写备注列）\n",
            "# Format: player name | steamid | recorded time | note (note only when a former name exists)\n",
            "# 形式：プレイヤー名 | steamid | 記録日時 | 備考（旧名がある場合のみ）\n",
            "# 형식: 플레이어 이름 | steamid | 기록 시각 | 비고 (이전 이름이 있을 때만)\n",
            "# Формат: имя | steamid | время записи | примечание (только при смене имени)\n");

        // ── 时间格式 ────────────────────────────────────────────────────────
        Add(t, "time.format",
            "yyyy'年'MM'月'dd'日'HH'时'mm'分'ss'秒'",
            "yyyy-MM-dd HH:mm:ss",
            "yyyy/MM/dd HH:mm:ss",
            "yyyy-MM-dd HH:mm:ss",
            "dd.MM.yyyy HH:mm:ss");
    }
}
