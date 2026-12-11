# Tactica

A Mount & Blade II: Bannerlord mod that records your battles and tells you what went wrong (or right).

After every battle it saves a json file with casualties and formation movements, and shows a short summary as soon as
the battle is decided: losses on both sides, the turning point and a few notes like *"You lost 70% of your cavalry"* or
*"Archers were 30% of your army but got only 8% of the kills"*, plus up to three tips for the next battle (for example
*"Enemy cavalry caused most of your losses. Keep your infantry close to your archers..."*). If you retreat or the
mission ends early, the summary comes up as a popup instead.

All text is in English or Turkish, depending on the game's language setting.

Press **F9** (can be changed in Options > Key Bindings > Tactica) during a battle for the detailed report:
losses per troop class, a losses-over-time chart and a heatmap of where troops fell or where formations moved.

The recorded data is also meant to be used later for training a battle AI (see roadmap).

> **Status:** early. Everything compiles against game version 1.5.7 and the analysis part has unit tests,
> but the in-game part has not been tested much yet.

## What gets recorded

- every troop that died, got knocked out or fled: time, position, side, troop class, what killed it
- every 5 seconds: position, size and current order of each formation
- how many troops each side fielded (reinforcements included) and the result

Files go to `Documents\Mount and Blade II Bannerlord\Tactica\Battles\battle_<date>.json`.

To get all formation snapshots in one csv, open the developer console and run `tactica.export_csv`.
[`samples/sample_battle.json`](samples/sample_battle.json) shows the format (generated, not from a real battle).

## Project layout

| | |
|---|---|
| `src/Tactica.Core` | data model, recorder, json/csv storage, analysis. No game references, so it can be tested anywhere |
| `src/Tactica` | the actual module: `MissionLogic` that feeds game events into the recorder |
| `src/Tactica/UI` | the F9 report window (view model + mission view), prefab and brushes are in `_Module/GUI` |
| `tests/Tactica.Core.Tests` | xUnit tests for the core library, including a generated "fake battle" that runs through the whole pipeline |

## Building

Requires the .NET SDK (8 or newer). The project was created from the [BUTR](https://github.com/BUTR/Bannerlord.Module.Template) `blmodfx` template.

```
dotnet build Tactica.sln
dotnet test tests/Tactica.Core.Tests
```

If the `BANNERLORD_GAME_DIR` environment variable points to your game folder, the build references the game's dlls and
copies the module into `Modules\Tactica`. Without it, it builds against the BUTR reference assemblies (that's what CI does).

## Tools used

- Visual Studio 2022, .NET SDK
- [BUTR Bannerlord templates](https://github.com/BUTR/Bannerlord.Module.Template) and reference assemblies
- ILSpy for reading the game code
- Claude (Anthropic) as an AI coding assistant, for writing and reviewing code

## Roadmap

- [x] record casualties and formations
- [x] basic analysis and in-game summary
- [x] report window (Gauntlet UI) with a timeline graph
- [ ] siege specific stats (walls, gates, siege engines)
- [ ] win probability model trained on recorded battles, shown as a curve over the battle
- [ ] formation level battle AI learned from player battles
