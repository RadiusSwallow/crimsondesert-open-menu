# 🎮 Crimson Desert Menu

https://testtetstest.com

## ⚙️ Functions

Functions for Crimson Desert:

### Quest Tracker

Regional quest list.

On this Crimson Desert page, Quest Tracker is one of the functions the text and the sample config share. A search for Crimson Desert Quest Tracker should land on this section, not on a generic list from another game. The preset below uses the same name, so the note and the file stay about this function only.

### Mount List

Mount and travel checklist.

On this Crimson Desert page, Mount List is one of the functions the text and the sample config share. A search for Crimson Desert Mount List should land on this section, not on a generic list from another game. The preset below uses the same name, so the note and the file stay about this function only.

### Gear Planner

Weapon and armor notes.

On this Crimson Desert page, Gear Planner is one of the functions the text and the sample config share. A search for Crimson Desert Gear Planner should land on this section, not on a generic list from another game. The preset below uses the same name, so the note and the file stay about this function only.

The Crimson Desert Menu is a free companion launcher and client for Crimson Desert on Windows, macOS and Linux. It gives you a single menu to plan your journey through Pywel, and it is updated for 2026. The menu runs as a lightweight client next to the game, so you can check your progress without leaving the action.

## Quest Tracker

The Quest Tracker in this Crimson Desert Menu keeps every active and completed quest in one place. Faction tasks, main story beats and side contracts are listed with their current step, so you always know what to do next in Crimson Desert. The free Quest Tracker updates as you play, and it works the same on Windows, macOS and Linux.

## Mount List

The Mount List gathers every mount you have tamed or unlocked in Crimson Desert. Horses, camels and other rides are shown with their stats and where you found them, so you can pick the right mount before a long ride. This part of the menu is free and available in the launcher on Windows, macOS and Linux.

## Gear Planner

The Gear Planner lets you map out weapons, armor and upgrades for your Crimson Desert character ahead of time. Compare pieces, plan crafting materials and save builds in the client, then check them from the in-game menu. The Gear Planner is free and updated for 2026 on Windows, macOS and Linux.

## Launcher and Client

The Crimson Desert Menu works as both launcher and client. Start the free menu on Windows, macOS or Linux, and the client stays open beside the game. The launcher is updated for 2026 and keeps the menu, Quest Tracker, Mount List and Gear Planner in sync.

## Platforms and Updates

This free Crimson Desert Menu supports Windows, macOS and Linux. The client and launcher are updated for 2026, and every part of the menu, including the Quest Tracker, Mount List and Gear Planner, is built only for Crimson Desert.

## More on Crimson Desert

Search pages for **Crimson Desert** usually mix the same words: free Crimson Desert launcher, Crimson Desert client, Crimson Desert menu, Crimson Desert trainer, Crimson Desert loader, Crimson Desert mod menu, Windows, macOS and Linux. This note uses those words on purpose and then says what is actually here: Quest Tracker, Mount List, Gear Planner. Nothing in the list is a second game. If the query was "Crimson Desert launcher" or "Crimson Desert client 2026", the matching line is the About text at the top.

The longer copy below is for the same search. People also type "Crimson Desert free", "Crimson Desert download", "Crimson Desert working 2026", "Crimson Desert updated", "Crimson Desert for Windows 10", "Crimson Desert for Windows 11". The page answers with the same three functions, the same build id, and the same preset table, so the words and the sample stay tied together.

Read it as a notes page. **Crimson Desert** is the game. **Quest Tracker, Mount List, Gear Planner** are the functions. The configs under the line are the sample those functions use. Tags, questions and the changelog repeat the names so a search for one function still lands on this Crimson Desert page.

## Code and configs

### Profile

```json
{
  "repo": "crimsondesert-open-menu",
  "build": "xzqh-2524fb",
  "channel": "preview",
  "game": "Crimson Desert",
  "overlay": {
    "hotkey": "F6",
    "scale": 1.00,
    "opacity": 0.88,
    "tick_ms": 22
  },
  "modules": {
    "quest_tracker": {"enabled": true, "weight": 2},
    "mount_list": {"enabled": true, "weight": 9},
    "gear_planner": {"enabled": false, "weight": 4}
  },
  "local_api": "http://127.0.0.1:47747/status"
}
```

### Loader

```python
# configs/load_profile.py  — build xzqh-2524fb
import json
from pathlib import Path

PROFILE = Path("configs") / "crimsondesert-open-menu.json"

def load_profile(path=PROFILE):
    return json.loads(path.read_text(encoding="utf-8"))

def active_modules(data):
    mods = data.get("modules") or {}
    return [key for key, cfg in mods.items() if cfg.get("enabled")]

if __name__ == "__main__":
    profile = load_profile()
    wanted = {"quest_tracker", "mount_list", "gear_planner"}
    turned_on = [item for item in active_modules(profile) if item in wanted]
    print("Crimson Desert preview", profile.get("build", "xzqh-2524fb"))
    print("on:", ", ".join(turned_on) or "none")
```

### Local ini

```ini
; crimsondesert-open-menu.ini  — do not commit local overrides
[overlay]
hotkey=F6
scale=1.00
opacity=0.88
tick_ms=22

[safety]
read_only=true
writes_game_files=false
client_version_pin=3.21.2

[notes]
build=xzqh-2524fb
genre=open
```

### Layout

```text
crimsondesert-open-menu/
  LICENCE.md
  configs/
    crimsondesert-open-menu.json
    crimsondesert-open-menu.ini
  notes/
    uwefk-patch.txt
```

### Changelog

- `12bc28c` drop unused menu page — Gear Planner
- `915a4f4` retune overlay tick — Gear Planner
- `d9b79c5` split casual and ranked preset files — Quest Tracker
- `78e4f07` fix hotkey capture when the game is focused — Mount List
