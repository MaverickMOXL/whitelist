// whitelist 1.0.0 · 作者：BiliBiliMOXL
using System.Collections.Generic;

namespace whitelist.Localization;

/// <summary>面板与运行时提示的文本表（顺序：简中 / 英 / 日 / 韩 / 俄）。</summary>
internal static partial class Strings
{
    private static void AddUi(Dictionary<string, string[]> t)
    {
        // ── 面板外壳 ────────────────────────────────────────────────────────
        Add(t, "ui.tip.needInGame",
            "进入游戏后才能打开白名单面板。",
            "You can only open the whitelist panel while in game.",
            "ゲーム内でのみホワイトリストパネルを開けます。",
            "게임에 입장한 뒤에만 화이트리스트 패널을 열 수 있습니다.",
            "Панель можно открыть только находясь в игре.");

        Add(t, "panel.title",
            "名单面板",
            "Whitelist Panel",
            "ホワイトリストパネル",
            "화이트리스트 패널",
            "Панель списков");

        Add(t, "panel.subtitle",
            "Whitelist · 白名单放人进来，黑名单把人挡在外面",
            "Whitelist · let your friends in, keep the rest out",
            "Whitelist · ホワイトリストで通し、ブラックリストで締め出す",
            "Whitelist · 화이트리스트는 들이고, 블랙리스트는 막습니다",
            "Whitelist · своих пускаем, остальных отсекаем");

        Add(t, "panel.count.whitelist",
            "白名单 <color=#{0}>{1}</color> 人",
            "Whitelist <color=#{0}>{1}</color>",
            "ホワイトリスト <color=#{0}>{1}</color> 人",
            "화이트리스트 <color=#{0}>{1}</color> 명",
            "Белый список <color=#{0}>{1}</color>");

        Add(t, "panel.count.blacklist",
            "　·　黑名单 <color=#{0}>{1}</color> 人",
            "　·　Blacklist <color=#{0}>{1}</color>",
            "　·　ブラックリスト <color=#{0}>{1}</color> 人",
            "　·　블랙리스트 <color=#{0}>{1}</color> 명",
            "　·　Чёрный список <color=#{0}>{1}</color>");

        Add(t, "panel.pause.on",
            "已暂停名单拦截：白名单外玩家不再被拦，名单照旧保留。",
            "List blocking paused: outsiders get in, the lists stay untouched.",
            "遮断を一時停止しました。リスト外でも通し、リストは保持されます。",
            "차단을 일시 중지했습니다. 목록 밖 플레이어도 통과하며 목록은 유지됩니다.",
            "Блокировка приостановлена: чужие проходят, списки сохранены.");

        Add(t, "panel.pause.off",
            "已恢复名单拦截：白名单外玩家会重新被拒绝。",
            "List blocking resumed: outsiders are rejected again.",
            "遮断を再開しました。リスト外のプレイヤーは再び拒否されます。",
            "차단을 다시 시작했습니다. 목록 밖 플레이어는 다시 거부됩니다.",
            "Блокировка возобновлена: чужие снова отклоняются.");

        // ── 标签页 ──────────────────────────────────────────────────────────
        Add(t, "tab.lobby",
            "房间内玩家（{0}）",
            "In lobby ({0})",
            "ロビーのプレイヤー（{0}）",
            "로비 플레이어 ({0})",
            "В лобби ({0})");

        Add(t, "tab.records",
            "已记录玩家（{0}）",
            "Recorded ({0})",
            "記録済み（{0}）",
            "기록된 플레이어 ({0})",
            "Записанные ({0})");

        Add(t, "tab.blacklist",
            "黑名单（{0}）",
            "Blacklist ({0})",
            "ブラックリスト（{0}）",
            "블랙리스트 ({0})",
            "Чёрный список ({0})");

        Add(t, "tab.settings",
            "设置",
            "Settings",
            "設定",
            "설정",
            "Настройки");

        // ── 设置页 ──────────────────────────────────────────────────────────
        Add(t, "settings.intro",
            "这里的开关和 LethalConfig 是同一份配置，改哪边都一样，点一下立即生效。",
            "These toggles share the same config as LethalConfig — change either side, it applies at once.",
            "ここのスイッチは LethalConfig と同じ設定です。どちらを変えてもすぐ反映されます。",
            "여기 스위치는 LethalConfig와 같은 설정입니다. 어느 쪽을 바꿔도 즉시 적용됩니다.",
            "Эти переключатели используют ту же конфигурацию, что и LethalConfig.");

        Add(t, "settings.group.basic",
            "1. 基础 / General",
            "1. General",
            "1. 基本",
            "1. 기본",
            "1. Основные");

        Add(t, "settings.group.advanced",
            "2. 高级 / Advanced",
            "2. Advanced",
            "2. 詳細",
            "2. 고급",
            "2. Дополнительно");

        Add(t, "settings.group.messages",
            "3. 拦截提示 / Messages",
            "3. Messages",
            "3. 拒否メッセージ",
            "3. 거부 메시지",
            "3. Сообщения");

        Add(t, "settings.button",
            "{0}:{1}",
            "{0}: {1}",
            "{0}：{1}",
            "{0}: {1}",
            "{0}: {1}");

        Add(t, "settings.enabled",
            "启用",
            "On",
            "有効",
            "사용",
            "Вкл");

        Add(t, "settings.disabled",
            "禁用",
            "Off",
            "無効",
            "사용 안 함",
            "Выкл");

        Add(t, "ui.tip.enabled",
            "{0}:已启用。",
            "{0}: turned on.",
            "{0}：有効にしました。",
            "{0}: 사용으로 변경했습니다.",
            "{0}: включено.");

        Add(t, "ui.tip.disabled",
            "{0}:已禁用。",
            "{0}: turned off.",
            "{0}：無効にしました。",
            "{0}: 사용 안 함으로 변경했습니다.",
            "{0}: отключено.");

        Add(t, "messages.intro",
            "被拦在门外的玩家看到的就是这两句；改完回车或点别处即保存，留空则使用默认提示。",
            "These two lines are what blocked players see. Press Enter or click elsewhere to save; leave empty for the default.",
            "締め出されたプレイヤーに表示される文言です。Enter または別の場所をクリックで保存、空欄なら既定の文言になります。",
            "차단된 플레이어가 보는 문구입니다. Enter 또는 다른 곳을 클릭하면 저장되고, 비우면 기본 문구가 사용됩니다.",
            "Именно это видят заблокированные игроки. Enter или клик вне поля сохраняет; пусто — значение по умолчанию.");

        Add(t, "messages.whiteLabel",
            "白名单拦截提示（不在白名单里的玩家看到的）",
            "Whitelist reject message (shown to players not on the whitelist)",
            "ホワイトリスト拒否メッセージ（リスト外のプレイヤーに表示）",
            "화이트리스트 거부 메시지 (목록에 없는 플레이어에게 표시)",
            "Сообщение отказа по белому списку (видят игроки вне списка)");

        Add(t, "messages.blackLabel",
            "黑名单拦截提示（拉黑时填的原因会接在这句后面）",
            "Blacklist reject message (the ban reason is appended after it)",
            "ブラックリスト拒否メッセージ（記入した理由がこの後に付きます）",
            "블랙리스트 거부 메시지 (차단 사유가 뒤에 붙습니다)",
            "Сообщение отказа по чёрному списку (причина добавляется после)");

        Add(t, "messages.tip.saved",
            "{0}:已保存。",
            "{0}: saved.",
            "{0}：保存しました。",
            "{0}: 저장했습니다.",
            "{0}: сохранено.");

        Add(t, "messages.tip.cleared",
            "{0}:已清空，将使用默认提示。",
            "{0}: cleared, the default message will be used.",
            "{0}：空にしました。既定の文言を使用します。",
            "{0}: 비웠습니다. 기본 문구를 사용합니다.",
            "{0}: очищено, будет использовано сообщение по умолчанию.");

        // ── 房间内玩家 ──────────────────────────────────────────────────────
        Add(t, "lobby.reasonLabel",
            "拉黑原因（可选）",
            "Ban reason (optional)",
            "理由（任意）",
            "차단 사유 (선택)",
            "Причина (необязательно)");

        Add(t, "lobby.reasonHint",
            "点行内「拉黑」时一起写入",
            "Saved together when you click Blacklist",
            "行内の「ブラックリスト入り」を押すと一緒に保存されます",
            "행의 블랙리스트 버튼을 누를 때 함께 저장됩니다",
            "Сохраняется вместе с блокировкой");

        Add(t, "lobby.empty.hosting",
            "房间里还没有其他玩家。等他们进来后，这里会自动出现。",
            "Nobody else is in the lobby yet. Players show up here once they join.",
            "まだ他のプレイヤーがいません。入室するとここに表示されます。",
            "아직 다른 플레이어가 없습니다. 입장하면 여기에 표시됩니다.",
            "В лобби пока никого нет. Игроки появятся здесь после входа.");

        Add(t, "lobby.empty.notHosting",
            "当前不是房主。开一间自己的房间，才能在这里看到进房的玩家。",
            "You are not the host. Host your own lobby to see who joins.",
            "あなたはホストではありません。自分でロビーを立てると入室者が表示されます。",
            "호스트가 아닙니다. 직접 로비를 열어야 입장한 플레이어가 표시됩니다.",
            "Вы не хост. Создайте своё лобби, чтобы видеть входящих игроков.");

        Add(t, "lobby.name.unnamed",
            "（未取名）",
            "(no name)",
            "（名前なし）",
            "(이름 없음)",
            "(без имени)");

        Add(t, "lobby.tag.host",
            "<color=#{0}>房主</color>",
            "<color=#{0}>Host</color>",
            "<color=#{0}>ホスト</color>",
            "<color=#{0}>호스트</color>",
            "<color=#{0}>Хост</color>");

        Add(t, "lobby.tag.you",
            "<color=#{0}>你</color>",
            "<color=#{0}>You</color>",
            "<color=#{0}>あなた</color>",
            "<color=#{0}>나</color>",
            "<color=#{0}>Вы</color>");

        Add(t, "lobby.steamid.pending",
            "SteamID 尚未取到（玩家可能还在加载）",
            "SteamID not available yet (the player may still be loading)",
            "SteamID 未取得（読み込み中の可能性）",
            "SteamID를 아직 가져오지 못했습니다(로딩 중일 수 있음)",
            "SteamID пока недоступен (возможно, игрок ещё загружается)");

        Add(t, "mark.sep",
            "　",
            " · ",
            "　",
            " · ",
            " · ");

        Add(t, "mark.hiddenList",
            "<color=#{0}>游戏内列表不显示</color>",
            "<color=#{0}>hidden in the in-game list</color>",
            "<color=#{0}>ゲーム内リストに非表示</color>",
            "<color=#{0}>게임 내 목록에 안 보임</color>",
            "<color=#{0}>скрыт в списке игры</color>");

        Add(t, "mark.nameHidden",
            "<color=#{0}>名字被隐藏</color>",
            "<color=#{0}>name hidden</color>",
            "<color=#{0}>名前が非表示</color>",
            "<color=#{0}>이름 숨김</color>",
            "<color=#{0}>имя скрыто</color>");

        Add(t, "mark.dead",
            "<color=#{0}>已死亡</color>",
            "<color=#{0}>dead</color>",
            "<color=#{0}>死亡</color>",
            "<color=#{0}>사망</color>",
            "<color=#{0}>мёртв</color>");

        Add(t, "status.blacklisted",
            "<color=#{0}>黑名单</color>",
            "<color=#{0}>Blacklisted</color>",
            "<color=#{0}>ブラックリスト</color>",
            "<color=#{0}>블랙리스트</color>",
            "<color=#{0}>В чёрном списке</color>");

        Add(t, "status.whitelisted",
            "<color=#{0}>白名单</color>",
            "<color=#{0}>Whitelisted</color>",
            "<color=#{0}>ホワイトリスト</color>",
            "<color=#{0}>화이트리스트</color>",
            "<color=#{0}>В белом списке</color>");

        Add(t, "status.outside",
            "<color=#{0}>名单外</color>",
            "<color=#{0}>Not listed</color>",
            "<color=#{0}>リスト外</color>",
            "<color=#{0}>목록에 없음</color>",
            "<color=#{0}>Вне списков</color>");

        Add(t, "status.inBlacklist",
            "　<color=#{0}>已在黑名单</color>",
            "　<color=#{0}>already blacklisted</color>",
            "　<color=#{0}>ブラックリスト済み</color>",
            "　<color=#{0}>블랙리스트에 있음</color>",
            "　<color=#{0}>уже в чёрном списке</color>");

        Add(t, "btn.inBlacklist",
            "已在黑名单",
            "Blacklisted",
            "ブラックリスト済み",
            "블랙리스트에 있음",
            "Уже заблокирован");

        Add(t, "btn.addWhitelist",
            "加入白名单",
            "Whitelist",
            "ホワイトリストに追加",
            "화이트리스트 추가",
            "В белый список");

        Add(t, "btn.removeWhitelist",
            "移出白名单",
            "Remove",
            "ホワイトリストから削除",
            "화이트리스트 제거",
            "Убрать из белого");

        Add(t, "btn.kick",
            "踢出",
            "Kick",
            "キック",
            "내보내기",
            "Кикнуть");

        Add(t, "btn.kickConfirm",
            "确认踢出",
            "Confirm",
            "キック確定",
            "내보내기 확인",
            "Подтвердить");

        Add(t, "btn.blacklist",
            "拉黑",
            "Blacklist",
            "ブラックリスト入り",
            "블랙리스트",
            "Заблокировать");

        Add(t, "btn.blacklistConfirm",
            "确认拉黑",
            "Confirm",
            "ブロック確定",
            "차단 확인",
            "Подтвердить");

        Add(t, "lobby.tip.kickConfirm",
            "再次点击“确认踢出”将把 {0} 移出房间。",
            "Click Confirm again to kick {0} out of the lobby.",
            "もう一度「キック確定」を押すと {0} をロビーから退出させます。",
            "다시 한 번 '내보내기 확인'을 누르면 {0} 님을 로비에서 내보냅니다.",
            "Нажмите «Подтвердить» ещё раз, чтобы исключить {0} из лобби.");

        Add(t, "lobby.tip.kickSuccess",
            "{0} {1}。",
            "{0} {1}.",
            "{0} を{1}。",
            "{0} {1}.",
            "{0}: {1}.");

        Add(t, "lobby.tip.noSteamId",
            "这名玩家还没取到 SteamID，稍等一下再操作。",
            "This player's SteamID is not available yet — wait a moment and try again.",
            "このプレイヤーの SteamID をまだ取得できていません。少し待ってから操作してください。",
            "이 플레이어의 SteamID를 아직 가져오지 못했습니다. 잠시 후 다시 시도하세요.",
            "SteamID этого игрока ещё не получен — подождите немного.");

        Add(t, "lobby.tip.blacklistConfirm",
            "再次点击“确认拉黑”将把 {0} 写进黑名单{1}，他下次连接会被直接拒绝。",
            "Click Confirm again to blacklist {0}{1}; the next connection will be refused.",
            "もう一度「ブロック確定」を押すと {0} をブラックリストに登録します{1}。次回の接続は拒否されます。",
            "다시 한 번 '차단 확인'을 누르면 {0} 님을 블랙리스트에 등록합니다{1}. 다음 연결은 거부됩니다.",
            "Нажмите «Подтвердить» ещё раз, чтобы внести {0} в чёрный список{1}. Следующее подключение будет отклонено.");

        Add(t, "lobby.tip.blacklistReasonPart",
            "（原因：{0}）",
            " (reason: {0})",
            "（理由：{0}）",
            " (사유: {0})",
            " (причина: {0})");

        Add(t, "notify.title.whitelist",
            "白名单",
            "Whitelist",
            "ホワイトリスト",
            "화이트리스트",
            "Белый список");

        Add(t, "notify.kickBody",
            "{0} 不在白名单中，已移出房间。",
            "{0} is not on the whitelist and was removed from the lobby.",
            "{0} はホワイトリストにないため、ロビーから退出させました。",
            "{0} 님은 화이트리스트에 없어 로비에서 내보냈습니다.",
            "{0} отсутствует в белом списке и был исключён из лобби.");

        // ── 已记录玩家 ──────────────────────────────────────────────────────
        Add(t, "records.clear",
            "清空",
            "Clear",
            "クリア",
            "지우기",
            "Очистить");

        Add(t, "records.count.all",
            "共 {0} 条记录",
            "{0} records",
            "全 {0} 件",
            "총 {0}건",
            "Всего записей: {0}");

        Add(t, "records.count.match",
            "匹配 {0} 条",
            "{0} matched",
            "{0} 件が一致",
            "{0}건 일치",
            "Совпадений: {0}");

        Add(t, "records.empty.none",
            "还没有记录。房主开局后，进入房间的玩家会自动写进 playerlist.txt。",
            "No records yet. Once the host starts a lobby, everyone who joins is written into playerlist.txt.",
            "まだ記録がありません。ホストが開始すると、入室したプレイヤーが playerlist.txt に自動で記録されます。",
            "아직 기록이 없습니다. 호스트가 시작하면 입장한 플레이어가 playerlist.txt에 자동 기록됩니다.",
            "Записей пока нет. После старта лобби входящие игроки попадут в playerlist.txt.");

        Add(t, "records.empty.noMatch",
            "没有匹配的玩家，换个关键字试试。",
            "No player matched — try another keyword.",
            "一致するプレイヤーがいません。別のキーワードを試してください。",
            "일치하는 플레이어가 없습니다. 다른 검색어를 입력해 보세요.",
            "Никого не найдено — попробуйте другой запрос.");

        Add(t, "records.timeLabel",
            "记录时间：{0}",
            "Recorded: {0}",
            "記録日時：{0}",
            "기록 시각: {0}",
            "Записан: {0}");

        Add(t, "records.source.steam",
            "来源：Steam好友",
            "Source: Steam friend",
            "取得元：Steamフレンド",
            "출처: Steam 친구",
            "Источник: друг Steam");

        Add(t, "records.source.manual",
            "来源：手动添加",
            "Source: added manually",
            "取得元：手動追加",
            "출처: 직접 추가",
            "Источник: добавлен вручную");

        // ── 黑名单页 ────────────────────────────────────────────────────────
        Add(t, "blacklist.empty",
            "黑名单是空的。到「房间内玩家」里点一下「拉黑」，那个人就会出现在这里。",
            "The blacklist is empty. Click Blacklist on the In lobby tab and the player shows up here.",
            "ブラックリストは空です。「ロビーのプレイヤー」で「ブラックリスト入り」を押すと、ここに表示されます。",
            "블랙리스트가 비어 있습니다. '로비 플레이어'에서 차단을 누르면 여기에 표시됩니다.",
            "Чёрный список пуст. Нажмите «Заблокировать» на вкладке лобби — игрок появится здесь.");

        Add(t, "blacklist.summary",
            "共 {0} 人 · 他们进房会被直接拦下，原因可以随时改",
            "{0} players · they are refused at the door, reasons can be edited anytime",
            "全 {0} 人 · 入室時に拒否されます。理由はいつでも変更できます",
            "총 {0}명 · 입장 시 거부되며 사유는 언제든 수정할 수 있습니다",
            "Всего: {0} · им отказано во входе, причину можно изменить в любой момент");

        Add(t, "blacklist.name.none",
            "（无昵称）",
            "(no nickname)",
            "（ニックネームなし）",
            "(닉네임 없음)",
            "(без ника)");

        Add(t, "blacklist.timeLabel",
            "拉黑于 {0}",
            "banned {0}",
            "{0} に登録",
            "{0} 차단",
            "заблокирован {0}");

        Add(t, "blacklist.reason",
            "原因",
            "Reason",
            "理由",
            "사유",
            "Причина");

        Add(t, "blacklist.save",
            "保存备注",
            "Save",
            "保存",
            "저장",
            "Сохранить");

        Add(t, "blacklist.remove",
            "解除拉黑",
            "Unban",
            "解除",
            "차단 해제",
            "Разблокировать");

        Add(t, "blacklist.tip.saved",
            "{0} 的拉黑原因已保存。",
            "Ban reason for {0} saved.",
            "{0} の理由を保存しました。",
            "{0} 님의 차단 사유를 저장했습니다.",
            "Причина блокировки {0} сохранена.");

        Add(t, "blacklist.tip.removed",
            "{0} 已解除拉黑，之后可以正常进房。",
            "{0} is unbanned and can join again.",
            "{0} の解除が完了しました。今後は通常どおり入室できます。",
            "{0} 님의 차단을 해제했습니다. 이제 정상적으로 입장할 수 있습니다.",
            "{0} разблокирован и снова может заходить.");

        // ── 底部状态栏 ──────────────────────────────────────────────────────
        Add(t, "footer.label",
            "提示状态",
            "Status",
            "ステータス",
            "상태",
            "Статус");

        Add(t, "footer.empty",
            "还没有操作记录。拉黑、踢出、增删名单的结果会显示在这一行。",
            "No actions yet. Results of kicks, bans and list edits appear on this line.",
            "まだ操作履歴がありません。キック・ブロック・リスト編集の結果がここに表示されます。",
            "아직 작업 기록이 없습니다. 차단, 내보내기, 목록 편집 결과가 이 줄에 표시됩니다.",
            "Действий пока не было. Результаты кика, блокировок и правок списков появятся здесь.");

        Add(t, "footer.stats",
            "playerlist.txt：{0} 条　·　whitelist.txt：{1} 人　·　blacklist.txt：{2} 人",
            "playerlist.txt: {0}　·　whitelist.txt: {1}　·　blacklist.txt: {2}",
            "playerlist.txt：{0} 件　·　whitelist.txt：{1} 人　·　blacklist.txt：{2} 人",
            "playerlist.txt: {0}건　·　whitelist.txt: {1}명　·　blacklist.txt: {2}명",
            "playerlist.txt: {0}　·　whitelist.txt: {1}　·　blacklist.txt: {2}");

        Add(t, "footer.openDir",
            "打开模组目录",
            "Open folder",
            "フォルダを開く",
            "폴더 열기",
            "Открыть папку");

        Add(t, "footer.tip.opened",
            "已在资源管理器打开模组目录。",
            "Opened the mod folder in the file manager.",
            "エクスプローラーでフォルダを開きました。",
            "파일 탐색기에서 모드 폴더를 열었습니다.",
            "Папка мода открыта в проводнике.");

        Add(t, "footer.tip.openFailed",
            "打开目录失败：{0}",
            "Failed to open the folder: {0}",
            "フォルダを開けませんでした：{0}",
            "폴더를 열지 못했습니다: {0}",
            "Не удалось открыть папку: {0}");

        // ── 操作反馈 ────────────────────────────────────────────────────────
        Add(t, "action.whitelist.removed",
            "{0} 已移出白名单。",
            "{0} removed from the whitelist.",
            "{0} をホワイトリストから削除しました。",
            "{0} 님을 화이트리스트에서 제거했습니다.",
            "{0} удалён из белого списка.");

        Add(t, "action.whitelist.added",
            "{0} 已加入白名单。",
            "{0} added to the whitelist.",
            "{0} をホワイトリストに追加しました。",
            "{0} 님을 화이트리스트에 추가했습니다.",
            "{0} добавлен в белый список.");

        Add(t, "action.whitelist.noStore",
            "白名单还没加载好，请稍后再试。",
            "The whitelist is not ready yet — try again in a moment.",
            "ホワイトリストの準備ができていません。少し後でもう一度お試しください。",
            "화이트리스트가 아직 준비되지 않았습니다. 잠시 후 다시 시도하세요.",
            "Белый список ещё не готов — попробуйте чуть позже.");

        Add(t, "action.blacklist.noStore",
            "黑名单仓库还没准备好，稍后再试。",
            "The blacklist store is not ready yet — try again in a moment.",
            "ブラックリストの準備ができていません。少し後で試してください。",
            "블랙리스트 저장소가 아직 준비되지 않았습니다. 잠시 후 다시 시도하세요.",
            "Хранилище чёрного списка ещё не готово — попробуйте позже.");

        Add(t, "action.blacklist.thisPlayer",
            "该玩家",
            "This player",
            "このプレイヤー",
            "해당 플레이어",
            "Этот игрок");

        Add(t, "action.blacklist.done",
            "{0} 已写入黑名单{1}{2}，他下次连接会被直接拒绝。",
            "{0} is now blacklisted{1}{2}; the next connection will be refused.",
            "{0} をブラックリストに登録しました{1}{2}。次回の接続は拒否されます。",
            "{0} 님을 블랙리스트에 등록했습니다{1}{2}. 다음 연결은 거부됩니다.",
            "{0} внесён в чёрный список{1}{2}. Следующее подключение будет отклонено.");

        Add(t, "action.blacklist.tailRemoved",
            "（同时移出白名单）",
            " (also removed from the whitelist)",
            "（ホワイトリストからも削除）",
            " (화이트리스트에서도 제거)",
            " (также убран из белого списка)");

        Add(t, "action.blacklist.alreadyIn",
            "（原本就在名单里，原因已更新）",
            " (already listed, reason updated)",
            "（既に登録済み。理由を更新しました）",
            " (이미 등록됨, 사유를 갱신함)",
            " (уже был в списке, причина обновлена)");

        Add(t, "action.blacklist.stillInside",
            "他现在还在房里，需要的话点一下「踢出」。",
            "They are still in the lobby — click Kick if you want them out now.",
            "まだロビーにいます。必要なら「キック」を押してください。",
            "아직 로비에 있습니다. 필요하면 '내보내기'를 누르세요.",
            "Он всё ещё в лобби — нажмите «Кикнуть», если нужно убрать сейчас.");

        Add(t, "action.blacklist.recordAdded",
            "{0} 已加入黑名单{1}。",
            "{0} added to the blacklist{1}.",
            "{0} をブラックリストに追加しました{1}。",
            "{0} 님을 블랙리스트에 추가했습니다{1}.",
            "{0} добавлен в чёрный список{1}.");

        Add(t, "action.blacklist.recordRemoved",
            "{0} 已解除拉黑。",
            "{0} unbanned.",
            "{0} の登録を解除しました。",
            "{0} 님의 차단을 해제했습니다.",
            "{0} разблокирован.");

        // ── Steam 好友页 ────────────────────────────────────────────────
        Add(t, "tab.steam",
            "Steam 好友",
            "Steam friends",
            "Steam フレンド",
            "Steam 친구",
            "Друзья Steam");

        Add(t, "steam.btn.fetch",
            "读取我的 Steam 好友",
            "Read my Steam friends",
            "Steam のフレンドを読み取る",
            "내 Steam 친구 읽기",
            "Прочитать друзей в Steam");

        Add(t, "steam.btn.refresh",
            "重新读取",
            "Read again",
            "再読み込み",
            "다시 읽기",
            "Прочитать снова");

        Add(t, "steam.status.notFetched",
            "尚未读取：点一次按钮，才会向 Steam 请求好友列表。",
            "Not read yet — press the button once to ask Steam for your friend list.",
            "まだ読み取っていません。ボタンを一度押すと Steam にフレンド一覧を問い合わせます。",
            "아직 읽지 않았습니다. 버튼을 한 번 누르면 Steam 에 친구 목록을 요청합니다.",
            "Ещё не прочитано: нажмите кнопку, чтобы запросить у Steam список друзей.");

        Add(t, "steam.status.summary",
            "好友 {0} 人",
            "Friends: {0}",
            "フレンド {0} 人",
            "친구 {0}명",
            "Друзей: {0}");

        Add(t, "steam.empty.notFetched",
            "点右上角按钮读取后，这里会列出好友。",
            "After you press the button at the top right, your friends show up here.",
            "右上のボタンで読み取ると、ここにフレンドが並びます。",
            "오른쪽 위 버튼으로 읽으면 여기에 친구가 표시됩니다.",
            "После нажатия кнопки справа сверху здесь появится список друзей.");

        Add(t, "steam.empty.none",
            "没有读到好友（好友列表可能为空，或当前账号处于离线状态）。",
            "No friends read (the friend list may be empty, or the account is offline).",
            "フレンドを取得できませんでした（一覧が空か、アカウントがオフラインです）。",
            "친구를 읽지 못했습니다(목록이 비었거나 계정이 오프라인 상태).",
            "Друзья не прочитаны (список пуст или аккаунт офлайн).");

        Add(t, "steam.tag.friend",
            "好友",
            "friend",
            "フレンド",
            "친구",
            "друг");

        Add(t, "steam.err.notReady",
            "Steam 客户端还没准备好：请先登录 Steam，再点一次读取。",
            "The Steam client is not ready: sign in to Steam, then read again.",
            "Steam クライアントの準備ができていません。Steam にサインインしてから、もう一度読み取ってください。",
            "Steam 클라이언트가 준비되지 않았습니다. Steam 에 로그인한 뒤 다시 읽어 주세요.",
            "Клиент Steam не готов: войдите в Steam и повторите чтение.");

        Add(t, "steam.err.noFriends",
            "还没读到好友：先点一次「读取我的 Steam 好友」。",
            "No friends read yet — press \"Read my Steam friends\" first.",
            "フレンド未取得：先に「Steam のフレンドを読み取る」を押してください。",
            "친구를 아직 읽지 않았습니다. 먼저 '내 Steam 친구 읽기'를 누르세요.",
            "Друзья ещё не прочитаны: сначала нажмите «Прочитать друзей в Steam».");

        Add(t, "steam.err.failed",
            "读取失败：{0}",
            "Reading failed: {0}",
            "読み取りに失敗しました：{0}",
            "읽기 실패: {0}",
            "Не удалось прочитать: {0}");

        Add(t, "steam.tip.fetched",
            "已读取好友 {0} 人。",
            "Read {0} friends.",
            "フレンド {0} 人を読み取りました。",
            "친구 {0}명을 읽었습니다.",
            "Прочитано друзей: {0}.");

        Add(t, "batch.black.reason",
            "面板批量拉黑，原因：命中黑名单优先规则",
            "Bulk blacklist from the panel",
            "パネルからの一括ブラックリスト",
            "패널 일괄 블랙리스트",
            "Массовый чёрный список из панели");

        // ── 多选与批量操作 ──────────────────────────────────────────────────
        Add(t, "select.all",
            "全选", "Select all", "すべて選択", "전체 선택", "Выбрать все");

        Add(t, "select.none",
            "取消全选", "Clear selection", "選択解除", "선택 해제", "Снять выбор");

        Add(t, "select.count",
            "已选 {0} 人", "{0} selected", "{0} 人を選択中", "{0}명 선택됨", "Выбрано: {0}");

        Add(t, "batch.white.add",
            "批量加入白名单", "Whitelist", "ホワイトへ追加", "화이트리스트에 추가", "В белый список");

        Add(t, "batch.white.remove",
            "批量移出白名单", "Unwhitelist", "ホワイトから外す", "화이트리스트에서 제거", "Из белого списка");

        Add(t, "batch.black.add",
            "批量加入黑名单", "Blacklist", "ブラックへ追加", "블랙리스트에 추가", "В чёрный список");

        Add(t, "batch.black.remove",
            "批量解除拉黑", "Unblacklist", "ブラックから外す", "블랙리스트에서 제거", "Из чёрного списка");

        Add(t, "batch.empty",
            "还没勾选玩家：先在左边打勾，或者点「全选」。",
            "No players selected — tick some rows first, or hit Select all.",
            "まだ誰も選択していません。左のチェックか「すべて選択」から選んでください。",
            "아직 선택한 플레이어가 없습니다. 왼쪽 체크박스나 전체 선택을 사용하세요.",
            "Никто не выбран — отметьте строки или нажмите «Выбрать все».");

        Add(t, "batch.failed",
            "名单还没准备好（可能是文件读取失败），详情看日志。",
            "The list is not ready yet (the file may have failed to load) — see the log.",
            "名簿の準備ができていません（読み込み失敗の可能性）。詳細はログを確認してください。",
            "명단이 준비되지 않았습니다(파일 읽기 실패일 수 있음). 자세한 내용은 로그를 확인하세요.",
            "Список ещё не готов (возможно, файл не удалось прочитать) — подробности в логе.");

        Add(t, "batch.white.add.done",
            "批量加入白名单：新增 {0} 人，已在名单 {1} 人跳过。",
            "Added to the whitelist: {0} new, {1} already listed and skipped.",
            "ホワイトリストへ一括追加：新規 {0} 人、既に登録済み {1} 人はスキップ。",
            "화이트리스트에 일괄 추가: 새로 {0}명, 이미 등록됨 {1}명은 건너뜀.",
            "Добавлено в белый список: новых {0}, уже было {1} — пропущены.");

        Add(t, "batch.white.remove.done",
            "批量移出白名单：移出 {0} 人，不在名单 {1} 人跳过。",
            "Removed from the whitelist: {0}, not on the list {1} skipped.",
            "ホワイトリストから一括削除：{0} 人を削除、未登録 {1} 人はスキップ。",
            "화이트리스트에서 일괄 제거: {0}명 제거, 목록에 없던 {1}명은 건너뜀.",
            "Убрано из белого списка: {0}, не было в списке {1} — пропущены.");

        Add(t, "batch.black.add.done",
            "批量拉黑：新增 {0} 人，已拉黑 {1} 人跳过，并从白名单移出 {2} 人。",
            "Added to the blacklist: {0} new, {1} already listed and skipped, {2} removed from the whitelist.",
            "一括ブロック：新規 {0} 人、既に登録済み {1} 人はスキップ、ホワイトリストから {2} 人削除。",
            "일괄 차단: 새로 {0}명, 이미 등록됨 {1}명은 건너뜀, 화이트리스트에서 {2}명 제거.",
            "Добавлено в чёрный список: новых {0}, уже было {1} — пропущены, из белого убрано {2}.");

        Add(t, "batch.black.remove.done",
            "批量解除拉黑：解除 {0} 人，不在黑名单 {1} 人跳过。",
            "Removed from the blacklist: {0}, not on the list {1} skipped.",
            "一括ブロック解除：{0} 人を解除、未登録 {1} 人はスキップ。",
            "일괄 차단 해제: {0}명 해제, 목록에 없던 {1}명은 건너뜀.",
            "Убрано из чёрного списка: {0}, не было в списке {1} — пропущены.");

        // ── 一键清空（面板与 LethalConfig 共用）────────────────────────────
        Add(t, "clear.button.white",
            "一键清空白名单", "Clear all", "全クリア", "화이트리스트 비우기", "Очистить");

        Add(t, "clear.button.black",
            "一键清空黑名单", "Clear all", "全クリア", "블랙리스트 비우기", "Очистить");

        Add(t, "clear.button.white.pending",
            "确认清空？{0}s", "Confirm? {0}s", "確定？{0}s", "확인? {0}s", "Точно? {0}s");

        Add(t, "clear.button.black.pending",
            "确认清空？{0}s", "Confirm? {0}s", "確定？{0}s", "확인? {0}s", "Точно? {0}s");

        Add(t, "clear.confirm.title",
            "清空名单", "Clear list", "名簿をクリア", "명단 비우기", "Очистка списка");

        Add(t, "clear.confirm.white",
            "白名单还没被清空。{0} 秒内再点一次「一键清空白名单」才真的清空，超时自动取消。\n清空前会自动把 whitelist.txt 备份成带时间戳的 .bak。",
            "The whitelist has not been cleared yet. Click “Clear whitelist” again within {0} seconds to really clear it; after that it cancels itself.\nwhitelist.txt is backed up to a timestamped .bak first.",
            "ホワイトリストはまだクリアされていません。{0} 秒以内にもう一度「ホワイトリストを一括クリア」を押すと実際にクリアします。\nクリア前に whitelist.txt をタイムスタンプ付きの .bak にバックアップします。",
            "화이트리스트는 아직 비워지지 않았습니다. {0}초 안에 '화이트리스트 비우기'를 다시 누르면 실제로 비웁니다.\n비우기 전에 whitelist.txt를 타임스탬프가 붙은 .bak으로 백업합니다.",
            "Белый список пока не очищен. Нажмите «Очистить белый список» ещё раз в течение {0} секунд — тогда он очистится.\nПеред этим whitelist.txt копируется в .bak с отметкой времени.");

        Add(t, "clear.confirm.black",
            "黑名单还没被清空。{0} 秒内再点一次「一键清空黑名单」才真的清空，超时自动取消。\n清空前会自动把 blacklist.txt 备份成带时间戳的 .bak。",
            "The blacklist has not been cleared yet. Click “Clear blacklist” again within {0} seconds to really clear it; after that it cancels itself.\nblacklist.txt is backed up to a timestamped .bak first.",
            "ブラックリストはまだクリアされていません。{0} 秒以内にもう一度「ブラックリストを一括クリア」を押すと実際にクリアします。\nクリア前に blacklist.txt をタイムスタンプ付きの .bak にバックアップします。",
            "블랙리스트는 아직 비워지지 않았습니다. {0}초 안에 '블랙리스트 비우기'를 다시 누르면 실제로 비웁니다.\n비우기 전에 blacklist.txt를 타임스탬프가 붙은 .bak으로 백업합니다.",
            "Чёрный список пока не очищен. Нажмите «Очистить чёрный список» ещё раз в течение {0} секунд — тогда он очистится.\nПеред этим blacklist.txt копируется в .bak с отметкой времени.");

        Add(t, "clear.done.white",
            "白名单已清空：移除 {0} 人。备份文件：{1}",
            "Whitelist cleared: {0} entries removed. Backup: {1}",
            "ホワイトリストをクリアしました：{0} 人を削除。バックアップ：{1}",
            "화이트리스트를 비웠습니다: {0}명 제거. 백업: {1}",
            "Белый список очищен: удалено {0}. Копия: {1}");

        Add(t, "clear.done.black",
            "黑名单已清空：移除 {0} 人。备份文件：{1}",
            "Blacklist cleared: {0} entries removed. Backup: {1}",
            "ブラックリストをクリアしました：{0} 人を削除。バックアップ：{1}",
            "블랙리스트를 비웠습니다: {0}명 제거. 백업: {1}",
            "Чёрный список очищен: удалено {0}. Копия: {1}");

        Add(t, "clear.empty",
            "名单本来就是空的，没有备份、也没有写盘。",
            "The list was already empty — nothing to back up, nothing written.",
            "名簿はもともと空でした。バックアップも書き込みもしていません。",
            "명단이 이미 비어 있었습니다. 백업도 저장도 하지 않았습니다.",
            "Список и так был пуст — копия не нужна, файл не менялся.");

        Add(t, "clear.failed",
            "清空没做成：备份文件写不出来，名单保持原样（详情看日志）。",
            "Clear aborted: the backup could not be written, so the list stays untouched (see the log).",
            "クリアできませんでした：バックアップを作成できず、名簿はそのままです（詳細はログ）。",
            "비우지 못했습니다: 백업을 만들 수 없어 명단은 그대로입니다(자세한 내용은 로그).",
            "Очистка отменена: не удалось создать копию, список не изменён (подробности в логе).");

        Add(t, "clear.backup.none",
            "无（名单文件还没生成）",
            "none (the list file does not exist yet)",
            "なし（名簿ファイルがまだありません）",
            "없음(명단 파일이 아직 없음)",
            "нет (файл списка ещё не создан)");
    }
}
