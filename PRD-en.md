# PRD — Frog Smashers Rebuilt +: Bot Difficulty and Expanded Color Palette (8 → 16), BOT DIFFICULTY in SETTINGS, Title Music in the Menu/Lobby, Configurable RANDOM Page, Fixed Training, and Loose “+” Logo

| Field | Value |
|---|---|
| Project | FrogSmashersRebuilt (C# / .NET / MonoGame — Desktop) |
| Document | Product Requirements Document (delivery record) |
| Version | 1.11 |
| Date | 12/16/2026 |
| Status | v1.0–v1.2 previously delivered/validated; **AI-generated music and the v1.1/v1.2 calls removed at the user's request** (v1.4); **original title music restored by the user and reactivated** (v1.5); **title track reconnected on the main menu and kept in the local lobby** (v1.6); **6 user-provided tracks installed in stages that had no music, looping** (v1.7); **Skyline now uses the Finale's music** (at the user's request, after practical testing) (v1.8); **RANDOM page with rounds and sound choices, Training fixes, and loose “+” logo** (v1.9); **split multi-round Timed, drawable Showdown stage, and drawn score target in RANDOM** (v1.10); **MODIFIERS option (DEFAULT/RANDOM) on the RANDOM page** (v1.11); Medium restored to the difficulty cycle and Matheus2245 (Matheus Pessanha) credited as the Plus mod's modder (v1.11); spawn remains closed (already fixed) |

> **History:** v1.0 (12/15/2026) — bot difficulty (3 levels) and palette expanded from 8 to 16 colors.
> v1.1 (12/15/2026) — `BOT DIFFICULTY` on the initial SETTINGS screen (§3.4/FR-SET-01..03) and a fix for
> title music on the main menu + `TITLE VOLUME` in the intro (§3.5/FR-AUD-01..05).
> v1.2 (12/15/2026) — title music also in the **lobby** (local and online): `LobbyController.Open()`
> now calls `PlayTitleMusic()` instead of cutting the track (§3.5/FR-AUD-02 revised, §4.6).
> v1.3 (12/15/2026) — **administrative closure, with no code changes:** the spawn bug was treated as
> already fixed (not reopened) and the investigation of the main-screen music bug was closed with no
> proven cause and no fix applied (§9/§11). No `.cs` file was edited in this step.
> v1.4 (12/15/2026) — **reversal at the user's request (“delete all the music you made and keep
> everything from the original”):** the 7 AI-synthesized OGGs were removed (`scripts/gen_music.py` +
> intermediate WAVs), the v1.1/v1.2 calls were reverted (`FrogGame.MainMenu`, lobby, `TITLE VOLUME` in
> the intro), and the 7 affected audio slots in the maps/`TitleScreen` were disabled; the manifest was regenerated.
> v1.5 (12/15/2026) — **original title music restored:** the user recovered and replaced
> `Frog Smashers_Title Song 1.ogg` in `src/ContentBuild/Audio/Sound/intro/`; the slot in `TitleScreen.json`
> was set back to `"Active": true`, the `TitleSong` entry was restored in `Sounds.json`, and the manifest was
> regenerated (712 assets). Behavior kept as in the original: the track plays during the cinematic intro
> (`StartMusic` at 20.8s) and is cut when entering the menu — without the v1.1/v1.2 calls. See §12.
> v1.6 (12/15/2026) — **at the user's request, the title track plays again in the menu and lobby:**
> `FrogGame.MainMenu()` reconnects `Audio.PlayTitleMusic()` after `Menus.ShowMain()` (covers Start on the title
> screen, the end/skip of the intro, `--no-intro`, and returning to the menu), and `LobbyController.Open()` calls
> `PlayTitleMusic()` instead of cutting it — the instance survives `Audio.Reset()` and continues in the lobby
> (local and online); the cut remains only when entering a match (`ShowMatch`). See §12.2.
> v1.7 (12/15/2026) — **at the user's request, the 6 tracks downloaded into `newmusics/` were added to the stages with no
> music of their own, always looping:** the 4 MP3s were converted to OGG (44.1 kHz) with a turn crossfade
> and the 2 OGGs were copied; gain was normalized (RMS ~0.15) and `song18` was converted from 32 kHz to
> 44.1 kHz; the `Music:true` slots in `01`–`05`/`07` were re-enabled with `"Loop": true` (the Finale/`06` keeps
> `High Action SuperEdit.ogg`). Manifest regenerated (**718 assets**). See §12.3.
> v1.8 (12/15/2026) — **at the user's request after testing in the real game, stage 05 Skyline now uses the
> same music as the Finale** (`High Action SuperEdit.ogg`, previously `Snowfall.ogg`): only the `Path` of the
> `Music:true` slot changed (`Active`/`Loop`/`Volume 0.45` unchanged); the orphaned OGG was removed and the manifest
> went to **717 assets**. See §12.4.
> v1.9 (12/15/2026) — **at the user's request:** arena-cycle and color-name fixes in Training; **RANDOM** page
> redesigned with `ROUNDS: RANDOM` (default), `SOUND: DEFAULT` (default), and `START RANDOM`, reusing the choices in `ANOTHER RANDOM`;
> and removal of the bar behind the “+” in the logo, leaving the sign loose to the right of **REBUILT**. See §13.
> v1.10 (12/15/2026) — **at the user's request:** in **RANDOM**, **Timed** is also drawn in multi-round matches,
> splitting the 180-second budget across the rounds (1 round = 180s; 2 = 90s each; 3 = 60s each); the **Showdown**
> stage joins the draw's local scenario pool (with `GameRules.Showdown = true` outside Crews); and **Points**
> matches draw the score target uniformly from 1 to 30 (the same numeric range as `MATCH SETTINGS`'s
> `ROUND TARGET`; `0/AUTO` is never drawn). The eligible-music pool and the regular arena rotation did not change.
> v1.11 (12/16/2026) — **at the user's request:** the **RANDOM** page gains the **MODIFIERS** option
> directly below **SOUND**, toggling `DEFAULT` (the standard `GameModifiers.Default` set) and
> `RANDOM` (modifiers drawn by the existing `PickModifiers`); the option's default is `RANDOM`,
> preserving the mode's current behavior, and the choice applies to the whole session
> (including `ANOTHER RANDOM`). **Medium** restored to the `VeryEasy → Easy → Medium → Hard →
> Insane` cycle (the Release executable was stale — rebuilt) and **Matheus2245 (Matheus
> Pessanha)** credited as the Plus version's modder (the mod's source code:
> https://github.com/Matheus2245/FrogSmashersRebuiltPlus). See §15.

---

## 1. Executive summary

This PRD records the accumulated deliveries for **Frog Smashers Rebuilt +**:

1. **Bot difficulty in 3 levels** — Easy, Medium, and Hard — configurable in a match,
   persisted in the client settings, and propagated deterministically to the Core's
   `GameRules` (and therefore to snapshots, replays, and the network).
2. **Frog color palette expanded from 8 → 16 colors**, adding lilac, purple,
   dark blue, white, yellow, brown, beige, and **cyan** (last color), without breaking
   existing indices, saves/replays, or network packet sizes.
3. **`BOT DIFFICULTY` on the initial SETTINGS screen** — the same preference from item 1
   exposed on the main menu, without entering a lobby/match.
4. **Title-music fix on the main menu** — the track stopped when leaving the cinematic
   intro and `TITLE VOLUME` was ignored during the opening.
5. **Title music in the lobby** (v1.2) — when opening the lobby (local or online), the title track
   continues/resumes playing instead of being cut; the cut remains only in a match.
6. **Configurable RANDOM page** (v1.9) — randomly drawn or fixed rounds (1–3) and either the arena's default sound
   or random music from any arena, before starting the match.
7. **Fixed Training** (v1.9) — right-arrow arena cycling without “getting stuck” and the player's color name shown
   on the `YOUR COLOR` row.
8. **Frog Smashers Rebuilt + logo** (v1.9) — loose “+” to the right of **REBUILT**, with no black/gray bar
   behind the sign.
9. **Fuller RANDOM** (v1.10) — Timed drawn in multi-round matches too (180s split across the rounds),
   the Showdown stage drawable as a scenario, and a drawn score target (1–30) in Points matches.
10. **MODIFIERS in RANDOM** (v1.11) — a `DEFAULT`/`RANDOM` option on the RANDOM page (below
    `SOUND`) to use the standard modifier set or draw modifiers every match. Delivered together
    with **Medium** restored to the bot-difficulty cycle and Matheus2245 (Matheus Pessanha)
    credited as the Plus version's modder (`CREDITS.txt`, with the mod's source code:
    https://github.com/Matheus2245/FrogSmashersRebuiltPlus).

> **Note v1.3 (closure):** the spawn bug was treated by the user as already fixed and was **not**
> reopened (`LobbyController.JoinOrSpawn` was not touched). The main-screen music bug was
> investigated and closed **with no code fix applied**, for lack of a proven cause (see §11).
> Sections §3.5/§4.6/§6.2 describe the behavior delivered in v1.1/v1.2 — not a new audible validation
> in this round.
>
> **Note v1.4 (music reversal at the user's request):** the 7 AI-synthesized tracks were
> deleted (sources in `src/Content/Audio/Music` and `src/ContentBuild/Audio/Sound/...`, copies in
> `.build`, generator `scripts/gen_music.py`, and WAVs in `scripts/stage_music_wav`), and the v1.1/v1.2 calls
> were reverted; the 7 affected slots in the maps/`TitleScreen` were set to `Active:false` (only
> `High Action SuperEdit.ogg` remains in `Music/`). Everything else — including
> the original `Audio.PlayTitleMusic()`/`StopTitleMusic()`, the intro via `CinematicPlayer`, ambiences,
> SFX, and spawn — was kept as it was. Details in §12.

The v1.0–v1.2 deliveries followed the project's engineering rules (`.clinerules`):
complete reading before editing, a clean build (`0 Error(s)`), complete test suites,
and real execution of the client in a window.

---

## 2. Problem and goals

### 2.1 Bot difficulty

- **Problem:** bots had a single/fixed behavior; the player could not adjust the challenge.
- **Goal:** allow choosing **Easy / Medium / Hard** from the UI, with a sensible default
  value (Medium), persistence between sessions, and correct synchronization over the network (determinism).

### 2.2 Color palette

- **Problem:** only 8 colors; with 8 rooms, any color duplication forced reassignment,
  and there was little visual variety for customization.
- **Goal:** expand to **16 colors** while keeping:
  - indices **0–7 unchanged** (compatibility with existing saves, replays, hashes, and matches);
  - a clear separation between the **room/player limit (8)** and the **color limit (16)**;
  - **unchanged network packet size** (colors in a 4-bit field per room).

### 2.3 BOT DIFFICULTY on the initial SETTINGS screen

- **Problem:** bot difficulty could only be adjusted inside `MATCH SETTINGS`
  (lobby/match); on the initial SETTINGS screen, there was no access to it.
- **Goal:** expose `BOT DIFFICULTY` on the main SETTINGS panel, linked to the **same**
  persisted preference (`Settings.BotDifficulty` → `MatchPreferences`), applying to
  local matches and `--demo`, without requesting extra confirmation.

### 2.4 Title music in the menu and lobby

- **Problem:** the `TitleSong` music
  (`Audio/Sound/intro/Frog Smashers_Title Song 1.ogg`, `TitleScreen` scene) was only started
  by the cinematic (~20.8s) and was **suspended** when entering the main menu
  (`CinematicPlayer.Stop()` → `StopTitleMusic()`), with nothing reconnecting it; on the
  `--no-intro` path it never even started. In addition, the intro ignored `TITLE VOLUME`.
- **Goal:** title music plays on the **main menu** (including via `--no-intro`) **and in the
  lobby** (local/online), continues to be cut only when entering a match, and respects `TITLE VOLUME`
  also in the intro.
- **v1.2 adjustment:** in the original lobby, the track was cut in `LobbyController.Open()` (the lobby scene has
  `"Audio": []`). At the user's request, the lobby now keeps/resumes the title music.

### 2.5 RANDOM, Training, and logo (v1.9)

- **Problem:** in Training, the arena right arrow could appear stuck; `YOUR COLOR` did not show
  the fixed/drawn color name. In RANDOM, there was no choice of round count or
  music source. In the logo, the “+” sat inside an extended bar on the **REBUILT** plaque.
- **Goal:** fix the Training cycle; display the 16 color names; create the RANDOM page with
  `ROUNDS`, `SOUND`, and `START RANDOM`; and leave the “+” floating on transparency, to the right of
  **REBUILT**, without changing the rest of the artwork or its geometry.

### 2.6 Out of scope

- New game modes, new maps, or gameplay changes beyond bot difficulty.
- Changes to the bot algorithm beyond the difficulty parameter.
- New NuGet dependencies.

---

## 3. Functional requirements

### 3.1 Bot difficulty

| ID | Requirement |
|---|---|
| FR-BOT-01 | The system offers 3 levels: `Easy`, `Medium`, `Hard` (enum `BotDifficulty`). |
| FR-BOT-02 | The level is selectable in the match-configuration UI **and on the initial SETTINGS screen** (see §3.4). |
| FR-BOT-03 | The default is **Medium** when no preference has been saved. |
| FR-BOT-04 | The chosen level persists in `ClientSettings` between sessions. |
| FR-BOT-05 | The value flows `ClientSettings → MatchSetup → GameRules` and enters the configuration hash (determinism over network/replay). |
| FR-BOT-06 | Bots respect the level (reaction/precision parameters per difficulty). |

### 3.2 Color palette (8 → 16)

| ID | Requirement |
|---|---|
| FR-COR-01 | The palette now has 16 colors: indices 0–15. |
| FR-COR-02 | Indices **0–7 do not change** in value or order (compatibility). |
| FR-COR-03 | New colors, in this order: lilac (8), purple (9), dark blue (10), white (11), yellow (12), brown (13), beige (14), **cyan (15, last)**. |
| FR-COR-04 | The limit is centralized in `GameRules.MaxColors = 16`; color validations use `< MaxColors`. |
| FR-COR-05 | Slots/rooms remain limited to **8**; colors are values from 0–15 per slot. |
| FR-COR-06 | In the lobby, cycling the color advances through the complete palette and returns to the start; free colors are found without duplication (unless `SharedColors`). |
| FR-COR-07 | The network packs the color in **4 bits** per room (0–15) — **packet size unchanged**. |
| FR-COR-08 | Snapshots (`World`) accept and restore colors 0–15, rejecting out-of-range values. |

### 3.4 BOT DIFFICULTY on the initial SETTINGS screen (v1.1)

| ID | Requirement |
|---|---|
| FR-SET-01 | The main SETTINGS panel displays the row `BOT DIFFICULTY: EASY/MEDIUM/HARD` (id `bot-difficulty`), right below `TITLE VOLUME`. |
| FR-SET-02 | ←/→ (and Enter) cycle `Easy → Medium → Hard` via `MatchPreferences.ChangeBotDifficulty` and **persist** to `Settings.BotDifficulty` (`settings.json`), applying to local matches and `--demo`. |
| FR-SET-03 | In an online lobby as a non-host, the row appears disabled with `HOST ONLY` (match difficulty belongs to the host); the row in the lobby's `MATCH SETTINGS` is **kept**. |

### 3.5 Title music in the menu and lobby (v1.1; lobby in v1.2)

| ID | Requirement |
|---|---|
| FR-AUD-01 | When entering the main menu, the title music (`TitleSong` from the `TitleScreen` scene) plays on a loop — including on the `--no-intro` path. |
| FR-AUD-02 | The track is cut in a **match** (`ShowMatch`); in the **lobby** it continues/resumes (`Lobby.Open` calls `PlayTitleMusic()`); when returning to the main menu, it is reconnected. *(v1.2: lobby included)* |
| FR-AUD-03 | `PlayTitleMusic()` is idempotent: if the music is already playing, it neither restarts nor duplicates the instance. |
| FR-AUD-04 | `TITLE VOLUME` is respected also in the cinematic intro: `SceneAnimationPlayer.ResolvePose` multiplies the volume by `audio.TitleVolume`. |
| FR-AUD-05 | With no audio hardware (e.g., `ALSOFT_DRIVERS=null`), the game starts without exceptions — the music is simply silenced. |

### 3.7 RANDOM, Training, and logo (v1.9; RANDOM expanded in v1.10)

| ID | Requirement |
|---|---|
| FR-RND-01 | On the main menu, selecting **RANDOM** opens the page titled **RANDOM** with three rows: `ROUNDS`, `SOUND`, and `START RANDOM`. |
| FR-RND-02 | `ROUNDS` cycles with ←/→ in the order **RANDOM → 1 → 2 → 3 → RANDOM**; the default when opening the game is **RANDOM**. |
| FR-RND-03 | `ROUNDS: RANDOM` uniformly draws 1, 2, or 3 rounds for each match; fixed values use exactly 1, 2, or 3. |
| FR-RND-04 | `SOUND` toggles between **DEFAULT** (default; the drawn arena's own music) and **RANDOM** (eligible music from any arena). |
| FR-RND-05 | `START RANDOM` starts the match with the current choices; an invalid enum/cycle is rejected by the Client/Core resolutions. |
| FR-RND-06 | *(v1.10)* Random matches with more than one round draw **Timed** normally; each Timed round lasts `180 / MatchRounds` seconds (1 = 180s; 2 = 90s each; 3 = 60s each), and the match only resolves on the final round. Only **Crews** remains restricted to one round, as it resolves through its own bouts. *(Replaces the v1.9 rule, which excluded Timed/Crews in multi-round.)* |
| FR-RND-07 | After a RANDOM match, **ANOTHER RANDOM** reuses `RandomRounds` and `RandomSound`; a `RANDOM` rounds choice is drawn again for the new match. |
| FR-RND-08 | *(v1.10)* The RANDOM generator's scenario pool includes `Role == Arena` **and** `Role == Showdown` stages, drawn uniformly. When the drawn stage is Showdown, `GameRules.Showdown = true` (except in Crews, which ignores the flag by construction). The regular rotation (`ArenaRotation.Available`) and Training do not change. |
| FR-RND-09 | *(v1.10)* RANDOM matches with **Points** scoring draw the score target (`WinScore`) uniformly from **1 to 30** — the same numeric range that `MATCH SETTINGS`' `ROUND TARGET` cycles via `Wrap(..., 31)`; the value `0/AUTO` is never drawn. Stocks/Timed keep `WinScore = 0`. |
| FR-TRN-01 | In Training, arena-cycle position 0 means **RANDOM** and positions 1..N mean the enabled arenas; the right arrow advances cyclically without getting stuck. |
| FR-TRN-02 | If the current arena is disabled/unknown, it is treated as the RANDOM position; the right arrow selects the first enabled arena. |
| FR-TRN-03 | `YOUR COLOR` displays the name of the 16 colors (e.g., `OLIVE`, `BLUE`, `CYAN`) and `RANDOM` when the color is drawn. |
| FR-LOGO-01 | The main logo is **Frog Smashers Rebuilt +**: the “+” sits loose on transparency, to the right of **REBUILT**, without the plaque's bar extension. |
| FR-LOGO-02 | The fix preserves the 258×176 texture and every pixel outside the former bar/“+” footprint; only the bar is restored to the original background. |
| FR-LOGO-03 | The `.xnb` and the content manifest are regenerated/verified after changing the source PNG. |

### 3.8 Non-functional requirements

| ID | Requirement |
|---|---|
| NFR-01 | Clean Release build: **0 errors and 0 warnings** (`dotnet build -c Release`). |
| NFR-02 | All test suites pass (Core/Network, Client, GGCS, Updater). |
| NFR-03 | The client starts in a window and renders without runtime exceptions. |
| NFR-04 | No heavy allocations in the game loop (`Update`/`Draw`) — only constants and lookups. |
| NFR-05 | No new NuGet dependency. |

---

## 4. Technical decisions

### 4.1 Append-only palette
New colors are **appended to the end** of the list. This preserves indices 0–7 and,
consequently, saves, replays, snapshots in the already-covered corefaixa range, and deterministic hashes
of previous matches.

### 4.2 Centralized limit: `GameRules.MaxColors`
Previously, the color limit was coupled to the number of rooms (`> 7` / `% 8`). `GameRules.MaxColors` was created
(now **16**), and all **color** validations/cycles started using it,
while **room/team** limits remained at 8. This prevents false positives in future audits
(e.g., `Range(0, 8)`, team `% 8`, and `MaxPlayers` are slot limits, not color limits).

### 4.3 Network in 4 bits per room (no packet growth)
- `LobbyCpuCommand`: color with shift `room * 4` and mask `0xF`; teams remain at 3 bits.
- `LobbyFrame` (`LobbyRosterCommand`): per-room detail = color (bits 0–3) + team (bits 4–6) +
  `spawned` (bit 7). Packet sizes **do not change**.
- 4 bits represent exactly 0–15; therefore cyan (15 = `0xF`) fit the current format
  without any layout change.


### 4.4 Difficulty as part of the immutable configuration
`BotDifficulty` was added as a `GameRules` property, validated in the constructor
(`Enum.IsDefined`) and included in `WriteConfiguration` (configuration hash). Thus, all
peers agree on the difficulty — a condition for determinism in network, replay, and rollback.

### 4.5 BOT DIFFICULTY in SETTINGS: same preference, two entry points
The new row in `PersonalRows()` (`MenuController.Settings.cs`) does **not** create a parallel
configuration: it reads/writes the same `Setup.Preferences.BotDifficulty` used in `MATCH SETTINGS`
(`MenuController.Match.cs`) and persists to `Settings.BotDifficulty` on change (with extra synchronization
in `FrogGame.WriteSettings`). Since the effective difficulty of an online match comes from the host
(`GameRules` in the hash), the row becomes `HOST ONLY` for online guests — the same pattern as
`ReturnToLobby`.

### 4.6 RANDOM: session options resolved at match start (v1.9; expanded in v1.10)
Menu choices live in the Client (`RandomOptions`/`RandomRoundsChoice`/`RandomSoundChoice`), following the pattern of Training's adjustable rows. `ROUNDS` uses the explicit cycle `Random → One → Two → Three`; `SOUND` toggles `Default ↔ Random`. The `FrogGame.RandomRounds` and `FrogGame.RandomSound` properties store the session selection, so `START RANDOM` and `ANOTHER RANDOM` call the same `StartRandom(device)` without requiring re-confirmation of the values.

During generation (`RandomMatchGenerator.Generate`), `matchRounds` enters `GameRules.MatchRounds` and is validated (`>= 1`). In v1.9, since `MatchState.AdvanceRound` advanced Points/Stocks by `MatchRounds` but ended Timed after one round, matches with more than one round excluded Timed/Crews. In **v1.10**, `AdvanceRound` was generalized: the special Timed branch is gone, and every scoring advances `RoundNumber` up to `MatchRounds`, resolving by `TotalScore` only on the final round (a tie breaks in the pre-existing extra Showdown round). `PickScoring` therefore draws Timed at any round count, and only **Crews** (which resolves through its own bouts) remains one-round only. The Timed 180-second budget is split across the rounds in the generator (`RoundTimeSeconds = 180 / matchRounds`); within-round expiry/overtime stays in `ExpireTimedRound`. Two more draws joined in v1.10: the generator's scenario pool now includes `Role == Showdown` (outside `ArenaRotation.Available`, so Training and the regular rotation are unchanged), setting `GameRules.Showdown` when the drawn stage is Showdown (except in Crews, where `MatchState` ignores the flag); and Points matches draw `WinScore` from 1–30, the same numeric range `MATCH SETTINGS`' `ROUND TARGET` cycles (`Wrap(WinScore + amount, 31)`), never drawing `0/AUTO`.

Music is separated into `RandomMusicMode`: `Default` draws only from the chosen arena's eligible tracks; `Random` draws from any arena's eligible tracks. Eligibility reuses the audio layer's rule (active, `PlayOnAwake`, loop/music, no intros or `FlyLoop`, no Showdown), with path deduplication and ordering. Without an override, the audio layer continues playing the arena's own `PlayOnAwake` sources.

### 4.7 Training: explicit RANDOM position in the arena cycle (v1.9)
`TrainingOptions.ChangeArena` now treats positions as `0 = RANDOM` and `1..N = enabled arenas`. A disabled or unknown arena is not in `ArenaRotation.Available(maps)`, so its index yields the RANDOM position; advancing goes to the first enabled arena and never looks stuck. Displayable names were centralized in `PlayerPalette.ColorNames`, in the same order as `Colors`; `PlayerPalette.Name` returns `RANDOM` for the sentinel/invalid value.

### 4.8 Logo: remove the bar, preserve the “+” (v1.9)
The previous round had extended **REBUILT**'s gray plaque and drawn the “+” over it. The fix compared the current PNG with the pre-“+” backup (`logo_rebuilt.orig.png`): the 629 outer pixels were only the `454545`/`1E1E1E` extension, while the 104 “+” footprint pixels were over transparency in the original. The `.build/checks/fix_logo_plus.py` script restored the original plaque outside the footprint and kept the “+”'s ring/outline and pink fills, preserving 258×176. Thus, the sign's center has 7 transparent px after the plaque's original edge (x=198 → ring at x=206), sitting “loose” and close to **REBUILT**. The with-bar version was preserved at `.build/checks/logo_rebuilt.plus-bar.png`.

### 4.9 Title music: reconnect on the menu, not in the cinematic (and keep it in the lobby — v1.2)
The root cause was one of **lifecycle**: the intro started the music (~20.8s) and `CinematicPlayer.Stop()`
suspended it when handing control to the menu, with nobody reconnecting it (and `--no-intro` never started it).
The minimal fix is to call `Audio.PlayTitleMusic()` in `FrogGame.MainMenu()` right after
`Menus.ShowMain()` — the single point through which the end of the intro, the skip, the connection cancellation,
and the return to the menu all pass. The cut on entering a match was kept; the `titleMusic != null` guard
in `PlayTitleMusic()` makes the call idempotent. In the intro, `ResolvePose` now multiplies by
`audio.TitleVolume`, aligning the `TITLE VOLUME` slider with the pre-existing menu behavior
(`Audio.PlayTitleMusic` uses `source.Volume * Volume * TitleVolume`).
**v1.2:** `LobbyController.Open()` swapped `StopTitleMusic()` for `PlayTitleMusic()` — since `Open()`'s
`Audio.Reset()` does not touch `titleMusic` and `PlayTitleMusic()` is idempotent, the track
continues from the menu into the lobby without restarting, and is reconnected when returning to the lobby after a match.
The lobby scene (`Audio: []`) adds no duplicate source.

---

## 5. Final palette (16 colors)

Defined in `src\Client\Presentation\PlayerPalette.cs` (`PlayerPalette.Colors`):

| # | Color | RGB | Note |
|---|---|---|---|
| 0 | Original olive | (170, 176, 88) | Kept |
| 1 | Original grayish purple | (133, 104, 132) | Kept |
| 2 | Original pink | (242, 158, 158) | Kept |
| 3 | Original red | (206, 9, 19) | Kept |
| 4 | Original gray | (89, 89, 89) | Kept |
| 5 | Original light gray | (183, 187, 177) | Kept |
| 6 | Original orange | (255, 181, 77) | Kept |
| 7 | Original blue | (64, 178, 216) | Kept |
| 8 | Lilac | (153, 50, 150) | New |
| 9 | Purple | (128, 64, 128) | New |
| 10 | Dark blue | (42, 42, 165) | New |
| 11 | White | (255, 255, 255) | New |
| 12 | Yellow | (255, 215, 0) | New |
| 13 | Brown | (165, 42, 42) | New |
| 14 | Beige | (210, 180, 140) | New |
| 15 | **Cyan** | (0, 255, 255) | **New — last color** |

The corresponding displayable names live in `PlayerPalette.ColorNames`, in the same order:
`OLIVE`, `GRAYISH PURPLE`, `PINK`, `RED`, `GRAY`, `LIGHT GRAY`, `ORANGE`, `BLUE`, `LILAC`,
`PURPLE`, `DARK BLUE`, `WHITE`, `YELLOW`, `BROWN`, `BEIGE`, `CYAN`. In Training, the random
sentinel is displayed as `RANDOM`.

How to use: in the lobby, when cycling the frog's color forward, **cyan (15)** comes after
**beige (14)**; advancing again returns to the start (olive, 0).

---

## 6. Architecture and flow

### 6.1 Bot difficulty

```
UI (match configuration)
  → ClientSettings (local persistence)
  → MatchSetup
  → GameRules.BotDifficulty (Core, immutable, enters the hash)
  → LobbyBots / simulation (per-level behavior)
```

### 6.2 BOT DIFFICULTY in SETTINGS and title music (v1.1; lobby in v1.2)

```
SETTINGS (initial screen)
  PersonalRows(): "bot-difficulty" ──► Preferences.ChangeBotDifficulty (±1, modulo 3)
                                      └─► Settings.BotDifficulty (settings.json)
  Disabled with "HOST ONLY" if Online.Lobby != null && !IsHost

Main menu and lobby
  FrogGame.MainMenu() ──► Menus.ShowMain() ──► Audio.PlayTitleMusic()
  LobbyController.Open() ────────────────────► Audio.PlayTitleMusic() (idempotent; reconnects after a match)
                                                 └─► TitleSong (loop, Volume × TitleVolume)
  Kept cut: ShowMatch() (match) ─────────────► Audio.StopTitleMusic()
Cinematic intro
  SceneAnimationPlayer.ResolvePose(): volume × audio.Volume × audio.TitleVolume
```

### 6.3 Colors

```
PlayerPalette.Colors[16]                  (Client — rendering)
        ▲
GameRules.MaxColors = 16                  (Core — single limit)
        ▲
Validations: GameRules, World.SetLobbySlot, World.Snapshot (restore)
        ▲
Network (4 bits/room): LobbyFrame, LobbyCpuCommand
        ▲
Lobby: LobbyRoster (ValidPlayer, Edit, SetPlayers), LobbySimulation
       (free-color search, ColorStep), LobbyPresentation, LobbyController
```

The sprite shader (`SelectiveColorReplace`) replaces only the frog body's pixels;
the outline remains, so white and brown stay legible.

### 6.4 RANDOM, Training, and logo (v1.9; RANDOM expanded in v1.10; MODIFIERS in v1.11)

```text
Main menu ── RANDOM ──► RANDOM page
                          ├─ ROUNDS: RANDOM → 1 → 2 → 3
                          ├─ SOUND: DEFAULT ↔ RANDOM
                          ├─ MODIFIERS: DEFAULT ↔ RANDOM (v1.11)
                          └─ START RANDOM
                               │
FrogGame.StartRandom(device) ──┤ ResolveRounds(RandomRounds)
                               ├─► RandomMatchGenerator.Generate(..., matchRounds, RandomMusicMode, RandomModifiersMode)
                               └─► GameRules.MatchRounds + arena MusicPath/audio
                                    (v1.10: Timed = 180/rounds per round; Arena+Showdown pool;
                                     Points draws WinScore 1–30)

After the match: ANOTHER RANDOM ──► reuses the session's RandomRounds/RandomSound/RandomModifiers

Training
  TrainingOptions.ChangeArena: position 0 = RANDOM; 1..N = enabled arenas
  PlayerPalette.Name(ColorIndex): color name or RANDOM

Logo
  MenuRenderer (Main screen) ──► Textures/Sprites/logo_rebuilt (258×176)
                                 └─ loose “+” on transparency to the right of REBUILT
```

---

## 7. Changed files

### 7.1 Bot difficulty
- `src\Core\GameRules.cs` — `BotDifficulty` enum, immutable property, validation, and hash writing.
- `src\Client\...` (settings/setup) — persistence in `ClientSettings` and passing via `MatchSetup`.
- `src\Network\LobbyBots.cs` — bot simulation consumes the level.

### 7.2 Color palette (8 → 15 → 16)
- `src\Client\Presentation\PlayerPalette.cs` — new colors at the end of the list (append-only).
- `src\Core\GameRules.cs` — `MaxColors = 16`; validation `color is < 0 or >= MaxColors`
  (the `Colors` array still has 8 **slots**).
- `src\Core\World.Match.cs` — `SetLobbySlot` validates against `MaxColors`.
- `src\Core\World.Snapshot.cs` — restore rejects `ColorIndex >= MaxColors`.
- `src\Network\LobbyCpuCommand.cs` — color in 4 bits (`room * 4`, `& 0xF`).
- `src\Network\LobbyFrame.cs` — per-room detail: color 0–3, team 4–6, spawned bit 7; `IsValid` adjusted.
- `src\Network\LobbyRoster.cs` — `ValidPlayer`, `SetPlayers`, `Edit`/`ChangeCpu` use `MaxColors`.
- `src\Network\LobbySimulation.cs` — free-color search and `ColorStep` modulo `MaxColors`
  (teams remain modulo `MaxPlayers`).
- `src\Client\Game\LobbyPresentation.cs` — presented free color uses `MaxColors`.
- `src\Client\Game\LobbyController.cs` — out-of-colors warning uses `MaxColors`.
- `src\Tests\SnapshotCoverageTests.cs` — colors generated with `% GameRules.MaxColors`
  (covers 0–15 automatically).
- `src\Tests\CpuSimulationTests.cs` — obsolete invalid command removed; `configure` with `6u << 28`.

> Audit note: remaining uses of `8`/`% 8`/`MaxPlayers` refer to **rooms and teams**
> (correct) — not colors. There is no hardcoded `% 15`; everything goes through `MaxColors`.

### 7.3 BOT DIFFICULTY on the initial SETTINGS screen and title music (v1.1; lobby in v1.2)
- `src\\Client\\FrogGame.cs` — `MainMenu()` calls `Audio.PlayTitleMusic()` after `Menus.ShowMain()`
  (line 415); cuts in `ShowMatch()` kept.
- `src\\Client\\Animation\\SceneAnimationPlayer.cs` — `ResolvePose()` multiplies the volume by
  `audio.TitleVolume` (line 224).
- `src\\Client\\Screens\\MenuController.Settings.cs` — new `bot-difficulty` row in
  `PersonalRows()` (lines 39–52): cycles via `ChangeBotDifficulty`, persists to
  `Settings.BotDifficulty`, `HOST ONLY` for online non-hosts.
- `src\\Client\\Game\\LobbyController.cs` — **v1.2:** `Open()` calls `PlayTitleMusic()` instead of
  `StopTitleMusic()` (line 53), keeping the track in the local/online lobby.

### 7.4 RANDOM, Training, and logo (v1.9; RANDOM expanded in v1.10; MODIFIERS in v1.11)
- `src\\Client\\Game\\RandomOptions.cs` — `RandomRoundsChoice`, `RandomSoundChoice`,
  `RandomModifiersChoice` (v1.11), `RANDOM → 1 → 2 → 3` cycle, sound and modifier toggles,
  labels/samples, and resolution to rounds/`RandomMusicMode`/`RandomModifiersMode`.
- `src\\Client\\Screens\\MenuController.Pages.cs` — RANDOM page with `ROUNDS`, `SOUND`,
  `MODIFIERS` (v1.11, below `SOUND`), and `START RANDOM`; the end screen keeps
  `ANOTHER RANDOM` reusing the session.
- `src\\Client\\FrogGame.cs` — `RandomRounds`/`RandomSound`/`RandomModifiers` properties
  (v1.11; default `Random`, preserving the previous draw) and `StartRandom(device)`
  resolving rounds/music/modifiers for the session.
- `src\\Client\\Screens\\MenuController.cs` / `MenuRenderer.cs` — RANDOM page opening/action,
  `RANDOM` title, and logo drawing on the main screen.
- `src\\Core\\RandomMatch.cs` — `RandomMusicMode`, `RandomModifiersMode` (v1.11),
  `matchRounds`/`musicMode`/`modifiersMode` parameters, validation, and per-arena/global music
  selection; **v1.10:** Arena+Showdown scenario pool with `GameRules.Showdown` set outside
  Crews, `WinScore` drawn from 1–30 in Points, and `RoundTimeSeconds = 180 / matchRounds` in
  Timed (multi-round excludes only Crews); **v1.11:** `DEFAULT` uses the standard set
  (`modifiers: null` → `GameModifiers.Default`) and `RANDOM` keeps the existing
  `PickModifiers` (the parameter's default is `Random`, so older calls are unchanged).
- `src\\Core\\MatchState.cs` — **v1.10:** generalized `AdvanceRound` (no special Timed branch):
  every scoring advances by `MatchRounds` and resolves by `TotalScore` on the final round,
  with the extra Showdown round on a tie.
- `src\\Client\\Game\\TrainingOptions.cs` — arena cycle with position 0 = RANDOM and handling of
  disabled/unknown maps.
- `src\\Client\\Presentation\\PlayerPalette.cs` — `ColorNames` for the 16 colors and `Name()` with `RANDOM` fallback.
- `src\\Content\\Textures\\Sprites\\logo_rebuilt.png` + `src\\ContentBuild\\Textures\\Sprites\\logo_rebuilt.xnb`
  — loose “+” with no bar; asset recompiled and manifest regenerated (**717 assets**; `.xnb` hash:
  `cbbd72278b34344f683b761bac6eb70f2f73fcae5aaaf8ab2066c6965465aab1`).
- Tests: `src\\Client.Tests\\RandomOptionsTests.cs` (rounds cycle, sound toggle/labels/
  resolution and, since v1.11, the same for modifiers),
  `src\\Client.Tests\\TrainingOptionsTests.cs`, and
  `MatchTests.RandomMusicModes()`/`RandomMatchRoundsChoice()` in `src\\Tests\\MatchTests.cs`
  (v1.11: `DEFAULT` modifiers always equal to `GameModifiers.Default`, `RANDOM` varying across
  matches, and invalid-mode rejection);
  registrations in `src\\Client.Tests\\Program.cs` and `src\\Tests\\Program.cs`.

---

## 8. Acceptance criteria and validation

| Criterion | Method | Result |
|---|---|---|
| Clean build | `dotnet build -c Release` | ✅ 0 warnings, 0 errors |
| Core/Network tests | `FrogSmashers.Tests` | ✅ PASS — **115,773 checks** (v1.10) |
| Client tests | `FrogSmashers.Client.Tests` | ✅ PASS — **3,175 checks** |
| GGCS tests | `GGCS.Tests` | ✅ PASS — 132,450 checks |
| Updater tests | `FrogSmashers.Updater.Tests` | ✅ PASS — 77 checks |
| Color 8–15 round-trip | `SnapshotCoverageTests` (`% MaxColors`), lobby/CPU codec | ✅ Covered by the suites |
| Real execution | `Client.Automation` in a window (120 frames) | ✅ No exceptions (`"Error": null`), capture in `.build/checks/client-checks/` |
| Initial SETTINGS (v1.1) | `Client.Automation --no-intro --input-script` (Down×3, Enter, Down×2, Right) | ✅ `Page:"Settings"`, `BOT DIFFICULTY: HARD`, `BotDifficulty: 2`, capture in `.build/checks/settings-capture.png` |
| Title music (v1.1) | Real run `--no-intro` with `ALSOFT_DRIVERS=null` | ✅ Audio initialized (`basic stereo, 48000 Hz`) with no exceptions; audible confirmation requires a machine with speakers |
| Lobby with music (v1.2) | `Client.Automation --no-intro --input-script` (Enter → lobby) | ✅ `Page:"Seats"`, `LobbyTick: 150`, `"Error": null`, capture in `.build/checks/lobby-capture.png` |
| RANDOM/Training/logo (v1.9) | `build_content.py` (incremental + `--manifest-only` + `--verify`), builds, Core/Client suites, and 8s/15s smoke runs | ✅ **717 assets** verified; Core **115,576**, Client **3,175**, GGCS **132,450**, Updater **77**; the game started and shut down cleanly in the smoke run |
| Expanded RANDOM (v1.10) | `dotnet build -c Release`, Core/Client/GGCS/Updater suites, and a real smoke run | ✅ 0 warnings/errors; Core **115,773**, Client **3,175**, GGCS **132,450**, Updater **77**; Timed appears in multi-round (180/rounds per round), Showdown is drawable with `Showdown=true` outside Crews, and Points draw `WinScore` 1–30 |

### Relevant test cases
- `GameRules` rejects color `>= MaxColors` and accepts 15 (cyan).
- Snapshot/`Restore` rejects `ColorIndex` outside 0–15.
- `LobbyFrame`/`LobbyCpuCommand` round-trip every color (incl. 15/`0xF`).
- The lobby color cycle visits all 16 colors and returns to the start.
- Invalid difficulty (undefined enum) is rejected in the `GameRules` constructor.
- (v1.1) Initial SETTINGS: navigating to `BOT DIFFICULTY` and cycling with Right changes the value and persists it.
- (v1.1) Title music: entering the main menu (including `--no-intro`) starts the track; entering a match cuts it.
- (v1.2) Lobby: opening the lobby keeps/resumes the title track (local and online); a match still cuts it.
- (v1.9) RANDOM: opening the page shows `ROUNDS: RANDOM` and `SOUND: DEFAULT`; ←/→ cycle in both directions; fixed rounds resolve to 1/2/3 and `RANDOM` draws 1–3.
- (v1.9) RANDOM: `DEFAULT` uses only the drawn arena's music; `RANDOM` can use music from any arena; an invalid music mode is rejected.
- (v1.9, revised in v1.10) Multi-round RANDOM: in v1.9 no multi-round result used Timed/Crews; in v1.10 only Crews is excluded in multi-round, Timed lasts `180/rounds` per round, and the match resolves on the final round.
- (v1.10) RANDOM: Timed is drawn with 2 and 3 rounds, with `RoundTimeSeconds = 90/60`; a real two-round Timed match advances to round 2 and only ends after the final round.
- (v1.10) RANDOM: the Showdown stage can be drawn (`GameRules.Showdown = true` outside Crews) and the match starts in Showdown mode; the regular arena rotation does not include Showdown.
- (v1.10) RANDOM: Points results draw `WinScore` in 1–30; Stocks/Timed keep `WinScore = 0`.
- (v1.9) Training: cycling the arena rightward from RANDOM/disabled selects the first enabled arena and traverses all of them without getting stuck.
- (v1.9) Training: all 16 colors have a unique name in `ColorNames`; a random value is displayed as `RANDOM`.
- (v1.9) Logo: outside the “+” footprint, the PNG is identical to the pre-“+” backup; 258×176 geometry and the PNG round-trip validated.

---

## 9. Risks and limitations

- **Mixed network (old × new builds):** peers with the old palette may truncate the color's 4th bit
  (values 8–15 would become 0–7). All peers are recommended to use compatible builds.
- **“Out of colors” warning in the lobby:** with 8 rooms and 16 colors, the exhaustion condition is
  practically unreachable in normal matches — acceptable behavior, kept for correctness.
- **Intro screen:** the opening animation uses fixed colors (red/olive/gray); the new colors
  appear in the lobby/match selector.
- **Disk (C:):** low free space (~0.84 GB observed) — avoid large `restore`/reinstalls.
- **Inaudible audio in CI/hardware-less sessions (v1.1):** with `ALSOFT_DRIVERS=null` the music is silenced
  with no exceptions; audible confirmation of the menu track requires testing on a machine with audio output.
- **Offscreen on Windows (v1.1):** the harness's `--offscreen` fails to create an OpenGL context on Windows
  (`NoSuitableGraphicsDeviceException`); visual validation was done in a real window.
- **Main-menu music bug — INVESTIGATION CLOSED, FIX NOT APPLIED (v1.3):** despite
  v1.1/v1.2, the main-screen symptom was reported by the user again and the cause was **not
  proven** in this round. Nothing was edited in `.cs` before closing; **do not treat the item
  as “fixed”** until an instrumented reproduction points to the real path (details in §11).
- **Spawn bug — CLOSED (already fixed):** treated as resolved by the user; do not reopen without
  a new reproducible report. `LobbyController.JoinOrSpawn` was not changed in this round.
- **MGCB shader in this environment (v1.9):** the incremental content rebuild failed only on
  `Sprite.fx`/`Distortion.fx` because `libmojoshader_64.dll` is unavailable; the logo was rebuilt and the
  manifest regenerated/verified. Existing shader `.xnb` files were not changed.
- **RANDOM choices not persisted to disk:** `RandomRounds`/`RandomSound` live in the client session;
  restarting the game resets them to `RANDOM`/`DEFAULT`. There is no impact on `GameRules` except
  after the match is generated.

---

## 10. Summary: what was done

1. **Bots with difficulty (3 levels):** persistent, deterministic configuration created,
   from the menu through to `GameRules`, with a Medium default.
2. **Palette 8 → 15 colors:** lilac, purple, dark blue, white, yellow, brown, and beige added,
   with the centralized `MaxColors` limit and the network migrated to 4 bits/room (same-size packet).
3. **Palette 15 → 16 colors:** **cyan `(0,255,255)`** added as the last color (index 15),
   requiring only appending the entry and raising `MaxColors` to 16 — no other limit needed to change.
4. **Complete validation at each step:** clean build, 4 green test suites, and the client run
   in a window with a capture, with no exceptions.
5. **BOT DIFFICULTY on the initial SETTINGS screen (v1.1):** new `bot-difficulty` row in `PersonalRows()`,
   linked to the same persisted preference, with `HOST ONLY` for online guests; validated by
   automation (`Client.Automation`) with a capture of the panel showing `BOT DIFFICULTY: HARD`.
6. **Title music on the main menu (v1.1):** `FrogGame.MainMenu()` now calls
   `Audio.PlayTitleMusic()` (idempotent, respects `TITLE VOLUME`), and the intro now respects
   `TITLE VOLUME` in `SceneAnimationPlayer.ResolvePose`; the match cut was kept.
7. **Title music in the lobby (v1.2):** `LobbyController.Open()` now calls
   `PlayTitleMusic()` instead of cutting it — the track continues from the menu into the local/online lobby and is
   reconnected when returning to the lobby after a match.
8. **v1.3 closure (no code):** spawn bug treated as already fixed (not reopened) and
   investigation of the main-menu music bug closed with no proven cause and **no fix
   applied** — see §11 before reopening.
9. **v1.4 music reversal (at the user's request):** the 7 AI-generated tracks and the
   generator `scripts/gen_music.py` deleted; the v1.1/v1.2 calls reverted in the menu/lobby/intro;
   slots disabled in the map/`TitleScreen` JSONs and the `content.json` manifest regenerated
   (`build_content.py --manifest-only` + `--verify`). Spawn was not touched.
10. **Configurable RANDOM (v1.9):** page with `ROUNDS: RANDOM` by default (cycling to 1, 2, 3),
    `SOUND: DEFAULT` by default (toggling to random music from any arena), `START RANDOM`, and
    reuse in `ANOTHER RANDOM`; multi-round mode respects `MatchRounds` without Timed/Crews.
11. **Fixed Training (v1.9):** arena-cycle position 0 is RANDOM, disabled maps do not
    stick the right arrow, and `YOUR COLOR` displays the 16 color names.
12. **Final logo (v1.9):** plaque bar removed, loose “+” to the right of **REBUILT**, PNG
    recompiled to `.xnb`, manifest verified, and the game tested for 15s at the user's request.

---

## 11. Closure record — spawn and main-menu music bugs (v1.3)

> Administrative update of 12/15/2026. **No `.cs` file was edited in this step** and
> no build/test was re-run: this section only records the state of the investigation.

### 11.1 Spawn bug — CLOSED (already fixed)

- Treated as already fixed by the user. Do not reopen without a new reproducible report.
- In this round, `LobbyController.JoinOrSpawn` was **not touched** (read only).

### 11.2 Main-screen music bug — INVESTIGATION CLOSED WITH NO FIX

- **Reported symptom:** the main-screen music was again reported as incorrect after
  v1.1/v1.2 (no audible reproduction is attached to this record).
- **Static chain confirmed by a full read of the current code (no editing):**
  `FrogGame.MainMenu()` → `Match.StartMenuBackground()` (`mapOrder:[1]` = the `2DownSmash` map) →
  `MatchController.ResetPresentation()`: `audio.Reset()` and **then**
  `audio.TitleBackground = IsMenuBackground`, followed by `SetMusicOverride(...)` →
  `Menus.ShowMain()` → `Audio.PlayTitleMusic()`. The `!(TitleBackground && s.Music)` filter in
  `Audio.Ambient()` should block the stage's music behind the menu.
- **Build content confirmed:** map `[1]` = `2DownSmash` with `DownSmash Drive.ogg`
  (`Music=True, PlayOnAwake=True`); `TitleScreen` scene with `Frog Smashers_Title Song 1.ogg`
  (`Active=True, PlayOnAwake=False` — exactly the track `PlayTitleMusic` selects); `Lobby` scene
  with no audio. Builds/copies in `.build` newer than the sources — no evidence of a stale build
  of **that** EXE (which EXE the user ran was not confirmed).
- **Ruled out by reading:** `SceneAnimationPlayer.PlayInitialSounds()` is only reached via
  `CinematicPlayer` (intro/outro/join) — the menu background does not pass through it.
- **Not proven (therefore nothing was edited):** the concrete cause of the symptom — open candidates include
  (a) a late `Reset()`/`Close()` between `StartMenuBackground()` and the first
  `Ambient()` zeroing `TitleBackground`; (b) a residual `MusicOverridePath` (not cleared by `Close()`)
  leaking from Random mode into the menu; (c) running a different EXE than the build in `.build`.
- **Conclusion:** investigation closed at the user's request. **Do not declare it “fixed”** — to
  reopen, first instrument with file logging in `PlayTitleMusic`/`Ambient`/`Reset`/
  `SetMusicOverride`, reproduce with `--no-intro`, and only then apply the minimal fix in
  `Audio.cs`/`MatchController.cs`, with a Release build, tests, and real execution (`.clinerules` §3).

---

## 12. AI-generated music reversal (v1.4)

At the user's request (“delete all the music you made for the game, and keep everything
from the original”), the synthesized-music round was removed without touching the rest of the game:

- **Deleted (7 generated tracks):** `BusStop Groove.ogg`, `DownSmash Drive.ogg`, `Moon Orbit.ogg`,
  `Frogstination Rush.ogg`, `Skyline Bounce.ogg`, `Showdown Standoff.ogg` (maps
  `01`–`05`/`07`) and `Frog Smashers_Title Song 1.ogg` (title) — in `src/Content/Audio/Music`,
  `src/ContentBuild/Audio/Sound/...`, and in the output copies in `.build`.
- **Also deleted:** `scripts/gen_music.py`, `scripts/__pycache__/gen_music*.pyc`, and the
  `scripts/stage_music_wav` folder (intermediate WAVs). No project script referenced the generator.
- **Code reverted (only the v1.1/v1.2 calls):** `FrogGame.MainMenu()` no longer calls
  `Audio.PlayTitleMusic()`; `LobbyController.Open()` went back to `StopTitleMusic()`;
  `SceneAnimationPlayer.ResolvePose()` went back to multiplying only by `audio.Volume`
  (no `TitleVolume`). `Audio.PlayTitleMusic()`/`StopTitleMusic()`, `CinematicPlayer.StartMusic()`,
  ambiences, SFX, `TitleBackground`/`SetMusicOverride`, and all gameplay/spawn remained intact.
- **JSONs:** the 7 slots (`Music:true` in maps 01–05/07 and the title one in `TitleScreen`) became
  `"Active": false`; the dead `TitleSong` entry was removed from `src/Content/Game/Sounds.json`;
  the manifest was regenerated with `python src/tools/build_content.py --manifest-only` + `--verify`
  (711 assets). The `Path` values remain as inactive historical references (as in the original, where
  several slots were already `Active:false`).
- **Kept original:** `High Action SuperEdit.ogg` in `Audio/Sound/Music`, all ambiences/SFX,
  and the pre-existing audio behavior. **With no Git/backup in this checkout, an original OGG
  possibly overwritten by the generated round could not be restored** — so the slots
  were merely deactivated, and original music is not claimed restored where it was overwritten.

### 12.1 Original title music restoration (v1.5)

Unlike the 6 map tracks, `Frog Smashers_Title Song 1.ogg` is the **game's original title music**
(`TitleScreen` scene). In v1.4 it was treated as AI-generated and removed along with the others;
the user recovered the original file and put it back in `src/ContentBuild/Audio/Sound/intro/`
(1,143,408 bytes, valid `OggS` header). Restored:

- `TitleScreen.json`: title slot back to `"Active": true` (`PlayOnAwake:false`, `Loop:true`).
- `Sounds.json`: `TitleSong` entry restored (required by `verify_manifest`).
- Manifest regenerated with `--manifest-only` + `--verify`: **712 assets**.
- Validation: `dotnet build -c Release` clean (0 warnings/0 errors); `AudioContentTests --audio` PASS
  (3,116 checks, including decoding of the restored clip); real opening with the intro (without
  `--no-intro`) alive after `StartMusic` (20.8s), with no exceptions on stderr.

The behavior remains the **original**: the track plays during the cinematic intro and is cut
when entering the menu (`CinematicPlayer.Stop()` → `StopTitleMusic()`); the v1.1/v1.2 calls (menu/lobby)
were **not** reinstalled. The 6 AI-generated map tracks remain removed and their slots
`Active:false` (nothing was restored in them — only the title file put back by the user returned).

### 12.2 Title track reconnected on the menu and lobby (v1.6)

At the user's request (“when you press start and leave the title screen for the initial screen with the modes, the
game stops the title-screen music and it doesn't play; I want it to continue in the menu and in the local lobby”), the
calls reverted in v1.4 were reinstalled **only** for the original title file restored
in v1.5 — without touching the 6 removed map tracks:

- `FrogGame.MainMenu()`: `Audio.PlayTitleMusic()` right after `Menus.ShowMain()` — the single point through which
  leaving the title screen via Start (`MenuController` → `game.MainMenu()`), the end/skip of
  the intro, the `--no-intro` path, and the return to the menu pass. `Cinematics.Stop()` still cuts the
  intro instance, and the following call recreates it already in the menu; `PlayTitleMusic()` is idempotent
  (`titleMusic != null` → neither restarts nor duplicates) and respects `TITLE VOLUME`.
- `LobbyController.Open()`: swapped `StopTitleMusic()` for `PlayTitleMusic()`. `Open()`'s `Audio.Reset()`
  does **not touch** `titleMusic`, so the same instance continues from the menu into the lobby —
  including reconnecting when returning to the lobby after a match.
- **Kept:** the cut when entering a match (`ShowMatch()` → `StopTitleMusic()`), the intro via
  `CinematicPlayer.StartMusic()`, ambiences/SFX/`TitleBackground`, and all gameplay/spawn.
- **Validation:** `dotnet build -c Release` clean (0 warnings/0 errors); complete suites PASS (Core
  115,251, GGCS 132,450, Updater 77, Client `--audio` 3,116 checks); real opening with `--no-intro`
  (main menu) alive for over 15s, `Audio output: basic stereo, 48000 Hz`, empty stderr.

### 12.3 User-provided stage music looping (v1.7)

At the user's request (“I copied them; make sure they stay looping while you're in the stage, so they don't
end and leave the rest of the match silent”), the 6 tracks placed in `newmusics/` (repository root)
were installed in the 6 stages that had no music of their own. **Loop guaranteed by the engine, with no code changes:**
`Audio.Ambient()` copies `source.Loop` to `instance.IsLooped` for each active slot, so with
`"Loop": true` the `SoundEffectInstance` repeats on its own for the whole match; at the end of each round the
music is cut (the `RoundFinished` phase) and plays again in the next round (`Playing`), and the
`!(TitleBackground && s.Music)` filter prevents the stage music from leaking when the title/menu scene is
on top.

| Stage | Installed track (`Audio/Sound/Music/`) | Source in `newmusics/` |
|---|---|---|
| 01 BusStop | `Field of Dreams.ogg` | `the_field_of_dreams.mp3` (converted) |
| 02 DownSmash | `Battle Theme A.ogg` | `battleThemeA.mp3` (converted) |
| 03 Moon | `ObservingTheStar.ogg` | `ObservingTheStar.ogg` (copied) |
| 04 FinalFrogstination | `song18.ogg` | `song18.mp3` (converted) |
| 05 Skyline | `High Action SuperEdit.ogg` (since v1.8; in v1.7 it was `Snowfall.ogg`) | same track as the Finale |
| 07 Showdown | `song21.ogg` | `song21.mp3` (converted) |

- **Conversion:** the 4 MP3s were decoded and re-encoded as **44.1 kHz** stereo OGG Vorbis, with
  a 40 ms crossfade at the turn (end→start) to avoid clicks at the loop point; the 2 native OGGs were copied
  byte for byte. Installed in `src/ContentBuild/Audio/Sound/Music/` (this project's real source for `.ogg` files —
  `src/Content/Audio` is empty and there are no audio entries in `Content.mgcb`).
- **Gain normalization:** RMS target ~0.15 with a 0.95 peak ceiling (the quiet ones — Field of Dreams,
  ObservingTheStar, Snowfall — were ~15–20 dB below the `High Action SuperEdit.ogg` reference);
  `song18` came in at 32 kHz and was converted to 44.1 kHz. Slot `Volume` was adjusted only where needed
  (BusStop 0.60; Moon 0.90 — peak-limited; the others 0.45).
- **Slots:** `Music:true` in `01`–`05`/`07` re-enabled (`"Active": true`, `"Loop": true` kept,
  `PlayOnAwake:true`); the **Finale (06) keeps `High Action SuperEdit.ogg` intact**.
  Manifest regenerated with `python src/tools/build_content.py --manifest-only` + `--verify`:
  **718 assets** (`ContentHash d834bf75…`), with `verify_manifest` reporting “Content hashes and asset references
  verified”.
- **Validation:** `dotnet build -c Release` clean (0 warnings/0 errors); complete suites PASS (Core
  **115,251**, GGCS **132,450**, Updater **77**, Client `--audio` **3,122** checks — 3,116 + the 6 new
  clips re-decoded, 187 clips in total, including the 7 map slots with hashes in the manifest);
  real opening with `--no-intro` alive in a window with `Audio output: basic stereo, 48000 Hz`, empty
  stderr, then closed. The user's originals remain in `newmusics/` at the root.

### 12.4 Skyline uses the Finale's music (v1.8)

At the user's request after testing the game for ~6 minutes (“copy the finale stage's music and also
use it on the skyline stage”), the `Music:true` slot of **Skyline (`05-5Skyline.json`)** now points to
`Audio/Sound/Music/High Action SuperEdit.ogg` — the same track as the **Finale (`06`)** — keeping
`"Active": true`, `"Loop": true`, `PlayOnAwake: true`, and `Volume 0.45` (the loop is guaranteed by the engine,
`instance.IsLooped = source.Loop` in `Audio.Ambient()`).

- The installed `Snowfall.ogg` copy, now orphaned (no slot references it), was **removed** from
  `src/ContentBuild/Audio/Sound/Music/` and from the output copy in `.build`;
  the original `newmusics/Snowfall (Looped ver.).ogg` remains at the root.
- Manifest regenerated (`--manifest-only` + `--verify`): **717 assets**
  (`ContentHash 22bdef1d…`), “Content hashes and asset references verified”. Check in
  `content.json`: `5Skyline` and `6Finale` point to the same OGG, with `Active=True`/`Loop=True`.
- **Validation:** `dotnet build -c Release` clean (0 warnings/0 errors); complete suites PASS (Core
  **115,251**, GGCS **132,450**, Updater **77**, Client `--audio` **3,121** — 3,122 minus the removed
  `Snowfall.ogg` clip, 186 clips in total); real opening with `--no-intro` in a window with
  `Audio output: basic stereo, 48000 Hz`, empty stderr, then closed.

---

## 13. Configurable RANDOM, fixed Training, and loose “+” logo (v1.9)

At the user's request, the local screens' behavior and the main artwork were adjusted in a single round documented in this version:

- **Training:** `TrainingOptions.ChangeArena` now uses explicit cycle positions (`0 = RANDOM`, `1..N = enabled arenas`). A disabled/unknown map is treated as RANDOM, so the right arrow always advances to the first enabled arena. `PlayerPalette.ColorNames` provides the 16 displayable labels and `PlayerPalette.Name` shows `RANDOM` for the random sentinel.
- **RANDOM:** selecting **RANDOM** on the main menu opens the **RANDOM** page with `ROUNDS`, `SOUND`, and `START RANDOM`. The session defaults are `ROUNDS: RANDOM` and `SOUND: DEFAULT`. `ROUNDS` cycles `RANDOM → 1 → 2 → 3`; `SOUND` toggles `DEFAULT ↔ RANDOM`. `ANOTHER RANDOM` reuses the session selection.
- **Generation/audio:** `RandomMatchGenerator.Generate(..., matchRounds, musicMode)` validates both parameters, writes `matchRounds` into `GameRules`, and resolves the music by the chosen mode. For more than one round, Timed/Crews were excluded because they did not advance by `MatchRounds` in the same way; for one round, all formats remained available. *(v1.9 rule superseded in v1.10 — see §14.)*
- **Logo:** the extended gray/black bar behind the “+” was removed pixel by pixel from the pre-“+” backup, preserving only the sign's footprint (dark ring and pink fill) on transparency, to the right of **REBUILT**. The texture keeps 258×176; the `.xnb` was recompiled and the manifest regenerated/verified with **717 assets**.
- **Validation:** `dotnet build -c Release` clean; Core **115,576 checks**, Client **3,175 checks**, GGCS **132,450 checks**, and Updater **77 checks** passing; real 8s and 15s smoke runs completed with no startup failure. The only known environmental failure is the absence of `libmojoshader_64.dll` for recompiling shaders in MGCB, unrelated to the logo.

---

## 14. Fuller RANDOM: multi-round Timed, drawable Showdown, and drawn score target (v1.10)

At the user's request, the RANDOM mode generator gained three draws that did not exist before:

- **Timed in multiple rounds:** `MatchState.AdvanceRound` no longer ends the match after the
  first Timed round. Every scoring advances by `MatchRounds` and resolves by `TotalScore`
  only on the final round (tie → extra Showdown round). The generator splits the 180-second
  budget across the requested rounds (`RoundTimeSeconds = 180 / matchRounds`: 1 round = 180s;
  2 = 90s each; 3 = 60s each), and `PickScoring` draws Timed at any round count. Only
  **Crews** remains restricted to one round.
- **Showdown as a drawable stage:** `RandomMatchGenerator.Generate`'s map pool now includes
  `Role == Arena` **and** `Role == Showdown` stages (a generator-local pool —
  `ArenaRotation.Available`, Training, and the regular rotation were not changed). The real
  Showdown stage (`7Showdown`, Role 1) has 4 spawns; `Spawn()` picks the point farthest from
  living players, so 5–8 frog matches share spawns without exceptions. When the drawn stage
  is Showdown, the generator writes `GameRules.Showdown = true` (except in Crews, where
  `MatchState` already ignores the flag), and the match starts in Showdown mode (1 stock in
  Stocks, direct elimination otherwise, `AdvanceRound` ends after the round).
- **Drawn score target:** Points results now draw `WinScore` uniformly from **1 to 30** — the
  same numeric range that `MATCH SETTINGS`' `ROUND TARGET` cycles via
  `Wrap(WinScore + amount, 31)`. The value `0/AUTO` is never drawn, so the target is always an
  actually drawn number. Stocks/Timed keep `WinScore = 0`.

The eligible-music pool (`StageMusicPaths`, no Showdown), the session color draw without
repeats, the balanced formats/teams, and the absence of content changes (no `.xnb`/manifest
rebuild) remain as in v1.9.

- **Validation:** `dotnet build -c Release` clean (0 warnings/errors); Core **115,773 checks**,
  Client **3,175 checks**, GGCS **132,450 checks**, and Updater **77 checks** passing; a real
  client smoke run completed with no startup failure.

---

## 15. MODIFIERS in RANDOM: standard set or drawn set (v1.11)

At the user's request, the RANDOM page gained the **MODIFIERS** option directly below
**SOUND**, toggling `DEFAULT` and `RANDOM` with the same gesture as the other rows
(left/right):

- **`DEFAULT`** — the match uses the standard modifier set (`GameModifiers.Default`):
  no modifier draw at all.
- **`RANDOM`** (the option's default) — every match draws a random set with the
  `PickModifiers` the generator already used: `PhysicsFixes`, `BodyBouncing`,
  `BounceBeforeRecoveryOnly`, `RedirectBounces`, `TongueParry`, `TongueJump`,
  `ChargeTongues`, `SuicidePenalty`, `MatchScoring` (RoundWins/CumulativePoints), and the
  fly chain (`FlyEnabled` → `FlyTumble` → `FlyExplode`, with drawn spawn delays).

Mechanics: a new Core enum, `RandomModifiersMode { Default, Random }` (mirroring
`RandomMusicMode`), and a new optional `Generate` parameter — its default is
`RandomModifiersMode.Random`, so existing calls (tests and other flows) keep exactly the
previous behavior. On the Client side, `RandomModifiersChoice` mirrors
`RandomSoundChoice` (`ModifiersLabel`, `ChangeModifiers`, `DefaultModifiersSample`, and
`ResolveModifiers`), with in-memory session state (`FrogGame.RandomModifiers`, default
`Random`) — the same regime as `RandomSound`, with no `settings.json` persistence — and the
`MODIFIERS` row built in `MenuController.Pages.cs` between `SOUND` and `START RANDOM`.
`ANOTHER RANDOM` reuses the choice, just as it already does for rounds and sound.
`DEFAULT` passes `modifiers: null` to `GameRules`, which already resolves to
`GameModifiers.Default`; an invalid mode is rejected with `ArgumentException`, like the
generator's other modes.

In the same round (12/16/2026): **Medium** was restored to the bot-difficulty cycle
(`VeryEasy → Easy → Medium → Hard → Insane`) — the audit confirmed Medium never left the
source code; the Release executable was stale (12/15 22:22, predating the difficulty
changes), fixed with a full Release rebuild. And `CREDITS.txt` now credits **Matheus2245 (Matheus Pessanha)** as
the Plus mod's author (“Plus mod and other changes: Matheus2245 (Matheus Pessanha)”), keeps the original source
link (`https://github.com/ruanrothmann/frogsmashers`) as *Original source*, with the mod's source code filled in (**Plus mod source: https://github.com/Matheus2245/FrogSmashersRebuiltPlus**). Nothing else
changed.

- **Validation:** `dotnet build FrogSmashersRebuilt.slnx -c Release -m:1 -nr:false` clean
  (0 warnings/errors); Core **133,347 checks** and Client **3,204 checks** passing
  (including the option's new checks: Client toggle/labels/resolution and, in Core, 25
  `DEFAULT` matches equal to the standard set, `RANDOM` varying across matches, and
  invalid-mode rejection).

---

*Document updated on 12/16/2026 (v1.11) — Frog Smashers Rebuilt + (1.0.9). v1.4 record: removal of the AI-generated music and reversal of the v1.1/v1.2 title/lobby/intro calls; v1.5 record: original title music (`Frog Smashers_Title Song 1.ogg`) restored by the user and reactivated in the intro; v1.6 record: title track reconnected on the main menu and kept in the local lobby (cut only in a match); v1.7 record: 6 user-provided tracks installed in the stages that had no music, looping during the match (the Finale keeps `High Action SuperEdit.ogg`); v1.8 record: Skyline now uses the Finale's same `High Action SuperEdit.ogg` (at the user's request after practical testing; `Snowfall.ogg` removed, 717 assets); v1.9 record: configurable RANDOM page (`ROUNDS`/`SOUND`/`START RANDOM`, reuse in `ANOTHER RANDOM`), arena and color-name fixes in Training, and the **Frog Smashers Rebuilt +** logo with a loose “+” (no bar); v1.10 record: RANDOM with Timed in multi-round too (180s split), Showdown drawable as a stage, and a drawn score target (1–30) in Points matches; spawn remains closed (do not reopen); v1.11 record: MODIFIERS option (DEFAULT/RANDOM) on the RANDOM page below SOUND (DEFAULT = standard set; RANDOM = drawn modifiers, the option's default), Medium restored to the difficulty cycle (stale Release rebuild), and Matheus2245 (Matheus Pessanha) credited as the Plus version's modder, with the mod's source code at https://github.com/Matheus2245/FrogSmashersRebuiltPlus.*
