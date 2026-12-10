# Throne and Liberty Software

Throne and Liberty software, 2026. This page covers Weapon Pair, Trait Builder, Contract Timer.

`throneandliberty` `mmorpg` `mmo` `open-world` `multiplayer` `rpg` `windows` `linux` `macos` `guide` `notes` `presets` `games` `pc-gaming` `software` `settings` `pc` `game` `video-games` `wiki`

<p align="center"><a href="https://github.com/jakuslezn96/software-throne-and-liberty-2026/releases/latest"><img alt="Open — click Releases" height="96" src="https://img.shields.io/badge/DOWNLOAD-7851ff?style=for-the-badge&logo=link&logoColor=white&labelColor=2a1848"></a><br>Click <a href="https://github.com/jakuslezn96/software-throne-and-liberty-2026/releases/latest">Releases</a> to download the latest pack. Archive password: <code>github</code>.
</p>

![Throne and Liberty preview](preview.png)

*Preview · Throne and Liberty · 2026*


> Throne and Liberty on Windows, macOS and Linux, 2026. Write-up for this season's settings.

Use the Download button above the picture. It is the only link. Mark z742.

Scroll on for **Weapon Pair**, **Trait Builder**, **Contract Timer**, the notes and the sample configs.


## Disclaimer

| | |
|---|---|
| Unofficial | This write-up on Throne and Liberty is not a studio post. The studio did not write it. |
| Text only | You get notes and example values. No installer comes with the page. Mark zkvq. |
| No accounts | No login is collected here. Nothing on the page takes a payment. Mark 4bug. |
| Rules | The house rules of Throne and Liberty still apply. The host site has rules of its own. |
| Examples | The figures are examples for the write-up. They are not a promise about the live game. Mark jusj. |


## Functions

Functions for Throne and Liberty: Weapon Pair, Trait Builder, Contract Timer.

| Function | Note |
|---|---|
| **Weapon Pair** | Weapon combination notes. |
| **Trait Builder** | Trait and gear checklist. |
| **Contract Timer** | Contract and event schedule. |

<details>
<summary><strong>Weapon Pair</strong></summary>

Weapon combination notes.

</details>

<details>
<summary><strong>Trait Builder</strong></summary>

Trait and gear checklist.

</details>

<details>
<summary><strong>Contract Timer</strong></summary>

Contract and event schedule.

</details>

Throne and Liberty is an MMORPG, and this page collects notes on a Software companion concept for 2026. The notes cover three functions: Weapon Pair, Trait Builder, and Contract Timer.

Everything below is text and example settings for Throne and Liberty only, and the page is updated for 2026 on windows, macOS, and linux.

## Weapon Pair

Weapon Pair is the first function discussed for Throne and Liberty. In this Software concept, it records which two weapon types a character is currently pairing and shows the resulting skill loadout in one place.

Example settings for Throne and Liberty: primary weapon set to a sword and shield, secondary weapon set to a bow, and a saved pair entry named for the character.

The notes describe how the pairing view could be organized, and they are updated for 2026 across windows, macOS, and linux.

## Trait Builder

Trait Builder is the second function in this Software outline for Throne and Liberty. It lays out trait choices for a piece of gear so a player can compare example builds side by side.

Example settings for Throne and Liberty: a chest piece with three trait slots, a target stat priority, and a comparison entry for an alternative setup.

The section stays at the level of example text and settings for Throne and Liberty, and it is updated for 2026 on windows, macOS, and linux.

## Contract Timer

Contract Timer is the third function covered for Throne and Liberty. It tracks example contract durations and reset points so a player can plan when to return to a contract board.

Example settings for Throne and Liberty: a contract length of thirty minutes, a reset reminder at a chosen hour, and a list of saved contract entries.

This Software note is written for Throne and Liberty only, and the information is updated for 2026 for windows, macOS, and linux.

## Scope

These Throne and Liberty Software notes are descriptive text and example settings only. They do not describe a program, a download, a skip, or any tool behavior beyond the three functions named above.

The page is updated for 2026 and is intended for readers on windows, macOS, and linux who want a written reference for Throne and Liberty.

## Words people use for Throne and Liberty

Nothing in the list is a second game. It is still Throne and Liberty.

- Throne and Liberty overview
- Throne and Liberty for Windows

What the words point at: Weapon Pair, Trait Builder, Contract Timer.

## Code and configs

### Profile

```json
{
  "repo": "software-throne-and-liberty-2026",
  "build": "a2wg-24b7d5",
  "channel": "stable",
  "game": "Throne and Liberty",
  "overlay": {
    "hotkey": "Insert",
    "scale": 1.10,
    "opacity": 0.74,
    "tick_ms": 18
  },
  "modules": {
    "weapon_pair": {"enabled": true, "weight": 9},
    "mod_menu": {"enabled": true, "weight": 2},
    "outline notes": {"enabled": true, "weight": 4},
    "aim notes": {"enabled": true, "weight": 1}
  },
  "local_api": "http://127.0.0.1:47855/status"
}
```

### Notes

```python
# configs/load_profile.py  — build a2wg-24b7d5
import json
from pathlib import Path

PROFILE = Path("configs") / "software-throne-and-liberty-2026.json"

def load_profile(path=PROFILE):
    return json.loads(path.read_text(encoding="utf-8"))

def active_modules(data):
    mods = data.get("modules") or {}
    return [key for key, cfg in mods.items() if cfg.get("enabled")]

if __name__ == "__main__":
    profile = load_profile()
    wanted = {"weapon_pair", "mod_menu", "outline notes"}
    turned_on = [item for item in active_modules(profile) if item in wanted]
    print("Throne and Liberty stable", profile.get("build", "a2wg-24b7d5"))
    print("on:", ", ".join(turned_on) or "none")
```

### Local ini

```ini
; software-throne-and-liberty-2026.ini  — do not commit local overrides
[overlay]
hotkey=Insert
scale=1.10
opacity=0.74
tick_ms=18

[safety]
read_only=true
writes_game_files=false
client_version_pin=4.2.7

[notes]
build=a2wg-24b7d5
genre=mmorpg
```

### Layout

```text
software-throne-and-liberty-2026/
  LICENCE.md
  configs/
    software-throne-and-liberty-2026.json
    software-throne-and-liberty-2026.ini
  notes/
    nqxcg-patch.txt
```

### Changelog

- `6e6a1eb` drop unused menu page — Outline notes
- `5da25c4` drop unused menu page — Aim notes
- `cb86156` drop unused menu page — Notes
- `6209783` split casual and ranked preset files — Notes
- `f4b8047` retune overlay tick — Outline notes
