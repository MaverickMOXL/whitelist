# whitelist

> **Only the people you approve get to stay in your lobby; everyone else stops at the door.**

[简体中文](https://github.com/MaverickMOXL/whitelist/blob/main/README.md) · **English** · [日本語](https://github.com/MaverickMOXL/whitelist/blob/main/README.ja.md) · [한국어](https://github.com/MaverickMOXL/whitelist/blob/main/README.ko.md) · [Русский](https://github.com/MaverickMOXL/whitelist/blob/main/README.ru.md)

![release](https://img.shields.io/github/v/release/MaverickMOXL/whitelist?style=flat-square&label=release)
![version](https://img.shields.io/badge/version-1.1.7-4c8bf5?style=flat-square)
![bepinex](https://img.shields.io/badge/BepInEx-5.4.2305%2B-brightgreen?style=flat-square)
![license](https://img.shields.io/github/license/MaverickMOXL/whitelist?style=flat-square)

A list-based mod for Lethal Company **hosts**: players are identified by **SteamID64**, not by nickname and not by profile URL.
The whitelist decides who gets in, the blacklist decides who stays out, and the decision happens during the **connection handshake** — blocked players sit on the loading screen and never enter the lobby.

The panel, config descriptions and reject messages ship in **简体中文 / English / 日本語 / 한국어 / Русский**. It follows your system language by default and can be switched at any time.

[Quick start](#three-steps) · [Features](#features) · [Configuration](#configuration) · [Data files](#data-files) · [FAQ](#faq) · [Latest release](https://github.com/MaverickMOXL/whitelist/releases/latest)

---

## Contents

| Section | What you will find |
| --- | --- |
| [Why SteamID](#why-steamid) | Why identification is not based on nicknames |
| [Three steps](#three-steps) | Shortest path from install to a working block |
| [Features](#features) | Every feature explained |
| [Languages](#languages) | Five UI languages and what they cover |
| [Configuration](#configuration) | All switches and defaults |
| [Data files](#data-files) | Format of the three text files |
| [Install](#install) | Dependencies and soft dependencies |
| [Compatibility](#compatibility) | Who needs the mod, how to debug a wrong block |
| [FAQ](#faq) | Common questions |
| [AI notice](#ai-notice) | Scope of generative AI usage |

---

## Why SteamID

Public lobbies always attract two kinds of people: someone who renames themselves to look like a friend, and total strangers who barge in.
The game's own invite system relies on humans reading names, and names can be changed at any time — duplicates are common.

whitelist uses a different key — **SteamID64**:

| What changes | What does not change |
| --- | --- |
| Nickname, avatar, profile URL, impersonation | The 17-digit SteamID (`7656119...`) — one per account, cannot be changed |

The list only trusts that number.

- Register a friend once, and they still get in after renaming, changing avatar or profile URL.
- A stranger who copies your friend's name still cannot get in.
- Someone you blacklisted who returns under a new nickname is still blocked — and this time the mod even tells them why.

---

## Three steps

1. **Install the mod and host your own lobby.**
2. **Press the hotkey to open the panel** (unbound by default, you have to set it) → the "Players in lobby" tab lists everyone who joined.
3. **Click "Add to whitelist"** — that SteamID is written to `whitelist.txt`. From then on, only the list decides.

> **Warning**
> With an empty whitelist and the whitelist switch on (the default), **nobody can join**. Register yourself or your friends first, then open the lobby.

There is a "Blacklist" button on the same row for unwanted players: click twice to confirm, and the SteamID goes into `blacklist.txt`.
From then on, no matter which lobby you open and what name they use, their connection is refused at the handshake stage.
Want to leave a note (for example "steals loot at the start")? Type it into the "Blacklist reason (optional)" field at the top of the panel and it is stored together with the entry and shown in the reject reason.

---

## Features

### 1. SteamID only

- Identification is always **SteamID64**; nicknames are for readability and never used for matching.
- When writing lists by hand, both the 17-digit SteamID64 and the 9-digit SteamID32 are accepted — the mod converts them automatically.

### 2. Automatic records (`playerlist.txt`)

Players who join are written to `playerlist.txt` next to the plugin DLL:

```
name | steamid | recorded time | note
```

| Behaviour | Detail |
| --- | --- |
| Deduplication | The same SteamID is recorded once; only changing fields are refreshed |
| Rename history | The current nickname is updated and the old one appended to the note (`note, formerly known as: XXX`); old Chinese notes written by 1.1.5 and earlier are still parsed |
| Recorded time | Keeps the **first meeting** time, so you can tell which session you met someone in |
| Host | The host is not recorded by default; can be enabled in the config |
| Manual edits | Comment lines starting with `#` and malformed lines are preserved untouched |

### 3. The panel

Five tabs in a compact dark UI:

| Tab | What you can do |
| --- | --- |
| **Players in lobby** | See everyone in the lobby (tagged Host / You / Whitelisted / Blacklisted / Not listed), their SteamID, add or remove from the whitelist, kick with a two-click confirmation, and **blacklist in one click** so their next connection is refused |
| **Steam friends** | Read the friends of the signed-in Steam account plus clan-mates with one click, then add any row to the whitelist or blacklist; nothing is read without a click, and reading never edits lists |
| **Recorded players** | Browse history from `playerlist.txt`, search by nickname or SteamID, bulk-add regulars to the whitelist, or blacklist / un-blacklist a historical player |
| **Blacklist** | See all blacklisted players with time and reason, edit the reason, or lift the ban |
| **Settings** | All switches (record players, enforce whitelist, enforce blacklist, pause interception) with "Enabled / Disabled" buttons that apply instantly, plus editors for both reject messages |

Two counters at the top show how many are whitelisted and blacklisted, plus a **"Pause interception" checkbox** (off by default):
when checked, players outside the whitelist are not blocked and blacklisted players are not refused, while the lists and recording stay active.

The "Players in lobby" tab applies **no filtering**: living, dead and players invisible in the game's own list are all shown, with small markers explaining why you cannot see them in game:

| Marker | Meaning |
| --- | --- |
| `hidden in the in-game list` (orange) | Not in the vanilla player list, but the panel read them. The vanilla list hides players depending on controlled state |
| `name hidden` (orange) | Their name is hidden in game: empty, masked with asterisks, or rendered transparent |
| `dead` (grey) | Status hint only; does not affect anything |

All three markers can appear at once. The panel footer shows operation feedback (auto-wrapped), record counts, and an "Open mod folder" button.

Opening the panel unlocks the cursor and pauses local input; closing it restores everything immediately. The layout scales with resolution.

### 4. Blacklist

| Scenario | What to do | Result |
| --- | --- | --- |
| Someone is making trouble | "Players in lobby" → "Blacklist" → "Confirm" | SteamID and reason go into `blacklist.txt`; their next connection is refused. Kick them manually if they are still inside |
| Remembering a bad actor later | "Recorded players" → "Add to blacklist" | Registered without them being present |
| Blacklisted a friend by mistake | "Blacklist" → "Un-blacklist" | Removed, they can join again |
| Editing the reason | "Blacklist" → edit the reason box → "Save note" | Saved immediately |

- **The blacklist wins over the whitelist.** If a player is in both, the blacklist applies, and they are removed from the whitelist at that moment.
- Renaming, changing avatar or profile URL does not help them — only the SteamID is checked.
- **The reason is appended to the reject message**: they first see your blacklist reject text, then your reason. Leave the reason empty to hide it.
- Reason length is capped at 60 characters; newlines and `|` are stripped so the file format stays valid.
- Blacklist enforcement can be disabled separately (`EnforceBlacklist`); the list is kept but no longer applied.

### 5. One gate: refused at connection time

Interception happens in a single place — the connection handshake. When the host receives a connection request, the mod inspects the Netcode approval result: blacklisted players are refused with your reason, players outside the whitelist are refused too.
From the other side it looks like "stuck on the loading screen", not "joined and then kicked".

| Case | What the other player sees | Switch |
| --- | --- | --- |
| Blacklisted | Connection refused, your blacklist message plus the reason | `EnforceBlacklist` |
| Not whitelisted | Connection refused, your whitelist message | `EnforceWhitelist` |
| The host cannot read their SteamID | Connection refused; they are asked to let the host check the log | `RejectUnidentified` |

**Both messages are editable**, one for each list, and both default to a bilingual "not a friend of this player" line.

- Option 1: panel "Settings" tab → "3. Reject messages", edit and press Enter or click elsewhere.
- Option 2: edit `WhitelistRejectMessage` / `BlacklistRejectMessage` in LethalConfig or in the cfg file.
- Empty means the default is used; overly long text is truncated at 120 characters so it fits the game's reject field.

Notes:

- **The mod never kicks automatically.** The in-lobby inspection only reports a player who should have been blocked but is present (an "inspection" hint on the host screen plus a log entry).
- The panel's "Kick" button is a manual host action with a two-click confirmation.
- To let someone in temporarily, add their SteamID to `whitelist.txt` or switch the corresponding enforcement off.

### 6. Configuration surfaces

| Entry point | For whom | Notes |
| --- | --- | --- |
| Panel "Settings" tab | Quick changes in game | Switches and both messages, applied instantly |
| LethalConfig | Players who have it | Checkboxes and both text fields appear in its UI |
| `BepInEx/config/maverickmoxl.whitelist.cfg` | Everyone else | Plain text, identical functionality |

---

## Languages

Since **1.1.6** the mod itself is localised: panel, settings page, operation feedback, default reject messages, config descriptions and logs all follow the selected language.

| Option | Result |
| --- | --- |
| `Auto` (default) | Follows the game/system language; Chinese, English, Japanese, Korean and Russian are detected, anything else falls back to English |
| `简体中文` / `English` / `日本語` / `한국어` / `Русский` | That language |

- Switch it in the panel "Settings" tab, in LethalConfig, or in the cfg file (`Language`), and it applies immediately without restarting the game.
- Config entry **names** (such as `启用白名单 / EnforceWhitelist`) stay bilingual on purpose: they are the keys inside the cfg file and renaming them would reset existing configs. **Descriptions** do follow the language.
- Recorded timestamps, default reject messages and list-file comment headers are written in the active language; existing entries are never rewritten.
- The language affects **your own client**. The reject message shown to the other player is the text configured on **your** machine.
- Fonts are resolved as a chain (Chinese → Japanese → Korean → Latin), so Japanese, Korean and Russian do not show as empty boxes. On a stripped-down Windows without any CJK font, install "Microsoft YaHei" or "Noto Sans CJK".

---

### 8. Steam friends and clan-mates: read on demand, add in one click

Hosting a new lobby, the annoying part is "I know they are a friend, but I cannot recall that SteamID". This release adds a **Steam friends** tab that moves "read my friend list" out of the Steam client and into the panel:

| Step | Action | Result |
| --- | --- | --- |
| 1 | Open the panel → **Steam friends** tab | Shows "not fetched yet" and nothing else; it does not read by itself |
| 2 | Click **"Read my Steam friends"** in the top right | Reads the friends of the signed-in Steam account; once done the button turns into **"Read again"** |
| 3 | Click **"Add to whitelist"** or **"Add to blacklist"** on a row | Writes to `whitelist.txt` / `blacklist.txt` and applies immediately; to undo, click **"Remove from whitelist"** in the same spot |

What matters:

- **Reading only happens when you click.** The mod never fetches friends while hosting, loading the game or idling in the background — no click, no Steam request.
- Each row shows nickname, SteamID, a source tag (`Friend` / `Same clan`) and the current list state (whitelisted / blacklisted); people already on a list are marked and their button becomes "Remove from whitelist", so no duplicates are written.
- The status line reports the totals: how many friends, how many of them share a clan with you, and how many rows in all; if nothing came back it says whether the friend list is empty or the account is offline.
- Reading **never edits lists**: it only lists names and SteamIDs — adding, blocking or removing is your click.

**Priority rule**: the blacklist beats the whitelist. "Add to blacklist" also removes the same SteamID from the whitelist, so nobody ends up on both; to bring a blacklisted player back, lift the ban on the Blacklist tab first, then add them to the whitelist.

**Clan limitation (stated up front)**: the Steamworks wrapper only answers "does this person share a clan with me". It has no API for the clans you joined or for their member rosters, and it cannot list the full members of a clan. So this tab shows **your friends plus everyone sharing at least one clan with you** — not the roster of a particular clan, and a clan-mate is not necessarily a friend. To manage a specific clan precisely, keep adding SteamIDs by hand.

> If Steam is not running or nobody is signed in, the tab shows "the Steam client is not ready"; sign in and click again.

---

## Configuration

| Group | Entry | Default | Description |
| --- | --- | --- | --- |
| Language | **Language** | `Auto` | UI language: `Auto` / `简体中文` / `English` / `日本語` / `한국어` / `Русский`, applied instantly |
| General | RecordPlayers | `true` | Write joining players to `playerlist.txt` |
| General | EnforceWhitelist | `true` | Only whitelisted players may connect |
| General | EnforceBlacklist | `true` | Refuse blacklisted players |
| General | **PauseIntercept** | `false` | Temporarily disables both checks; lists and recording stay active |
| General | RecordHost | `false` | Also record the host in `playerlist.txt` |
| General | NotifyOnKick | `true` | Show an inspection hint when someone who should be blocked is present |
| General | WhitelistRejectMessage | "You are not a friend of this player" | Shown to non-whitelisted players; empty = default, max 120 chars |
| General | BlacklistRejectMessage | "You are not a friend of this player" | Shown to blacklisted players, with the reason appended |
| Advanced | RejectUnidentified | `true` | Refuse the connection when the SteamID cannot be read |
| Advanced | FallbackPanelKey | unbound | Fallback hotkey, **only** used when InputUtils is absent |

---

## Data files

All three files live next to the plugin DLL (usually `BepInEx/plugins/BiliBiliMOXL-whitelist/`), plain UTF-8 text.

### `playerlist.txt` (automatic)

```
# name | steamid | recorded time (format follows the UI language) | note
Doge | 76561198000000001 | 2026-12-16 23:10:00 | 
Ming | 76561198000000002 | 2026-12-16 23:11:00 | note, formerly known as: OldName
```

### `whitelist.txt` (panel-managed, hand-editable)

```
# steamid | nickname (display only, not used for matching)
76561198000000001 | Doge
76561198000000002 | Ming
```

### `blacklist.txt` (panel-managed, hand-editable)

```
# steamid | nickname | blacklisted time | reason
76561198000000009 | Griefer | 2026-12-17 00:20:00 | steals loot at the start
76561198000000010 | Random | 2026-12-17 00:22:00 | 
```

> The last three columns are optional — a bare SteamID is a valid entry. Delete a line to revoke it.

---

## Install

1. Install with r2modman / Gale / Thunderstore Mod Manager, or unzip into `BepInEx/plugins/`.
2. **Required**: [BepInEx 5.4.2305+](https://thunderstore.io/c/lethal-company/p/BepInEx/BepInExPack/).
3. **Optional**: `LethalCompany_InputUtils` (keybind UI), `LethalConfig` (graphical config).

> Both optional mods are soft dependencies. Without InputUtils the panel uses the fallback key from the cfg file; without LethalConfig you edit the cfg file.

---

## Compatibility

- **Only the host needs it.** Clients can join without it; they just cannot open the panel, and they will still be blocked.
- **It only affects lobbies you host.** When you are not the host, the mod does nothing to other people's lobbies.
- **"My friend cannot join at all"**: check the BepInEx log for an "unidentified player" entry. If the block comes from an unreadable SteamID, turn `RejectUnidentified` off — at the cost of letting such players in, where the lists cannot manage them.
- **Blacklisted by mistake**: use "Un-blacklist" in the blacklist tab, or delete the line from `blacklist.txt`.
- **Privacy**: everything runs locally; no player data is uploaded anywhere.

---

## FAQ

**Q: The whitelist is empty and my friends cannot join.**
A: `EnforceWhitelist` is on by default, and an empty list means nobody may join. Add yourself or your friends first.

**Q: My friend renamed themselves — are they locked out?**
A: No. Only the SteamID matters. If they switched **accounts**, that is a different person and has to be registered again.

**Q: After blacklisting, can they still join?**
A: No. They are refused during the handshake with your reason attached. If they were already inside when you blacklisted them, kick them manually — the mod never kicks automatically.

**Q: Can they appeal a blacklist?**
A: No, and they do not need to. The list is local and only you can change it.

**Q: The hotkey does nothing.**
A: With InputUtils installed, bind it in Settings → Change keybinds → whitelist panel (no default key is assigned on purpose). Without InputUtils, set the fallback key in the config.

**Q: The panel will not open.**
A: It only works after you have entered a game, not from the main menu.

**Q: Can it block me or the host?**
A: No. The local player is always skipped, and the blacklist button never appears on your own row.

**Q: I want an English or Japanese UI — and a Japanese reject message for my friend.**
A: Set `Language` to `English` / `日本語` / `한국어` / `Русский` in the panel or the cfg file; it applies instantly. The reject message shown to the other player is the text configured on **your** machine, so edit the message field if you want a specific wording — writing two languages in one message works fine.

**Q: Does switching the language break existing list files?**
A: No. Matching is SteamID-only and comment/note markers are ignored by the parser; old Chinese notes are still readable.

---

## AI notice

Parts of the **code and documentation** were produced with the assistance of the **DeepSeek V4.1 Flash** large language model (code cleanup, comments, documentation).
Feature design, in-game verification and the final release are the author's (BiliBiliMOXL) responsibility. If you build on this project, evaluate generated content yourself.

---

**Author**: BiliBiliMOXL　|　**Version**: 1.1.7　|　**License**: see [LICENSE](LICENSE)
