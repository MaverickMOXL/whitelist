# whitelist

**简体中文** · [English](https://github.com/MaverickMOXL/whitelist/blob/main/README.en.md) · [日本語](https://github.com/MaverickMOXL/whitelist/blob/main/README.ja.md) · [한국어](https://github.com/MaverickMOXL/whitelist/blob/main/README.ko.md) · [Русский](https://github.com/MaverickMOXL/whitelist/blob/main/README.ru.md)

![release](https://img.shields.io/github/v/release/MaverickMOXL/whitelist?style=flat-square&label=release)
![version](https://img.shields.io/badge/version-1.0.0-4c8bf5?style=flat-square)
![languages](https://img.shields.io/badge/i18n-zh%20%7C%20en%20%7C%20ja%20%7C%20ko%20%7C%20ru-9b59b6?style=flat-square)
![bepinex](https://img.shields.io/badge/BepInEx-5.4.2305%2B-brightgreen?style=flat-square)
![license](https://img.shields.io/github/license/MaverickMOXL/whitelist?style=flat-square)

---

给 Lethal Company 房主用的名单制模组。判定依据是 **SteamID64**，不是昵称，也不是个人资料链接。
白名单决定谁能进你的房间，黑名单决定谁不能进，两者的拦截都发生在连接握手阶段：对方停在加载界面，房间都进不去。

界面、配置说明与拦截提示自带**简体中文 / English / 日本語 / 한국어 / Русский**五种语言，默认跟随系统语言，也可以随时手切。

[三步上手](#三步上手) · [功能总览](#功能总览) · [面板逐页说明](#面板逐页说明) · [配置项](#配置项) · [数据文件](#数据文件) · [常见问题](#常见问题) · [下载最新版](https://github.com/MaverickMOXL/whitelist/releases/latest) · [项目地址](https://github.com/MaverickMOXL/whitelist)

## 目录

| 章节 | 内容 |
| --- | --- |
| [为什么按 SteamID 认人](#为什么按-steamid-认人) | 昵称会变，账号不会变 |
| [三步上手](#三步上手) | 从装好模组到成功拦人 |
| [功能总览](#功能总览) | 一眼看清有哪些能力，各自在哪个入口 |
| [面板逐页说明](#面板逐页说明) | 五个标签页、多选批量、状态行 |
| [黑名单与拉黑原因](#黑名单与拉黑原因) | 拉黑、改原因、解除拉黑 |
| [拦截机制](#拦截机制) | 在哪一步拒绝、提示文案怎么写 |
| [一键清空与备份](#一键清空与备份) | 清空为什么要点两次 |
| [多语言](#多语言) | 五种语言会影响到哪些地方 |
| [配置项](#配置项) | 全部开关、默认值、作用 |
| [数据文件](#数据文件) | 三个 txt 的格式与手写方式 |
| [数据与隐私](#数据与隐私) | 名单与记录的存储、清理方式及合规提示 |
| [安装](#安装) | 依赖与软依赖 |
| [兼容性与排查](#兼容性与排查) | 谁需要装、误拦了怎么办 |
| [常见问题](#常见问题) | 大概率会遇到的疑问 |
| [AI 使用声明](#ai-使用声明) | 生成式 AI 的使用范围 |

## 为什么按 SteamID 认人

公开房间开久了总会碰上两类人：一类改个昵称就冒充熟人回来，一类纯路人乱入。游戏自带的邀请只能靠肉眼看名字，而名字随时能改，重名也不稀奇。

whitelist 换了个判定依据：**SteamID64**。17 位数字，一个账号一个，改昵称、换头像、换个人链接都不会变。

| 会变的东西 | 不会变的东西 |
| --- | --- |
| 昵称、头像、个人资料链接、冒充熟人的名字 | 17 位 SteamID（`7656119...`） |

于是有三种情况的结果都写死了：

- 朋友改名、换头像之后照样进得来，因为名单认的是账号；
- 陌生人把名字改成你朋友的样子，一样进不来；
- 被你拉黑的人换个昵称回来，照样被挡在门外，而且这次连理由都替你写好了。

## 三步上手

1. **装好模组，开一局自己的房间。**
2. **按快捷键打开面板**（默认未绑定，需要自己设），「房间内玩家」页会列出所有进来的人。
3. **点「加入白名单」**，这个人的 SteamID 就写进 `whitelist.txt`。此后只认名单。

> **先看这一句**
> 白名单为空、拦截开关又是默认开启时，**谁都进不来**。开房之前先把自己人或朋友登记进去。

不想要的人，同一行还有个「拉黑」按钮，点两下确认，SteamID 就进了 `blacklist.txt`。以后不管你开什么房、他改什么名字，连接都会在握手阶段被拒。
想顺手写点备注（比如「开局抢东西」），先在「房间内玩家」页顶部的「拉黑原因（可选）」输入框里敲几个字，拉黑时会一起存下来，拒绝理由里也会带给他看。

## 功能总览

| 能力 | 入口 | 说明 |
| --- | --- | --- |
| 按 SteamID 放行 / 拒绝 | 全部逻辑 | 判定只看 SteamID64；手写名单时填 17 位 SteamID64 或 9 位 SteamID32 都能自动换算 |
| 自动记录进房玩家 | 自动 | 玩家进房后写进 `playerlist.txt`，同一 SteamID 只保留一条，首次时间不刷新 |
| 记录改名痕迹 | 自动 | 昵称变了就更新当前名，旧名追加进备注（`note, formerly known as: XXX`） |
| 名单面板 | 快捷键呼出 | 五个标签页，深色风格，分辨率自适应 |
| 行内单人操作 | 房间内玩家 / Steam 好友 / 已记录玩家 / 黑名单 | 加入白名单、移出白名单、拉黑、解除拉黑，都在行内点 |
| **多选批量处理** | 三个玩家列表 | 每行左侧勾选框，顶部「全选 / 取消全选」和「已选 N 人」，工具条一次写入一批 |
| **读取 Steam 好友** | Steam 好友页 | 只在你点按钮时读取，读的是当前登录账号的好友，好友之外的人不出现 |
| 拉黑并留原因 | 房间内玩家 / 黑名单页 | 原因最多 60 字，会接在拒绝提示后面告诉对方 |
| 手动请出房间 | 房间内玩家 | 点两次确认才踢，和名单拦截是两回事 |
| 自定义拦截提示 | 设置页 / LethalConfig / cfg | 白名单、黑名单各一条，最多 120 字 |
| **临时暂停拦截** | 面板顶部勾选框 | 勾上后谁都不拦，名单与记录照旧，适合先放人进来登记 |
| **一键清空名单** | LethalConfig / 面板 | 点两次才执行，倒计时 10 秒，清空前自动备份 `.bak` |
| 五语言界面 | 设置页 / 配置 | 简体中文、English、日本語、한국어、Русский，改完立即生效 |
| 名单巡检 | 自动 | 有人本该被拦却进了房，房主屏幕会提示一次，只在日志和屏幕上说，不自动赶人 |

## 面板逐页说明

按快捷键呼出。打开面板时会自动解锁鼠标、暂停本机玩家的视角与移动输入，关掉立刻恢复。

| 标签页 | 你能做的事 |
| --- | --- |
| **房间内玩家** | 看当前房间里所有人，标出「房主」「你」「白名单 / 黑名单 / 名单外」，看 SteamID，单人加入或移出白名单，手动请出房间，直接拉黑；顶部有「拉黑原因（可选）」输入框 |
| **Steam 好友** | 点按钮读取当前 Steam 账号的好友，每行可单独加入白名单或拉黑；要整批就勾选多行，再用工具条批量写入 |
| **已记录玩家** | 翻 `playerlist.txt` 里的所有历史玩家，按昵称或 SteamID 搜索，批量加入白名单，也可以直接拉黑或解除拉黑 |
| **黑名单** | 看所有被拉黑的人、拉黑时间与原因，随时改原因并保存，随时解除拉黑 |
| **设置** | 记录玩家、启用白名单、启用黑名单、暂停拦截这些开关都搬进来了，按钮上写着「启用 / 禁用」，点一下立即生效；两条拦截提示也能在这里直接编辑 |

### 多选与批量

三个玩家列表（Steam 好友、已记录玩家、黑名单）都支持多选：

- 每行最左边是勾选框，勾几行就是几个人；
- 顶部一行有「全选 / 取消全选」和「已选 N 人」计数；
- 右侧按当前页给出对应的批量按钮：批量加入白名单、批量移出白名单、批量加入黑名单、批量解除拉黑；
- 批量执行只写一次文件，做完会报新增几人、移除几人、跳过几人。已经在名单里的人会被跳过，不计入新增。

### 房间内玩家页的三个标记

这一页不做任何过滤：活着的人、已经死亡的人、以及游戏自带列表里看不到的人，都会照常列出。SteamID 后面会跟小字，说明他在游戏里为什么看不到：

| 标记 | 含义 |
| --- | --- |
| `游戏内列表不显示` | 游戏自带玩家列表里没有这个人，但面板读到了他。原版列表按「玩家是否处于受控状态」决定显不显示，被屏蔽或被隐藏的玩家容易落进这一类 |
| `名字被隐藏` | 他在游戏里看不到名字，可能是空名、整串问号星号这类遮蔽字符，或者头顶名牌被压成了透明 |
| `已死亡` | 只是状态提示，不影响操作，人也不会从列表里消失 |

三个标记可以同时出现。没有标记的人，就是游戏里能正常看到的那一类。

### 面板顶部与底部

顶部有两个数字（白名单几人、黑名单几人）和一个**「暂停名单拦截」**勾选框。勾上之后，白名单之外的玩家不再被拦，黑名单玩家也不再被拒，但名单照旧保留、记录照常写入；取消勾选后，下一个进房的人重新按名单判定。适合先开房让朋友进来登记、再正式拦截的场景，不用切 LethalConfig，也不用重启游戏。

底部两行固定：

- **第一行「提示状态」**：拉黑成功、加入或移出白名单、批量结果、踢出结果、暂停拦截等反馈都在这行，长提示自动换行。
- **第二行**：`playerlist.txt` 记录数、`whitelist.txt` 人数、`blacklist.txt` 人数，以及一个「打开模组目录」按钮，直接跳到数据文件所在文件夹。

## 黑名单与拉黑原因

黑名单和白名单是一对镜像，用法不太一样：白名单是邀请制，黑名单是黑历史。

| 场景 | 做法 | 结果 |
| --- | --- | --- |
| 房间里有闹事的 | 「房间内玩家」→ 点「拉黑」→ 再点「确认拉黑」 | SteamID 与原因写进 `blacklist.txt`，他下次连接直接被拒；此刻他还在房里，可按需手动踢出 |
| 翻记录想起某人不地道 | 「已记录玩家」→ 点「加入黑名单」 | 不用等他在场，先记上，下次进不了房 |
| 手滑拉黑了熟人 | 「黑名单」→ 点「解除拉黑」 | 名单移除，恢复正常进房 |
| 想补充或修改原因 | 「黑名单」→ 改原因框 → 点「保存备注」 | 备注立即落盘 |

几个要点：

- **黑名单优先于白名单。** 同一个人两边都有时按黑名单处理，拉黑那一刻模组也会顺手把他从白名单摘掉。
- **改名、换头像、换链接都绕不过去。** 判定只看 SteamID。
- **原因会接在拒绝提示后面。** 对方先看到你配置的黑名单拦截提示，再看到你写的原因。不想让人看到原因就留空。
- **原因上限 60 字**，换行符和竖线 `|` 会被清洗掉，不会把文件格式写坏。
- **黑名单拦截可以单独关闭**（`启用黑名单 / EnforceBlacklist`）。关掉后名单还在，只是不生效，适合临时放行所有人。

## 拦截机制

拦截只发生在一个地方：**连接握手阶段**。房主收到连接请求时，模组看一眼 Netcode 的审批结果，黑名单玩家的连接被拒，不在白名单里的玩家同样被拒。对方的体验是停在加载界面进不去，而不是进去了又被赶出来。

| 情况 | 对方会看到什么 | 靠哪个开关生效 |
| --- | --- | --- |
| 在黑名单里 | 连接被拒，显示黑名单拦截提示，后面跟上拉黑原因 | `启用黑名单 / EnforceBlacklist` |
| 不在白名单里 | 连接被拒，显示白名单拦截提示 | `启用白名单 / EnforceWhitelist` |
| 房主端读不到他的 SteamID | 连接被拒，提示他让房主看日志 | `认不出身份也拒绝 / RejectUnidentified` |

**两条提示都能自己写。** 默认都是「你不是该玩家的好友 / You are not a friend of this player」，中英双写，哪种语言的玩家都读得懂。

- **改法一**：面板「设置」页 →「3. 拦截提示」，两个输入框直接编辑，回车或点别处即保存。
- **改法二**：装了 LethalConfig 就在它的界面里改，没装就改 cfg 里的 `WhitelistRejectMessage` / `BlacklistRejectMessage`。
- 留空即用默认那句；写太长会被截断（上限 120 字），保证塞得进游戏的拒绝理由字段。
- 两条刻意分开：白名单可以写得客气点，黑名单可以写得直白点，互不影响。

补充两点：

- **模组不会自动踢人。** 房间里的巡检只负责观察，万一有人本该被拦却出现在房里（说明握手阶段没认出他），房主屏幕上会弹一条「名单巡检」提示、日志留一条记录，方便排查。真正赶人是面板上的「踢出」，那是房主自己的手动操作，点两下确认。
- 想临时放行某人：把他的 SteamID 加进 `whitelist.txt`，或者临时关掉对应开关。

## 一键清空与备份

白名单、黑名单都能一键清空，规则三条：

| 要点 | 说明 |
| --- | --- |
| 二次确认 | 第一次点击只是进入待确认态，按钮上开始倒计时「确认清空？10s」，倒计时内再点一次才真正执行，超时自动取消 |
| 自动备份 | 清空之前先把名单文件复制成带时间戳的 `.bak`，放在原文件旁边；同一秒重复操作会追加 `-1`、`-2`，不覆盖旧备份 |
| 失败即中止 | 备份没写成功就完全不改名单，宁可留着原样，也不留一份救不回来的空白名单 |

入口两处：面板里「已记录玩家」页右上角清空白名单、「黑名单」页右上角清空黑名单；装了 LethalConfig 时，同一分组里也有两个同名按钮。清空完成后会报清掉几人和备份文件名（形如 `whitelist.20261225-213045.bak`），想恢复就把那个 `.bak` 改回原文件名。

> 名单本来就是空的时候点清空，只会得到一句「本来就是空的」，不会生成多余备份。

## 多语言

面板、设置页、操作反馈、拦截提示的默认文案、配置项说明、日志都会跟着当前语言走。

| 语言选项 | 显示 |
| --- | --- |
| `Auto`（默认） | 跟随游戏 / 系统语言；认出中文、英语、日语、韩语、俄语就用对应语言，认不出来时用英语 |
| `简体中文` | 中文 |
| `English` | 英文 |
| `日本語` | 日文 |
| `한국어` | 韩文 |
| `Русский` | 俄文 |

怎么换：面板「设置」页、LethalConfig、或 cfg 文件（`0. 语言 / Language`）。改完立即生效，面板下一次重绘就换语言，不用重启游戏。

几个边界说明：

- 配置项的**显示名**（比如 `启用白名单 / EnforceWhitelist`）保持中英双写。那是配置文件里的键名，改名会让老配置失效，所以故意不随语言变；**说明文字**会跟着语言变。
- 拦截提示的默认值、名单文件开头的注释行按当前语言写。已经写进文件的老记录不会被改写，换语言只是新写入的内容用新语言。
- 记录时间**不跟语言走**：不管界面是哪种语言，写进文件的都是同一种格式 `2026.12.27.20.49.10`（年.月.日.时.分.秒），取的是跑游戏这台机器的当地时间，不是 UTC。
- 语言只影响你自己的客户端显示。拦截提示发给对方的是**你这台机器**配置的那句，对方看到的永远是你这边的语言设置。
- 字体按「中文 → 日文 → 韩文 → 西文」的顺序自动挑系统字体链，切到日文、韩文、俄文不会出现豆腐块。极少数精简版系统一个中日韩字体都没有，面板文字会显示成方框，装一个微软雅黑或 Noto Sans CJK 即可。

## 配置项

| 分组 | 配置项 | 默认值 | 说明 |
| --- | --- | --- | --- |
| 语言 | **语言 / Language** | `Auto` | 界面语言：`Auto` / `简体中文` / `English` / `日本語` / `한국어` / `Русский`，改完立即生效 |
| 基础 | 记录玩家 / RecordPlayers | `true` | 是否把进房玩家写进 `playerlist.txt` |
| 基础 | 启用白名单 / EnforceWhitelist | `true` | 是否只允许白名单玩家进入房间 |
| 基础 | 启用黑名单 / EnforceBlacklist | `true` | 是否拒绝黑名单玩家的连接 |
| 基础 | **暂停名单拦截 / PauseIntercept** | `false` | 临时关闭名单拦截，名单保留、记录照常 |
| 基础 | 记录房主自己 / RecordHost | `false` | 是否把房主本人也写进 `playerlist.txt` |
| 基础 | 名单提示 / NotifyOnKick | `true` | 有人本该被拦却进了房时，是否在房主屏幕弹提示 |
| 基础 | 白名单拦截提示 / WhitelistRejectMessage | `你不是该玩家的好友 / You are not a friend of this player` | 白名单之外的玩家被拦时显示的文案，留空用默认值，最长 120 字 |
| 基础 | 黑名单拦截提示 / BlacklistRejectMessage | `你不是该玩家的好友 / You are not a friend of this player` | 黑名单玩家被拦时显示的文案，拉黑原因会接在后面 |
| 高级 | 认不出身份也拒绝 / RejectUnidentified | `true` | 连接阶段读不到对方 SteamID 时是否照样拒绝 |
| 高级 | 备用呼出键 / FallbackPanelKey | 未绑定 | 仅在未安装 InputUtils 时生效的备用热键 |

三个入口改的是同一份数据：面板「设置」页适合游戏里快速切，LethalConfig 适合习惯图形界面的人，cfg 文件适合没装 LethalConfig 的情况。

## 数据文件

三个文件都放在**插件 DLL 所在目录**（通常是 `BepInEx/plugins/BiliBiliMOXL-whitelist/`），纯文本、UTF-8，记事本可以直接编辑。

### `playerlist.txt`（自动生成）

```
# 玩家名 | steamid | 记录时间（本机当地时间，年.月.日.时.分.秒） | 备注
牢莫 | 76561198000000001 | 2026.12.16.23.10.00 | 
小明 | 76561198000000002 | 2026.12.16.23.11.00 | note, formerly known as: 旧名
Alan | 76561198000000003 | 2026.12.27.20.49.10 | note, source: steam_friend
```

| 行为 | 说明 |
| --- | --- |
| 去重 | 同一 SteamID 只留一条 |
| 改名留痕 | 昵称变化时更新当前昵称，旧名追加进备注 |
| 记录时间 | 只保留第一次见面的时间，方便回头想「这人是哪局认识的」 |
| 房主自己 | 默认不记录，可在配置里打开 |
| 名单同步 | 从 Steam 好友页或面板把人加入白名单 / 黑名单时，同时补一条玩家记录，来源写进备注（`source: steam_friend` / `source: manual`）；已存在的玩家只刷新昵称，首次记录时间不动 |
| 移出白名单 | 主动把人移出白名单时，该玩家的记录一并删除 |
| 手动内容 | 以 `#` 开头的注释行、写坏的行都会原样保留，不会被抹掉 |

### `whitelist.txt`（面板维护，也可手写）

```
# steamid | 昵称（昵称仅用于查看，不参与判定）
76561198000000001 | 牢莫
76561198000000002 | 小明
```

### `blacklist.txt`（面板维护，也可手写）

```
# steamid | 昵称 | 拉黑时间 | 原因
76561198000000009 | 捣乱的 | 2026.12.17.00.20.00 | 开局抢东西
76561198000000010 | 路人甲 | 2026.12.17.00.22.00 | 
```

后三列都可以省略，只写一个 SteamID 也算有效拉黑。想临时放一个人进来，把 SteamID 追加进 `whitelist.txt`；想临时拉黑某人，追加进 `blacklist.txt`。删掉那一行就是取消。

## 数据与隐私

**数据存储在本机**：白名单、黑名单与玩家记录全部以纯文本形式保存于模组 DLL 所在的插件目录（通常为 `BepInEx/plugins/BiliBiliMOXL-whitelist/`），玩家可自行查看与编辑。其中 `playerlist.txt` 记录的是进房玩家的 SteamID64、首次进入时间与昵称，同一 SteamID 仅保留一条记录。

**不上传任何数据**：本模组全程离线运行，不会联网，不会将名单或玩家信息发送至任何服务器，也不发送遥测 / 诊断类数据；所有判定逻辑均在本地完成。

**可随时清除**：直接删除上述三个 `.txt` 即可清空全部记录；若需清空黑名单，系统会先将当前黑名单自动备份为带时间戳的 `.bak` 文件后再进行操作。

**对房主透明**：面板上会实时显示当前记录的条目数量，便于房主核对名单状态。

**适用法规提示**：SteamID64 结合昵称属于个人信息范畴，本模组仅作本地存储用于房间准入判定，不作任何其他用途。如需进一步合规保障，建议在公开房间中提前告知访客名单机制的存在。

## 安装

1.

1. 用 r2modman / Gale / Thunderstore Mod Manager 安装，或手动解压到 `BepInEx/plugins/`。
2. **必需依赖**：[BepInEx 5.4.2305+](https://thunderstore.io/c/lethal-company/p/BepInEx/BepInExPack/)。
3. **可选依赖**：`LethalCompany_InputUtils`（提供按键绑定界面）、`LethalConfig`（提供图形化配置）。

两个可选依赖都是软依赖，不装也能用：没有 InputUtils 时面板改用配置里的备用键，没有 LethalConfig 时改 cfg 文件。语言相关字体由系统提供，Windows 自带的微软雅黑与日韩西文字体足够覆盖五种语言，不需要额外文件。

## 兼容性与排查

- **谁的客户端需要装**：只有房主需要。客户端不装照样会被拦，只是他自己看不到面板。
- **只影响你开的房**：你不当房主时，模组不会干涉别人的房间。
- **朋友完全进不来**：先看 BepInEx 日志里有没有「认不出对方身份」之类的记录。确实是认不出身份导致的误拦，就把 `认不出身份也拒绝 / RejectUnidentified` 关掉，代价是这类人以后能直接进房。
- **黑名单误伤**：在「黑名单」页点「解除拉黑」，不必等游戏重启；也可以直接删掉 `blacklist.txt` 里那一行。
- **隐私**：判定全程本地执行，不联网、不上传任何玩家信息。

## 常见问题

**Q：白名单是空的，朋友进不来？**
A：`启用白名单` 默认开着，空名单就是谁都不许进。先用面板把自己或朋友加进去。

**Q：朋友改名之后进不来了？**
A：不会。判定只看 SteamID。如果他换了账号，那就是另一个人了，需要重新登记。

**Q：拉黑之后对方还能进我的房吗？**
A：进不来。他点进你的房间时会在握手阶段被拒，理由里带着你写的原因（如果写了），人停在加载界面。如果拉黑的那一刻他已经在房里，模组不会自动赶人，需要你手动点一次「踢出」。

**Q：面板按钮点不动、或者状态行没反应？**
A：面板只在进入房间后可用，主菜单里会提示「进入游戏后才能打开」。设置页的开关点一下应立即变色，状态行同时给出反馈；如果一直没反应，看 BepInEx 日志里有没有异常记录。

**Q：按快捷键没反应？**
A：装了 InputUtils 的话，按键要在「设置 → 按键绑定（Change keybinds）→ 白名单面板」里自己绑，默认故意不占键位。没装 InputUtils 则去配置里填 `备用呼出键`。

**Q：想给日本朋友看日文提示？**
A：可以。把界面语言切成 `日本語`，或者直接在拦截提示框里写中日双写文案。注意提示文案是你这台机器说了算。

**Q：切了语言，之前的名单文件会乱吗？**
A：不会。名单只按 SteamID 判定，与语言无关；注释行和备注标记不参与解析。

**Q：会把我自己或房主拦在门外吗？**
A：不会。模组永远跳过本机玩家，「拉黑」按钮也不会出现在你自己那一行。

**Q：清空白名单之后还能恢复吗？**
A：能。清空前会在原目录生成一份带时间戳的 `.bak`，把它改回 `whitelist.txt` 即可。

## AI 使用声明

本项目部分代码与文档在 **DeepSeek V4.1 Flash** 的辅助下完成，用途包括代码整理、注释补充与文档撰写。功能设计、实机验证与最终发布由作者（BiliBiliMOXL）负责。基于本项目二次开发时，请自行评估生成内容的适用性。

---

<details>
<summary><b>English</b>（点击展开 / click to expand）</summary>

## English

A roster mod for Lethal Company hosts. Identity is decided by **SteamID64** — not by nickname, and not by profile URL.
The whitelist decides who may enter your lobby, the blacklist decides who may not. Both checks happen at the connection handshake: the other side stays on the loading screen and never gets in.

The panel, configuration descriptions and reject messages ship in five languages — **简体中文 / English / 日本語 / 한국어 / Русский** — following the system language by default and switchable at any time.

[Quick start](#quick-start) · [Feature overview](#feature-overview) · [Panel tour](#panel-tour) · [Configuration](#configuration) · [Data files](#data-files) · [FAQ](#faq) · [Download latest](https://github.com/MaverickMOXL/whitelist/releases/latest)

## Contents

| Section | What it covers |
| --- | --- |
| [Why SteamID decides](#why-steamid-decides) | Nicknames change, accounts do not |
| [Quick start](#quick-start) | From installing the mod to successfully blocking someone |
| [Feature overview](#feature-overview) | Every capability at a glance, and which entry point it lives in |
| [Panel tour](#panel-tour) | Five tabs, multi-select batches, the status line |
| [Blacklist and reasons](#blacklist-and-reasons) | Blocking, editing a reason, unblocking |
| [How blocking works](#how-blocking-works) | At which step the connection is refused, and how to word the message |
| [Clear all and backup](#clear-all-and-backup) | Why clearing takes two clicks |
| [Languages](#languages) | What the five languages actually affect |
| [Configuration](#configuration) | Every switch, its default and what it does |
| [Data files](#data-files) | The format of the three txt files, and how to hand-edit them |
| [Data & Privacy](#data-and-privacy) | How the mod stores and protects player records locally |
| [Installation](#installation) | Dependencies and soft dependencies |
| [Compatibility and troubleshooting](#compatibility-and-troubleshooting) | Who needs to install it, and what to do about a false refusal |
| [FAQ](#faq) | The questions you will most likely run into |
| [AI usage statement](#ai-usage-statement) | Where generative AI was used |

## Why SteamID decides

A public lobby left open long enough always collects two kinds of people: the ones who change a nickname and come back posing as a friend, and random strangers who wander in. The game's own invite only lets you eyeball a name, and a name can be changed at any moment — duplicate names are not even rare.

whitelist uses a different basis: **SteamID64**. Seventeen digits, one per account. Renaming, swapping the avatar or changing the profile link never touches it.

| What changes | What does not change |
| --- | --- |
| Nickname, avatar, profile link, a name copied from someone you know | The 17-digit SteamID (`7656119...`) |

So all three cases are settled in advance:

- A friend who renames or swaps avatars still gets in, because a roster matches accounts;
- A stranger who renames themselves to look like your friend still does not get in;
- Someone you blocked who comes back under a new nickname is still kept out — and this time the reason is already written for them.

## Quick start

1. **Install the mod and host a lobby of your own.**
2. **Press the hotkey to open the panel** (unbound by default, so you set it yourself); the "Players in room" tab lists everyone who joined.
3. **Click "Add to whitelist"** and that person's SteamID is written into `whitelist.txt`. From then on only the roster counts.

> **Read this line first**
> With an empty whitelist and enforcement on by default, **nobody can get in**. Register yourself or your friends before you open the lobby.

For people you do not want, the same row has a "Block" button: two clicks to confirm and the SteamID goes into `blacklist.txt`. Whatever lobby you host later and whatever name they use, their connection is refused at the handshake.
If you want to leave a note (say "grabbed everything at the start"), type a few words into the "Block reason (optional)" box at the top of the "Players in room" tab; it is stored together with the block and shown to them as part of the refusal reason.

## Feature overview

| Capability | Entry point | Details |
| --- | --- | --- |
| Allow / refuse by SteamID | All logic | Only SteamID64 is checked; when hand-editing a roster, both the 17-digit SteamID64 and the 9-digit SteamID32 are accepted and converted automatically |
| Automatic player recording | Automatic | Players are written into `playerlist.txt` after joining; one entry per SteamID, and the first-seen time is never refreshed |
| Rename history | Automatic | When a nickname changes, the current name is updated and the old one is appended to the note (`note, formerly known as: XXX`) |
| Roster panel | Hotkey | Five tabs, dark theme, adapts to the resolution |
| Per-row single actions | Players in room / Steam friends / Recorded players / Blacklist | Add to whitelist, remove from whitelist, block, unblock — all from the row itself |
| **Multi-select batches** | Three player lists | A checkbox on the left of every row, "Select all / Clear selection" and "N selected" at the top, and one toolbar writes a whole batch |
| **Read Steam friends** | Steam friends tab | Read only when you press the button, and only for the account currently signed in; anyone who is not a friend never appears |
| Block with a reason | Players in room / Blacklist tab | The reason is up to 60 characters and is appended to the reject message so the other side sees it |
| Manual kick | Players in room | Two clicks to confirm; a separate matter from roster blocking |
| Custom reject messages | Settings tab / LethalConfig / cfg | One for the whitelist and one for the blacklist, up to 120 characters each |
| **Temporarily pause blocking** | Checkbox at the top of the panel | Nobody is stopped while it is checked; rosters and recording carry on as usual, which suits letting people in to register first |
| **Clear a roster in one click** | LethalConfig / panel | Two clicks, a 10-second countdown, and an automatic `.bak` backup before clearing |
| Five-language interface | Settings tab / config | 简体中文, English, 日本語, 한국어, Русский; takes effect immediately |
| Roster patrol | Automatic | If someone who should have been blocked is in the room, the host's screen shows one notice; it is only logged and displayed, nobody is kicked automatically |

## Panel tour

Open it with the hotkey. Opening the panel unlocks the cursor and suspends the local player's look and movement input; closing it restores both immediately.

| Tab | What you can do there |
| --- | --- |
| **Players in room** | See everyone currently in the room, tagged "Host", "You" or "whitelist / blacklist / not listed", check their SteamID, add one person to the whitelist or remove them from it, kick manually, block directly; the "Block reason (optional)" box sits at the top |
| **Steam friends** | Press the button to read the friends of the current Steam account; each row can be added to the whitelist or blocked on its own, or tick several rows and use the toolbar to write them all at once |
| **Recorded players** | Page through every player in `playerlist.txt`, search by nickname or SteamID, add them to the whitelist in batches, or block and unblock on the spot |
| **Blacklist** | See everyone blocked, along with the time and reason, edit a reason and save it at any moment, unblock at any moment |
| **Settings** | The switches for recording players, enforcing the whitelist, enforcing the blacklist and pausing blocking all live here, labelled "Enable / Disable" and applied with a single click; both reject messages can be edited right here too |

### Multi-select and batches

All three player lists (Steam friends, recorded players, blacklist) support multi-select:

- A checkbox at the far left of each row — tick a few rows and you have picked that many people;
- The top row holds "Select all / Clear selection" and an "N selected" counter;
- On the right, batch buttons matching the current tab: add to whitelist, remove from whitelist, add to blacklist, unblock;
- A batch writes the file once, then reports how many were added, removed and skipped. Anyone already on the roster is skipped and not counted as added.

### The three markers on the Players in room tab

This tab applies no filtering at all: the living, the dead, and people the game's own list cannot show are all listed as usual. Small text after the SteamID explains why someone is invisible in-game:

| Marker | Meaning |
| --- | --- |
| `hidden in the in-game list` | The game's own player list does not show this person, but the panel read them. The vanilla list decides visibility by whether the player is in a controlled state, so masked or hidden players tend to land here |
| `name hidden` | They show no name in-game: an empty name, a string of question marks or asterisks, or a nameplate flattened to transparent |
| `dead` | A status hint only; it affects no action, and the person does not disappear from the list |

All three markers can appear at once. Someone with no marker is the ordinary case the game shows normally.

### Top and bottom of the panel

The top holds two counters (whitelist size, blacklist size) and a **"Pause roster blocking"** checkbox. Once checked, players outside the whitelist are no longer stopped and blacklisted players are no longer refused, yet the rosters stay intact and recording continues as usual; uncheck it and the next person to join is judged against the roster again. It is meant for opening the lobby so friends can come in and register before real enforcement starts — no LethalConfig to open, no restart.

Two fixed lines sit at the bottom:

- **The first line, "status"**: feedback such as a successful block, adding to or removing from the whitelist, batch results, kick results and the pause state all appear here, and long messages wrap.
- **The second line**: the number of entries in `playerlist.txt`, the sizes of `whitelist.txt` and `blacklist.txt`, and an "Open mod folder" button that jumps straight to the folder holding the data files.

## Blacklist and reasons

The blacklist mirrors the whitelist, but it is used differently: the whitelist is an invitation, the blacklist is a memory of trouble.

| Situation | What to do | Result |
| --- | --- | --- |
| Someone is causing trouble in the room | "Players in room" → click "Block" → click "Confirm block" | The SteamID and reason are written into `blacklist.txt` and their next connection is refused outright; they are still in the room right now, so kick them manually if you want |
| Going through your history, you remember someone | "Recorded players" → click "Add to blacklist" | No need to wait for them to show up: the entry is recorded and they cannot get in next time |
| You blocked a friend by accident | "Blacklist" → click "Unblock" | The entry is removed and they can join again |
| You want to add to or change a reason | "Blacklist" → edit the reason field → click "Save note" | The note is written to disk immediately |

A few points that matter:

- **The blacklist outranks the whitelist.** If someone is on both, the blacklist decides, and at the moment of blocking the mod also removes them from the whitelist.
- **Renaming, a new avatar or a new link gets around nothing.** Only the SteamID is checked.
- **The reason follows the reject message.** The other side first sees the blacklist reject message you configured, then the reason you wrote. Leave the field empty if you do not want it shown.
- **The reason is capped at 60 characters**, and line breaks plus the `|` character are stripped so the file format cannot be broken.
- **Blacklist enforcement can be turned off on its own** (`启用黑名单 / EnforceBlacklist`). The roster stays, it just stops taking effect, which is a quick way to let everyone in for a while.

## How blocking works

Blocking happens in exactly one place: **the connection handshake**. When the host receives a connection request, the mod looks at Netcode's approval result; a blacklisted player's connection is refused, and a player who is not on the whitelist is refused just the same. The other side's experience is being stuck on the loading screen rather than getting in and then being thrown out.

| Situation | What the other side sees | Which switch applies |
| --- | --- | --- |
| On the blacklist | Connection refused, the blacklist reject message is shown, followed by the block reason | `启用黑名单 / EnforceBlacklist` |
| Not on the whitelist | Connection refused, the whitelist reject message is shown | `启用白名单 / EnforceWhitelist` |
| The host cannot read their SteamID | Connection refused, with a hint to ask the host to check the log | `认不出身份也拒绝 / RejectUnidentified` |

**Both messages are yours to write.** By default each reads 「你不是该玩家的好友 / You are not a friend of this player」, written in both Chinese and English so a player of either language understands it.

- **Way one**: the panel's "Settings" tab → "3. Reject messages", two fields edited directly; press Enter or click elsewhere to save.
- **Way two**: edit them in LethalConfig's interface if it is installed, otherwise edit `WhitelistRejectMessage` / `BlacklistRejectMessage` in the cfg file.
- An empty field means the default line; text that is too long is truncated (120 characters at most) so it still fits the game's refusal reason field.
- The two are deliberately separate: you can be polite in the whitelist message and blunt in the blacklist one, and neither affects the other.

Two more clarifications:

- **The mod never kicks anyone automatically.** The patrol inside the room only observes: if someone who should have been blocked turns up in the room (which means the handshake failed to identify them), the host's screen shows a "roster patrol" notice and a line goes into the log, which helps with diagnosis. Actually removing someone is the "Kick" button on the panel, a manual host action confirmed with two clicks.
- To let someone in temporarily, add their SteamID to `whitelist.txt`, or switch the relevant enforcement off for a while.

## Clear all and backup

Both the whitelist and the blacklist can be cleared in one click, under three rules:

| Point | Description |
| --- | --- |
| Two-step confirmation | The first click only arms the button, which starts counting down "Clear roster? 10s"; a second click within the countdown really clears it, and once the time is up everything cancels itself |
| Automatic backup | Before clearing, the roster file is copied to a timestamped `.bak` beside the original; a repeat within the same second appends `-1`, `-2` instead of overwriting the old backup |
| Abort on failure | If the backup cannot be written, the roster is not touched at all: better to leave it as it was than to end up with an empty roster that cannot be restored |

There are two entry points: the top-right corner of the "Recorded players" tab clears the whitelist, the top-right corner of the "Blacklist" tab clears the blacklist; with LethalConfig installed there are two buttons of the same names in the matching group. When it finishes, the panel reports how many entries were removed and the name of the backup file (of the form `whitelist.20261225-213045.bak`); to restore, rename that `.bak` back to the original name.

> Clicking clear on a roster that is already empty only answers "it was already empty" and creates no pointless backup.

## Languages

The panel, the settings tab, action feedback, the default reject messages, configuration descriptions and the log all follow the current language.

| Language option | What is shown |
| --- | --- |
| `Auto` (default) | Follows the game / system language; Chinese, English, Japanese, Korean and Russian are recognised and used, and anything else falls back to English |
| `简体中文` | Chinese |
| `English` | English |
| `日本語` | Japanese |
| `한국어` | Korean |
| `Русский` | Russian |

How to switch: the panel's "Settings" tab, LethalConfig, or the cfg file (`0. 语言 / Language`). It takes effect immediately — the panel changes language on its next redraw, with no game restart.

A few edge cases worth knowing:

- The **display names** of configuration entries (such as `启用白名单 / EnforceWhitelist`) stay bilingual. They are the key names in the configuration file, and renaming them would invalidate older configs, so they deliberately do not follow the language; the **descriptions** do.
- The default reject messages and the comment line at the top of the roster files are written in the current language. Entries already written into a file are never rewritten: switching the language only affects what gets written next.
- The **recorded time does not follow the language**: whatever the interface language, the same format `2026.12.27.20.49.10` (year.month.day.hour.minute.second) is written to the file, and it is the local time of the machine running the game, not UTC.
- The language only affects your own client's display. What the other side receives is the message configured **on your machine**, so they always see your language setting.
- Fonts are picked automatically along a "Chinese → Japanese → Korean → Latin" chain of system fonts, so switching to Japanese, Korean or Russian produces no tofu boxes. A very few trimmed-down systems ship without a single CJK font, in which case panel text shows as boxes; installing Microsoft YaHei or Noto Sans CJK fixes it.

## Configuration

| Group | Entry | Default | Description |
| --- | --- | --- | --- |
| Language | **语言 / Language** | `Auto` | Interface language: `Auto` / `简体中文` / `English` / `日本語` / `한국어` / `Русский`, applied immediately |
| Basics | 记录玩家 / RecordPlayers | `true` | Whether players who join are written into `playerlist.txt` |
| Basics | 启用白名单 / EnforceWhitelist | `true` | Whether only whitelisted players may enter the lobby |
| Basics | 启用黑名单 / EnforceBlacklist | `true` | Whether blacklisted players' connections are refused |
| Basics | **暂停名单拦截 / PauseIntercept** | `false` | Temporarily disables roster blocking; rosters are kept and recording carries on |
| Basics | 记录房主自己 / RecordHost | `false` | Whether the host themselves is also written into `playerlist.txt` |
| Basics | 名单提示 / NotifyOnKick | `true` | Whether the host's screen shows a notice when someone who should have been blocked gets in |
| Basics | 白名单拦截提示 / WhitelistRejectMessage | `你不是该玩家的好友 / You are not a friend of this player` | Text shown to a player outside the whitelist when refused; empty means the default, 120 characters at most |
| Basics | 黑名单拦截提示 / BlacklistRejectMessage | `你不是该玩家的好友 / You are not a friend of this player` | Text shown to a blacklisted player when refused; the block reason follows it |
| Advanced | 认不出身份也拒绝 / RejectUnidentified | `true` | Whether to refuse even when the other side's SteamID cannot be read at connect time |
| Advanced | 备用呼出键 / FallbackPanelKey | Not bound | A fallback hotkey that only applies without InputUtils |

All three entry points change the same data: the panel's "Settings" tab is handy for quick changes in-game, LethalConfig suits people who prefer a graphical interface, and the cfg file covers setups without LethalConfig.

## Data files

All three files live in **the folder holding the plugin DLL** (usually `BepInEx/plugins/BiliBiliMOXL-whitelist/`). Plain text, UTF-8, editable straight from Notepad.

### `playerlist.txt` (created automatically)

```
# player name | steamid | recorded time (local machine time, year.month.day.hour.minute.second) | note
Mo | 76561198000000001 | 2026.12.16.23.10.00 | 
Ming | 76561198000000002 | 2026.12.16.23.11.00 | note, formerly known as: OldName
Alan | 76561198000000003 | 2026.12.27.20.49.10 | note, source: steam_friend
```

| Behaviour | Description |
| --- | --- |
| Deduplication | One entry per SteamID |
| Rename history | When a nickname changes the current name is updated and the old one is appended to the note |
| Recorded time | Only the time of the first meeting is kept, which helps you recall "which run did I meet this one in" |
| The host | Not recorded by default; can be enabled in the configuration |
| Roster sync | When someone is added to the whitelist or blacklist from the Steam friends tab or the panel, a player entry is added at the same time with the source written into the note (`source: steam_friend` / `source: manual`); for an existing player only the nickname is refreshed, the first-recorded time stays put |
| Removing from the whitelist | When someone is deliberately removed from the whitelist, their player entry is deleted as well |
| Manual content | Comment lines starting with `#` and malformed lines are preserved exactly as written and never wiped |

### `whitelist.txt` (maintained by the panel, hand-editing allowed)

```
# steamid | nickname (the nickname is for reading only and plays no part in matching)
76561198000000001 | Mo
76561198000000002 | Ming
```

### `blacklist.txt` (maintained by the panel, hand-editing allowed)

```
# steamid | nickname | block time | reason
76561198000000009 | Troublemaker | 2026.12.17.00.20.00 | grabbed everything at the start
76561198000000010 | RandomGuy | 2026.12.17.00.22.00 | 
```

The last three columns can be omitted entirely: a SteamID alone is a valid block. To let one person in temporarily, append their SteamID to `whitelist.txt`; to block someone temporarily, append theirs to `blacklist.txt`. Deleting the line cancels it.

## Data & Privacy

This section explains how the whitelist mod handles player lists and entry records. All details are fully visible to the room host and each player; there is no silent background collection of any kind.

**Data stored locally**: the whitelist (`whitelist.txt`), blacklist (`blacklist.txt`) and player record file (`playerlist.txt`) are all plain-text files saved in the mod's DLL directory, typically `BepInEx/plugins/BiliBiliMOXL-whitelist/`; they can be opened and edited with Notepad or any text editor. The `playerlist.txt` tracks every player who has entered a room, recording their SteamID64, first-entry time, and current nickname, keeping only one record per SteamID — when a nickname changes it is updated while the old name is appended to notes for traceability.

**No data uploaded anywhere**: this mod runs entirely offline, never initiates network connections, and will not send your list contents or player identity information to external servers or third-party platforms; it also does not transmit telemetry / diagnostic data or usage statistics to any vendor. All admission-logic checks are performed locally; optional online services (e.g., Steam friends page) are used only for reading local archives when needed for format validation, with no upload behavior involved.

**Clearable at any time**: simply delete those three `.txt` files to wipe all records without waiting for a game restart; if you choose to clear the blacklist first, the system automatically backs up the current blacklist to a timestamped `.bak` file before performing deletion to prevent accidental loss that cannot be recovered.

**Visible to room hosts**: the panel shows the current number of recorded entries in real time, so hosts can quickly verify who's on the list or who's blacklisted right from their screen instead of hunting through files.

**Applicable regulations notice**: a SteamID64 paired with a nickname falls within personal information scope; this mod stores such data locally solely for room-admission purposes and makes no other use of it. For additional compliance assurance, consider informing visitors about the whitelist mechanism before opening public rooms, and be prepared to provide a way to clear personal records on request.

## Installation

1. Install through r2modman / Gale / Thunderstore Mod Manager, or unzip manually into `BepInEx/plugins/`.
2. **Required dependency**: [BepInEx 5.4.2305+](https://thunderstore.io/c/lethal-company/p/BepInEx/BepInExPack/).
3. **Optional dependencies**: `LethalCompany_InputUtils` (provides the keybind screen) and `LethalConfig` (provides graphical configuration).

Both optional dependencies are soft: everything works without them. Without InputUtils the panel uses the fallback key from the configuration, and without LethalConfig you edit the cfg file. The fonts the languages need come from the system: the Microsoft YaHei and Japanese, Korean and Latin fonts shipped with Windows cover all five languages, so no extra files are required.

## Compatibility and troubleshooting

- **Whose client needs it**: only the host's. A client without the mod is still blocked, it simply cannot see the panel.
- **Only your own lobbies are affected**: when you are not the host, the mod does not interfere with anyone else's room.
- **A friend cannot get in at all**: first look in the BepInEx log for lines like "could not identify the peer". If a false refusal really is caused by an unidentified peer, turn off `认不出身份也拒绝 / RejectUnidentified`, at the cost of such people being able to walk straight in.
- **Blacklist collateral damage**: click unblock on the blacklist tab, no game restart needed; or simply delete that line from `blacklist.txt`.
- **Privacy**: the whole check runs locally, with no network access and no player information uploaded.

## FAQ

**Q: The whitelist is empty and friends cannot get in?**
A: `启用白名单` is on by default, and an empty roster means nobody is allowed in. Add yourself or your friends through the panel first.

**Q: A friend renamed and now cannot get in?**
A: They can. Only the SteamID is checked. If they switched accounts, that is a different person and has to be registered again.

**Q: Can someone I blocked still get into my lobby?**
A: No. When they click your lobby the connection is refused at the handshake, the reason field carries what you wrote (if you wrote anything), and they stay on the loading screen. If they were already inside at the moment of blocking, the mod will not kick them on its own; click "Kick" once.

**Q: The panel buttons do not respond, or the status line stays silent?**
A: The panel is only usable after entering a lobby; in the main menu it says "you can only open this after entering the game". A switch on the settings tab should change colour with one click and the status line gives feedback at once; if nothing reacts at all, look for exceptions in the BepInEx log.

**Q: The hotkey does nothing?**
A: With InputUtils installed you have to bind the key yourself under "Settings → Change keybinds → whitelist panel"; by default the mod deliberately claims no key. Without InputUtils, fill in `备用呼出键` in the configuration.

**Q: I want Japanese text for my Japanese friends?**
A: You can. Switch the interface language to `日本語`, or write bilingual text straight into the reject message field. Note that the message text is decided by your machine.

**Q: Will switching the language scramble the existing roster files?**
A: No. Rosters are matched purely by SteamID and are language-independent; comment lines and note markers are not parsed.

**Q: Will I — or the host — be locked out?**
A: No. The mod always skips the local player, and the "Block" button never appears on your own row.

**Q: Can the whitelist be restored after clearing?**
A: Yes. A timestamped `.bak` is created in the same folder before clearing; rename it back to `whitelist.txt`.

## AI usage statement

Part of this project's code and documentation was produced with the help of **DeepSeek V4.1 Flash**, covering code tidy-up, comment additions and documentation writing. Feature design, in-game verification and the final release were handled by the author (BiliBiliMOXL). If you build on this project, please judge the applicability of generated content yourself.

</details>

---

## 其它语言 / Other languages

| 语言 / Language | 打开 / Open |
| --- | --- |
| **简体中文** | 本页（上方） |
| **English** | [README.en.md](README.en.md) |
| **日本語** | [README.ja.md](README.ja.md) |
| **한국어** | [README.ko.md](README.ko.md) |
| **Русский** | [README.ru.md](README.ru.md) |

**作者**：BiliBiliMOXL　|　**版本**：1.0.0　|　**许可**：见 [LICENSE](LICENSE)　|　**项目地址**：[MaverickMOXL/whitelist](https://github.com/MaverickMOXL/whitelist)
