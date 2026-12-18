# Angry Hotel (working title: Alibi Hotel prototype)

A one-scene physics launcher in Unity 6 (Universal 2D). You pull a bird back on a slingshot, let go, and knock grumpy hotel managers off their wooden towers. Five birds per level. Managers give 2 points and luggage trunks give 5, so the best score in Level01 is 11. The score number turns from dark green to neon green as you get closer to 11.

Made for the Applied AI course (W14 submission). The code was built with the Cline agent in VS Code and the Unity MCP, following a written plan (docs/PLAN.md). I asked Claude (in a Claude chat) for later fixes and additions, and Claude edited those files directly; the logs name which parts. The images were made with ChatGPT (three) and Gemini Notebook (eight). The music is a loop synthesised in code. See Vibe_coding_log.pdf and Image_log.pdf in the submission folder.

## Run it

Option A: packaged build (macOS). It is not stored in this repo; it is `Build/angry_hotel.zip` in the submission folder. Unzip it and open `angry_hotel.app`. The build is not signed, so the first launch may need a right-click, then Open (the steps are in `Build/README.txt`).

Option B: from the project.
1. Install Unity Hub and the editor **6000.6.10f1**.
2. Clone this repo into a folder whose path has no spaces, then Unity Hub > Add > Add project from disk.
3. Open `Assets/Scenes/Main.unity` and press Play. Wait for the first import to finish before running.

## How to play

- Click Start.
- Press and hold on the bird at the slingshot, drag back (the dotted line shows the flight path), and release.
- Knock down all 3 managers with 5 birds to win. The round-reset button (top right) and the Replay buttons restart the level.
- Space is not used. Mouse only.

## Tests

Window > General > Test Runner > EditMode > Run All. `SmokeTests` (1 test) and `GameRulesTests` (7 tests) should all pass. The game-rule tests fail if you change the bird count, launch power, the 2 and 5 point values, the health order of blocks, or the Level01 layout.

## Where things are

| Path | What it is |
|---|---|
| `Assets/Scripts/Tuning.cs` | Every game number |
| `Assets/Scripts/GameManager.cs` | Start, Replay, Win and Lose, score, music, borders |
| `Assets/Scripts/Bird.cs`, `SlingshotLauncher.cs`, `AimPreview.cs` | Drag, launch and aim dots |
| `Assets/Scripts/Breakable.cs`, `Target.cs` | Damage from impacts, managers, scoring hooks |
| `Assets/Scripts/Scoring.cs` | Score maximum and green shading |
| `Assets/Prefabs/` | Bird, Target, WoodPlank, WoodTrunk, Level01 |
| `Assets/Resources/` | Music loop and the dazed manager sprite |
| `docs/PLAN.md`, `docs/TODO.md`, `docs/DECISIONS.md` | The plan, stage status and every decision |
| `AGENTS.md` | Rules the agent reads at the start of every task |

## Known limits

- One level only. Block health and launch power were not tuned with a stopwatch.
- The Unity bridge was not connected during some stages, so those checks were done by the user by hand (see the logs).

---

# Lantern Hollow: Unity starter

The starting point for the class "Vibe Coding a 2D Game with an AI Agent" (Unity edition).
It is an empty Unity 6 project with one passing test. During the class the agent builds the game around it.

## Instructions

1. Install **Git** and **Unity Hub**, then install the editor **Unity 6000.6.10f1** from the Hub
   (add the module for your computer if the Hub asks, nothing else is needed).
2. Get the project: `git clone <URL of this repo>` into a folder whose path has no spaces or special letters.
   (On Windows the folder must be on an NTFS drive, not a network or cloud-synced folder.)
3. Open **Unity Hub > Add > Add project from disk** and pick the cloned folder.
   If the Hub says the editor version is missing, install the version it names.
   The first open imports everything and can take several minutes.
4. When the Console (Window > General > Console) shows no red errors, open
   **Window > General > Test Runner**, choose **EditMode**, and click **Run All**.
   You should see **1 passed** (`SmokeTests / Tuning_Has_Sane_Gravity`).
5. Do the **Unity MCP handout** (connects Cline to the editor). You do this once, at home.

If steps 4 and 5 work, you are ready.

## What is in the project

| Path | What it is |
|---|---|
| `Assets/Scripts/Tuning.cs` | All game numbers (MoveSpeed 2.2, Gravity 18, JumpSpeed 5.88). Units and seconds, Y points up. |
| `Assets/Scripts/LanternHollow.asmdef` | Puts the game code in its own assembly so the tests can see it. |
| `Assets/Tests/EditMode/` | The smoke test and its assembly definition. EditMode tests run without pressing Play. |
| `Assets/Scenes/Main.unity` | The level. Empty for now. |
| `AGENTS.md` | The map the agent reads at the start of every task. You add one rule in Ex 2. |

## Rules for git in Unity

- **Always commit the `.meta` files** together with their assets. Without them, scripts lose their connections.
- Never commit `Library/`, `Temp/`, `Logs/` or `UserSettings/` (the `.gitignore` already keeps them out).
- A GitHub check runs on every push and tells you if a `.meta` file is missing.

## Troubleshooting

| Symptom | Fix |
|---|---|
| "Open with a different version?" | Choose to install 6000.6.10f1. Do not upgrade the project to a newer editor in class. |
| The Test Runner shows no tests | Check that `Assets/Tests/EditMode/LanternHollow.Tests.EditMode.asmdef` exists with its `.meta`, then wait for the compile to finish. |
| Red errors in the Console right after cloning | Close Unity, delete the `Library/` folder, open the project again. |
| Scripts show "Missing" on objects | A `.meta` file was not committed. Restore it from git: `git restore .` |
| The project opens in Safe Mode | Read the first error in the dialog, fix it, then choose "Ignore" only if the Console is clean after. |
