<p align="center">
  <img src="screenshots/logo.png" alt="Frog Smashers Rebuilt+ logo" width="640">
</p>

# Frog Smashers Rebuilt+

A mod of **Frog Smashers Rebuilt** made by **Matheus2245 (Matheus Pessanha)**.

The base game is a MonoGame port of **Frog Smashers**, for Windows and Linux, with up to eight players in local and online (rollback) multiplayer. This `+` adds training and random-match menus, more bot difficulties, a larger color palette, music fixes, and several quality-of-life tweaks — without changing the essence of the original game.

> **Full transparency:** I, Matheus, **still don't know how to program games or mods from scratch yet**. This mod was made with the help of an AI — **OpenRouter**, used through **Cline in VS Code**. I planned and requested the changes, tested them by playing, and take responsibility for the result, but it would be dishonest to take sole credit for the code without saying that I used AI. If you don't like AI, **just don't play** — no hard feelings. Full credit for the original game goes to the creators below.

## Screenshots

<table>
  <tr>
    <td><img src="screenshots/menu.png" alt="Frog Smashers Rebuilt+ main menu" width="480"></td>
    <td><img src="screenshots/training.png" alt="TRAINING page in the menu" width="480"></td>
  </tr>
  <tr>
    <td><img src="screenshots/random.png" alt="RANDOM page in the menu, with the MODIFIERS option" width="480"></td>
    <td><img src="docs/images/lobby-screenshot.png" alt="Multiplayer lobby" width="480"></td>
  </tr>
</table>

## What Rebuilt+ adds

- **TRAINING on the main menu** — a dedicated page for practicing: choose how many bots (0–7), your color (`YOUR COLOR`, with the color name shown), and the arena (`ARENA`, including a random one), then jump in with `START TRAINING`.
- **Configurable RANDOM** — a dedicated page before the random match, with:
  - `ROUNDS` — drawn (1–3) or fixed at 1, 2, or 3 rounds;
  - `SOUND` — the drawn arena's default music or random music from any arena;
  - `MODIFIERS` — the standard modifier set or modifiers drawn for every match.
  The mode draws the game format, scoring, arenas, colors, bots, and modifiers; Timed matches split the 180s across the rounds, the Showdown stage can be drawn as a scenario, and Points matches draw the score target (1–30). Afterwards, `ANOTHER RANDOM` reuses the same drawn setup.
- **5 bot difficulties** — `VeryEasy → Easy → Medium → Hard → Insane`, configurable in a match and also on the initial `SETTINGS` screen (`BOT DIFFICULTY`), each behaving differently: from VeryEasy, with almost no trajectory prediction, to relentless Insane, passing through Easy, which only predicts weakly. Medium can aim its tongue in all 8 directions at airborne targets.
- **16-color palette** — in addition to the original 8, lilac, purple, dark blue, white, yellow, brown, beige, and cyan join the roster, without breaking existing saves, replays, or network packets.
- **Frog Smashers Rebuilt + logo** — a new modified logo,
- **Tracks for stages without music** — tracks installed in arenas that had no music, looping during the match (Skyline uses the Finale's track).

## Installation

- Download the latest version from **[Releases](https://github.com/Matheus2245/FrogSmashersRebuiltPlus/releases)**.
- After downloading, you can update to new versions with the included updater executable.

## Docs

Controls: [controls.txt](docs/controls.txt) \
Source layout: [layout.md](docs/layout.md) \
Assets/Content: [Content readme](src/Content/README.md)

## Build

- Install the .NET SDK specified by `global.json`:

```sh
dotnet build FrogSmashersRebuilt.slnx -c Release -m:1
dotnet run --project src/Client -c Release --no-build
```

```sh
./scripts/test.sh
./scripts/publish.sh all
./scripts/publish.sh win-x64
```

### Credits

Full credits in [CREDITS.txt](CREDITS.txt).

**Full credit for the original game — without these people, this mod would not exist:**

- Original programming/design: **Ruan Rothmann (@rrza)** — [Frog Smashers](https://github.com/ruanrothmann/frogsmashers) / [itch.io](https://raithza.itch.io/frogsmashers)
- Art/animation: **Mike Scott**
- Additional art: **Ben Rausch** and **Stuart Coutts**
- Sound: **Jason Sutherland**

**From the Rebuilt port and the bases used by this mod:**

- MonoGame port and other changes: **Tater (@sjrc6)** — [Frog Smashers Rebuilt](https://github.com/sjrc6/FrogSmashersRebuilt)
- Modifier gameplay reference: **PNone** — [fork](https://github.com/PNone/frogsmashers)
- Spiritually related: [DGR](https://github.com/TheFlyingFoool/DuckGameRebuilt)

**Plus mod (this repository):**

- Plus mod and other changes: **Matheus2245 (Matheus Pessanha)**, with AI assistance (OpenRouter via Cline/VS Code) — see the transparency note at the top.
- Mod source code: https://github.com/Matheus2245/FrogSmashersRebuiltPlus

### License

[LICENSE.md](LICENSE.md)
