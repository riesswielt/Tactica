<p align="center">
  <img src="assets/video/tactica_emblem.png" width="140" alt="Tactica logo">
</p>

<h1 align="center">Tactica</h1>

<p align="center">
  <b>Battle analysis for Mount &amp; Blade II: Bannerlord</b><br>
  Records every battle, explains why you won or lost, and tells you what to try next time.
</p>

<p align="center">
  <a href="https://github.com/riesswielt/Tactica/actions/workflows/build.yml"><img src="https://github.com/riesswielt/Tactica/actions/workflows/build.yml/badge.svg" alt="build"></a>
  <img src="https://img.shields.io/badge/Bannerlord-v1.5.7-8A6B3E" alt="Bannerlord v1.5.7">
  <img src="https://img.shields.io/badge/.NET-Framework%204.7.2-512BD4" alt=".NET Framework 4.7.2">
  <img src="https://img.shields.io/badge/language-EN%20%7C%20TR-D9B26F" alt="English and Turkish">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-blue" alt="MIT license"></a>
</p>

<p align="center">
  <img src="docs/screenshots/report.gif" width="820" alt="Tactica detailed battle report">
</p>

---

Bannerlord's battles are chaotic, and when one goes badly the game only shows a list of casualties.
Tactica watches the battle as it happens and turns it into a report a commander can actually learn from:
where your troops fell, which enemy units beat which of yours, when the battle turned, and three concrete
tips for the next fight.

## Features

| | |
|---|---|
| **Battle summary** | Opens on its own when the battle is decided: result, losses on both sides, the turning point and tips for next time. |
| **Detailed report (F9)** | Full report window, available during and after the battle. The key can be changed in *Options > Key Bindings > Tactica*. |
| **Troops table** | Fielded and lost troops per class (infantry, ranged, cavalry, horse archers) for both sides. |
| **Key moments** | First blood, your hardest and best 30 seconds, fallen heroes, routed troops, the moment you were knocked out. |
| **Losses over time** | Chart of casualties in 30-second steps, with the turning point marked. |
| **Heatmap** | Where troops died, or where formations moved, on a grid of the battlefield. |
| **Who beat whom** | Which of your troop classes took down which enemy classes, and the other way round. |
| **Notes and next-battle tips** | Rule-based analysis, e.g. *"Archers were 30% of your army but got only 8% of the kills"*, followed by up to three suggestions ranked by importance. |
| **Battle log** | Every battle is saved as JSON: casualties with position, time and killer, plus formation snapshots every 5 seconds. |
| **English and Turkish** | Follows the game's language setting. |

## Screenshots

<p align="center">
  <img src="docs/screenshots/report.jpg" width="820" alt="Detailed report"><br>
  <sub>Detailed report: troops, key moments, losses chart, heatmap and matchups</sub>
</p>

<table>
  <tr>
    <td width="33%"><img src="docs/screenshots/heatmap.jpg" alt="Losses chart, heatmap and matchups"></td>
    <td width="33%"><img src="docs/screenshots/report_tr.jpg" alt="Turkish report"></td>
    <td width="33%"><img src="docs/screenshots/battle.jpg" alt="Battle"></td>
  </tr>
  <tr>
    <td align="center"><sub>Losses chart, heatmap and matchups</sub></td>
    <td align="center"><sub>The same report in Turkish</sub></td>
    <td align="center"><sub>Every battle is recorded</sub></td>
  </tr>
</table>

## Installation

1. Download or build the module and copy the `Tactica` folder into `Mount & Blade II Bannerlord\Modules\`.
2. Enable **Tactica** in the launcher's *Mods* tab.
3. Start any battle (Custom Battle is the quickest way to try it). The summary appears when the battle ends; press **F9** for the full report.

No other mods are needed. Harmony is not used.

Battle logs are saved to `Documents\Mount and Blade II Bannerlord\Tactica\Battles\`.
All formation snapshots can be exported to one CSV with the console command `tactica.export_csv`.
[`samples/sample_battle.json`](samples/sample_battle.json) shows the file format.

## How it works

```
 Bannerlord mission                Tactica.Core (no game references)           UI (Gauntlet)
┌──────────────────────┐   events  ┌────────────────┐   ┌─────────────────┐   ┌────────────────────┐
│ BattleRecorderLogic  │ ────────▶ │ BattleRecorder │ ─▶│ BattleAnalyzer  │ ─▶│ Summary panel      │
│ (MissionLogic)       │           │ BattleRecord   │   │ BattleReport    │   │ F9 detailed report │
└──────────────────────┘           └───────┬────────┘   └─────────────────┘   └────────────────────┘
                                           ▼
                                  JSON / CSV battle log
```

- **`src/Tactica.Core`** (netstandard2.0): data model, recorder, JSON/CSV storage, analysis and texts.
  It has no references to the game, so all of the analysis is unit tested on its own.
- **`src/Tactica`** (net472): the module. A `MissionLogic` feeds agent deaths, spawns and formation
  states into the recorder; a `MissionView` shows the Gauntlet report windows.
- **`tests/Tactica.Core.Tests`** (xUnit): tests for the analysis, tips, key moments and translations,
  plus a seeded "fake battle" generator that runs the whole pipeline end to end.

## Building from source

Requires the .NET SDK 8 or newer.

```
dotnet build Tactica.sln
dotnet test tests/Tactica.Core.Tests
```

If `BANNERLORD_GAME_DIR` points to your game folder, the build references the game's DLLs and copies the
module into `Modules\Tactica`. Without it, it builds against the
[BUTR reference assemblies](https://github.com/BUTR/Bannerlord.ReferenceAssemblies), which is what CI does.

## Roadmap

- [x] Record casualties and formation movements
- [x] Analysis, notes and next-battle tips
- [x] Report window with chart, heatmap, key moments and matchups
- [x] English and Turkish
- [ ] Siege statistics (walls, gates, siege engines)
- [ ] **Win probability model** trained on recorded battles, shown as a curve over the battle
- [ ] **Formation-level battle AI** learned from player battles (imitation learning, exported to ONNX)

The battle logs Tactica writes are designed to be the training data for the two machine learning items above.

## Tools used

- Visual Studio 2022, .NET SDK, ILSpy
- [BUTR Bannerlord templates](https://github.com/BUTR/Bannerlord.Module.Template) and reference assemblies
- Claude (Anthropic) as an AI coding assistant, for writing and reviewing code

## License

[MIT](LICENSE). Mount & Blade II: Bannerlord is a trademark of TaleWorlds Entertainment; this is an unofficial fan project.
