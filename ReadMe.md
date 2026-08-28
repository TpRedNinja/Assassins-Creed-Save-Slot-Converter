# Assassin's Creed Save Slot Converter

A small Windows utility for moving Assassin's Creed save files between save slots — no more being stuck with a save permanently locked to whatever slot the game originally wrote it to.

Currently supports **Assassin's Creed II**. Support for other games in the series (Brotherhood/Rogue, Unity/Syndicate, Origins) is planned but not yet implemented — they're visible in the Games menu as a preview of what's coming, but disabled until their save formats are mapped out.

## What this actually does

AC2 (and likely the games sharing its save format) stores which slot a save belongs to as a single digit inside the save file itself — it has nothing to do with the filename. Renaming `2.save` to `4.save` doesn't move it to a different slot, because the game never looks at the filename at all. This tool finds that digit and rewrites it, so you can freely move a save into whichever slot you actually want it in.

This was figured out through manual reverse engineering of the save format (byte-level comparison across multiple saves, cross-checking against both legitimate and pirated copies of the game) — not from any official documentation, since none exists. If a future game update changes the format, conversions may need to be re-verified.

## Features

- **Slot conversion** for AC2 saves — Slot 1, 2, or 3
- **Drag-and-drop or Browse** to load one or more save files at once
- Each loaded file shows **its currently detected slot** right in the list, so you know what you're converting before you hit the button
- Files already at your target slot are automatically **skipped and reported**, rather than needlessly rewritten
- **Overwrites the save file in place** — a confirmation prompt appears before anything is written, since this can't be undone
- Optional setting to **automatically remove files from the list** once they've been converted (on by default; toggle it under Options if you'd rather they stay and show their updated slot instead)
- **Always on Top** toggle, for keeping the window visible while alt-tabbing into the game
- Three themes — **Classic** (light), **Dark**, and **Solarized**

All settings (theme, selected game, Always on Top, remove-after-conversion) persist between sessions automatically.

## Usage

1. Launch the app.
2. Make sure **AC2** is selected under the **Games** menu (it's the only option available right now).
3. Load your save file(s) either by dragging them into the window or clicking **Browse...**.
4. Check the slot shown next to each file to see where it currently sits.
5. Pick the **target slot** using the radio buttons.
6. Click **Convert**. Confirm the overwrite prompt.
7. Done — the save file(s) now load into the slot you picked, in-game.

## ⚠️ Before you use this

**Back up your saves first.** Conversion overwrites the original file directly — there is no undo. This tool was built and tested against a small number of manually-collected save files; it has not been exhaustively tested against every possible save state, DLC configuration, or game version. Use at your own risk, and always keep a backup copy of any save you care about before converting it.

## Settings storage

The app stores its settings as JSON under:

```
%AppData%\AC2SaveSlotConverter\
├── themes.json    (selected theme)
├── games.json     (selected game)
└── settings.json  (Always on Top, remove-after-conversion)
```

Deleting this folder resets the app to its defaults.

## Building from source

This is a WPF (.NET Framework) project.

1. Clone the repo.
2. Open the `.sln` file in Visual Studio.
3. Build (`Ctrl+Shift+B`) or `Debug > Start` to run it directly.

No external NuGet packages are required.

## Roadmap

- [ ] AC Brotherhood / Rogue save support
- [ ] Unity / Syndicate save support
- [ ] Origins save support (multiple slots + separate autosave/manual save handling — a more involved save-management model than the earlier games)
- [ ] Odyssey save support (maybe — its save structure is more complex and hasn't been investigated yet)

## Contributing

Issues and pull requests are welcome. If you're adding support for another game's save format, please include how you verified the byte offsets you're relying on (e.g. before/after save comparisons) — since none of this is documented anywhere officially, verified reasoning matters more than the code itself.

## License

MIT License — see [LICENSE](LICENSE) for the full text.
