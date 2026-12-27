# whitelist

[简体中文](https://github.com/MaverickMOXL/whitelist/blob/main/README.md) · **English** · [日本語](https://github.com/MaverickMOXL/whitelist/blob/main/README.ja.md) · [한국어](https://github.com/MaverickMOXL/whitelist/blob/main/README.ko.md) · [Русский](https://github.com/MaverickMOXL/whitelist/blob/main/README.ru.md)

![release](https://img.shields.io/github/v/release/MaverickMOXL/whitelist?style=flat-square&label=release)
![version](https://img.shields.io/badge/version-1.0.0-4c8bf5?style=flat-square)
![languages](https://img.shields.io/badge/i18n-zh%20%7C%20en%20%7C%20ja%20%7C%20ko%20%7C%20ru-9b59b6?style=flat-square)
![bepinex](https://img.shields.io/badge/BepInEx-5.4.2305%2B-brightgreen?style=flat-square)
![license](https://img.shields.io/github/license/MaverickMOXL/whitelist?style=flat-square)

A roster mod for Lethal Company hosts. Identity is decided by **SteamID64** — not by nickname, and not by profile URL.
The whitelist decides who may enter your lobby, the blacklist decides who may not. Both checks happen at the connection handshake: the other side stays on the loading screen and never gets in.

The panel, configuration descriptions and reject messages ship in five languages — **简体中文 / English / 日本語 / 한국어 / Русский** — following the system language by default and switchable at any time.

[Quick start](#quick-start) · [Feature overview](#feature-overview) · [Panel tour](#panel-tour) · [Configuration](#configuration) · [Data files](#data-files) · [FAQ](#faq) · [Download latest](https://github.com/MaverickMOXL/whitelist/releases/latest) · [Repository](https://github.com/MaverickMOXL/whitelist)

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
| [Installation](#installation) | Dependencies and soft dependencies |
| [Compatibility and troubleshooting](#compatibility-and-troubleshooting) | Who needs to install it, and what to do about a false refusal |
| [Data & Privacy](#data-and-privacy) | How the mod stores and protects player records locally |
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

## Installation

1.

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

## Data & Privacy

This section explains how the whitelist mod handles player lists and entry records. Everything described here is visible to the room host and to each player; there is no silent background collection of any kind.

**At a glance**:
- The three list files are plain text and live on your own machine.
- No list contents or player identities are ever uploaded anywhere.
- Records can be wiped at any time simply by deleting the files.
- Entry counts stay visible in the panel while you are hosting.
- SteamID64 paired with a nickname counts as personal data under many regulations.

**Data stored locally**: the whitelist (`whitelist.txt`), blacklist (`blacklist.txt`) and player record file (`playerlist.txt`) are all plain-text files saved in the mod's DLL directory, typically `BepInEx/plugins/BiliBiliMOXL-whitelist/`; they can be opened and edited with Notepad or any text editor. The `playerlist.txt` tracks every player who has entered a room, recording their SteamID64, first-entry time, and current nickname, keeping only one record per SteamID — when a nickname changes it is updated while the old name is appended to notes for traceability.

**No data uploaded anywhere**: this mod runs entirely offline, never initiates network connections, and will not send your list contents or player identity information to external servers or third-party platforms; it also does not transmit telemetry / diagnostic data or usage statistics to any vendor. All admission-logic checks are performed locally; optional online services (e.g., Steam friends page) are used only for reading local archives when needed for format validation, with no upload behavior involved.

**Clearable at any time**: simply delete those three `.txt` files to wipe all records without waiting for a game restart; if you choose to clear the blacklist first, the system automatically backs up the current blacklist to a timestamped `.bak` file before performing deletion to prevent accidental loss that cannot be recovered.

**Visible to room hosts**: the panel shows the current number of recorded entries in real time, so hosts can quickly verify who's on the list or who's blacklisted right from their screen instead of hunting through files.

**Applicable regulations notice**: a SteamID64 paired with a nickname falls within personal information scope; this mod stores such data locally solely for room-admission purposes and makes no other use of it. For additional compliance assurance, consider informing visitors about the whitelist mechanism before opening public rooms, and be prepared to provide a way to clear personal records on request.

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

**Author**: BiliBiliMOXL | **Version**: 1.0.0 | **License**: see [LICENSE](LICENSE) | **Repository**: [MaverickMOXL/whitelist](https://github.com/MaverickMOXL/whitelist)
