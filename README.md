# Harvest Tweaks

A MelonLoader mod for The Long Dark that lets you choose how long it takes to harvest branches, scrub brush and fallen limbs.

## Settings

Options → Mod Settings → Harvest Tweaks

![Settings](images/settings.png)

| Slider | Vanilla time | Range |
|---|---|---|
| Branch | 0.17 h (10 min) | 0 - 2 h |
| Scrub brush | 0.33 h (20 min) | 0 - 2 h |
| Big scrub brush | 0.60 h (36 min) | 0 - 2 h |
| Cedar limb, Fir limb | 1.50 h | 0 - 6 h |
| Big cedar limb, Big fir limb | 2.00 h | 0 - 6 h |

- Everything starts at the vanilla time, so nothing changes until you move a slider.
- Times are without a tool bonus: a hatchet and other tools shorten them as usual. At 0 it takes about a minute.
- Changes apply the next time you open the harvest screen.

The menu follows the game's language; all languages of the game are supported.

## With Scavenge Tweaks
[Scavenge Tweaks](https://www.nexusmods.com/thelongdark/mods/87) changes the time for furniture, crates and everything else that can be broken down. If you use both, Harvest Tweaks decides for branches, brush and limbs.

## Requirements
- The Long Dark (checked on 2.61)
- [MelonLoader](https://melonwiki.xyz/) 0.7+
- Optional: [ModSettings](https://github.com/DigitalzombieTLD/ModSettings) 2.2+ for the in-game menu. Without it, edit `Mods/HarvestTweaks.json` (made on the first start) and restart the game.

## Install
Extract the zip into the game folder, so that `HarvestTweaks.dll` ends up in `Mods`.

## Build from source
Install MelonLoader and ModSettings into the game and start it once, then:

```
dotnet build -c Release -p:GameDir="path to The Long Dark"
```

The DLL is copied to the game's `Mods` folder. `.\pack-release.ps1` makes the release zip in `dist`.

## License
MIT
