# Lantern Hollow (Unity)
2D platformer. Unity 6 (6000.6), C# 9.

## Commands (through the Coplay MCP tools)
- Compile check: read_console. 0 errors, 0 warnings.
- Test: run_tests (EditMode), then get_test_job until it finishes.
  Activate the testing group first: manage_tools, action activate, group testing.
- Never run Unity from the command line (no -batchmode) and never use dotnet.
  The Editor is already open: use the MCP tools.
- Play: a human presses Play

## Map
- Assets/Scripts/Tuning.cs        all game numbers (Unity units and seconds, Y points up)
- Assets/Scripts/                 game code (assembly LanternHollow)
- Assets/Tests/EditMode/          NUnit tests (assembly LanternHollow.Tests.EditMode)
- Assets/Scenes/Main.unity        the level

## Rules
- All game numbers live in Assets/Scripts/Tuning.cs.
- Never edit a test to make it pass.
- Keep changes small. Touch only files named
  in the task. Ask before adding a package.
- Unity compiles C# 9. Use block namespaces (namespace LanternHollow { }), never namespace LanternHollow;. Copy the style of Tuning.cs.
- After every change: read_console, then run the EditMode tests.
- If the same Console error appears after two fixes, stop and report it.
- Never delete assets or scenes. Keep every .meta file next to its asset.
- Do not run git commit: a human commits.

## Not now
No menus, no save system, no multiplayer.

## Project override: Alibi Hotel prototype (added 2026-12-16)

This project is now an Angry Birds-type prototype. The plan is in docs/PLAN.md. Where this section conflicts with the lines above, this section wins.
- The "Not now: No menus" line no longer applies. The plan requires a Start menu, a HUD, and Win and Lose panels.
- You may create the files, prefabs and scene objects that docs/PLAN.md names. That counts as a small change to named files.
- You may enter and exit Play mode through the Unity MCP tools when docs/PLAN.md asks for a Play mode check. If Play mode fails or hangs once, mark the check "manual" and stop.
- Game numbers still live in Tuning.cs. Add new constants there. Do not change MoveSpeed, Gravity or JumpSpeed.
- Everything else above still applies: block namespaces, C# 9, never edit existing tests, never delete assets or scenes, keep .meta files, no git commit, stop on repeated errors.
