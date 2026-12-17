# Alibi Hotel prototype: build plan v1

Written outside Cline. Cline does not re-plan. It executes one stage per prompt, in the order of docs/TODO.md, and reports evidence.

## 1. Goal and scope

A physics launcher in the style of Angry Birds, in Unity Universal 2D, all in ONE scene. A Start button on a menu panel starts everything. It only needs to work at least once: one level, one fixed set of objects, no randomness. A full play lasts 2 to 5 minutes. The art is original.

## 2. Decisions

Stated by the user:
- Unity Universal 2D, Unity MCP connected to Cline in VS Code.
- One scene, one Start button, one fixed level.
- Angry Birds-style mechanics. The backdrop and the objects that get hit are hotel-related. Blocks are wood only. A level replay button is required. Reference resolution 1920x1080.

Assumed by the assistant (not yet confirmed, change here if wrong):
- 5 birds per level (changed from 3 on 2026-12-17), one bird type, no special ability.
- The player wins by destroying all 3 targets.
- Mouse drag and release. Editor play first, a build later.
- Title text on the menu is "Alibi Hotel" (placeholder). Targets are grumpy hotel managers.

## 3. Coordinates and art placement

All sprites use 100 pixels per unit. Camera: orthographic, size 5.4, position (0, 0, -10), so the 1920x1080 view is 19.2 by 10.8 units. Ground top surface is at y = -3.5.

Import settings for the three existing sprites: Texture Type Sprite (2D and UI), Sprite Mode Single, Pixels Per Unit 100, Compression None, Alpha Is Transparency on.

| Object | Sprite | Position | Sorting order | Notes |
|---|---|---|---|---|
| Background | Assets/Art/Backgrounds/bg_hotel_dusk.png | (0, 0, 0) | -100 | 19.2 x 10.8 units |
| Ground | Assets/Art/Backgrounds/ground_strip.png | (0, -4.4, 0) | 0 | BoxCollider2D size (19.2, 1.9), offset (0, -0.05), no Rigidbody2D. Top edge lands at y = -3.5 |
| Slingshot | Assets/Art/Props/slingshot.png | (-6.5, -3.5, 0) | 5 | Set sprite pivot to Bottom Center. No collider |
| LaunchAnchor | none | child of Slingshot, local (0, 1.89, 0) | none | World (-6.5, -1.61). The leather pouch sits here |

## 4. Art assets (all real, no placeholders)

All 11 sprites exist and already have their planned pixel sizes. No placeholder art is generated. Every sprite uses Sprite (2D and UI), Single, Pixels Per Unit 100, Compression None, Alpha Is Transparency on, pivot Center (the slingshot uses Bottom Center). If any file below is missing at the start of S2, stop and report it. Do not create a substitute.

| File | Size (px) | Folder | Used by |
|---|---|---|---|
| bg_hotel_dusk.png | 1920x1080 | Assets/Art/Backgrounds | Background |
| ground_strip.png | 1920x200 | Assets/Art/Backgrounds | Ground |
| slingshot.png | 192x288 | Assets/Art/Props | Slingshot |
| projectile_bird.png | 128x128 | Assets/Art/Characters | Bird prefab |
| target_manager.png | 160x160 | Assets/Art/Characters | Target prefab |
| target_manager_dazed.png | 160x160 | Assets/Art/Characters | S7b only |
| block_wood.png | 320x64 | Assets/Art/Props | WoodPlank prefab |
| block_trunk.png | 128x128 | Assets/Art/Props | WoodTrunk prefab |
| ui_button.png | 480x144 | Assets/Art/UI | StartButton and both ReplayButtons |
| ui_replay.png | 128x128 | Assets/Art/UI | HUDReplayButton |
| ui_panel.png | 800x600 | Assets/Art/UI | Card in MenuPanel, WinPanel, LosePanel |

Note: target_manager and target_manager_dazed share one crop and scale, so swapping between them does not move the character. The manager art is 106 px wide and 160 px tall, standing on the bottom edge of its canvas.

## 5. Prefabs and physics

Folder: Assets/Prefabs. Use the property names valid for the installed Unity version (Unity 6: linearVelocity, linearDamping, angularDamping; older: velocity, drag, angularDrag). Gravity stays at the default (0, -9.81).

| Prefab | Sprite | Collider | Rigidbody2D | Extra |
|---|---|---|---|---|
| Bird | projectile_bird, order 12 | Circle radius 0.55, offset (0, -0.05) | Kinematic until launched, mass 1.2, Continuous collision, Interpolate | Bird script. Material BirdMat: friction 0.6, bounciness 0.2 |
| Target | target_manager, order 11 | Box (0.9, 1.55), offset (0, -0.02) | Dynamic, mass 1.0, Interpolate, sleep mode Start Asleep | Target script. Breakable Kind Target |
| WoodPlank | block_wood, order 10 | Box (3.2, 0.64) | Dynamic, mass 2.0, linear damping 0.1, angular damping 0.3, Interpolate, Start Asleep | Breakable Kind Plank. Material WoodMat: friction 0.8, bounciness 0.05 |
| WoodTrunk | block_trunk, order 10 | Box (1.28, 1.2), offset (0, -0.04) | Dynamic, mass 1.6, same damping, Interpolate, Start Asleep | Breakable Kind Trunk. WoodMat |

Breakable rule (OnCollisionEnter2D): impulse = sum of contact normalImpulse. If impulse < minImpulse, ignore. Otherwise health -= impulse, and at health <= 0 destroy the object. The numbers live in Tuning.cs (section 8). Breakable has a serialized enum Kind (Plank, Trunk, Target) that selects the matching health and minImpulse constants.

## 6. Level01 prefab

Prefab Level01 with root at (0, 0, 0), built from nested prefab instances. All positions are world units.

| Name | Prefab | x | y | rotation z |
|---|---|---|---|---|
| A_PillarL | WoodPlank | 3.0 | -1.9 | 90 |
| A_PillarR | WoodPlank | 5.4 | -1.9 | 90 |
| A_Roof | WoodPlank | 4.2 | 0.02 | 0 |
| A_TargetLow | Target | 4.2 | -2.7 | 0 |
| A_TargetTop | Target | 4.2 | 1.14 | 0 |
| B_PillarL | WoodPlank | 6.6 | -1.9 | 90 |
| B_PillarR | WoodPlank | 9.0 | -1.9 | 90 |
| B_Roof | WoodPlank | 7.8 | 0.02 | 0 |
| B_TargetLow | Target | 7.8 | -2.7 | 0 |
| B_Weight | WoodTrunk | 7.8 | 0.98 | 0 |

The level must stand without moving more than 0.05 units in 8 seconds of Play mode. If it does not, adjust damping or positions by at most 0.02 units and log the change in docs/DECISIONS.md.

## 7. Rules and state machine

States: Menu, Playing, Won, Lost. The game starts in Menu with the level not yet spawned.

- Start: hide MenuPanel, spawn Level01 from the prefab, set birdsRemaining to BirdsPerLevel (5), show HUD, spawn the first bird at LaunchAnchor, state Playing.
- Launch: velocity = (anchor position - bird position) * launchPower. launchPower 9.0 (raised from 6.0 on 2026-12-17 so the bird carries more energy), maxDragRadius 2.0, minDrag 0.3 (below this the bird returns to the anchor and no bird is used). On launch birdsRemaining decreases by 1 and the HUD updates.
- Bird finished: speed below 0.25 for 1.0 s in a row, or 8 s since launch, or outside x in [-12, 12] or below y -7. The bird is destroyed after 0.5 s and GameManager is told.
- After a bird finishes: if birdsRemaining > 0 spawn the next bird after 0.75 s. If 0, wait until the level settles (all rigidbodies below 0.3 speed, maximum 5 s), then if targets remain, state Lost.
- Win: when targetsAlive reaches 0 during Playing, wait 0.8 s, then state Won. This takes priority over Lost.
- Targets also die if they fall below y -7.
- Replay (from WinPanel, LosePanel or the HUD button): destroy the Level01 instance and any bird, reset birdsRemaining to BirdsPerLevel (5), spawn Level01 and a new bird, hide panels, state Playing. NO scene load. Time.timeScale stays 1.

## 8. Scripts (Assets/Scripts)

- GameManager.cs: state machine, counters, spawning, panel visibility, Start and Replay, plus [ContextMenu] debug methods DebugWin, DebugLose, DebugKillAllTargets.
- SlingshotLauncher.cs: spawns birds, drag and release, clamps drag, computes the launch, includes DebugLaunch(Vector2 velocity) so the launch can be tested without a mouse.
- Bird.cs: bird states Ready, Dragging, Flying, Done, and the finished detection.
- Breakable.cs and Target.cs: damage and destruction. Target tells GameManager when destroyed.
- Optional last: aim preview of 14 small dots along the predicted path while dragging, using Physics2D.gravity.

Style: C# 9 with block-scoped namespaces (namespace LanternHollow { }, never file-scoped), clear names, one short comment on each method.

Every gameplay number lives in Tuning.cs (AGENTS.md rule). Append these constants to the existing static class, following its existing style, and leave MoveSpeed, Gravity and JumpSpeed untouched. This game uses the default Physics2D gravity (0, -9.81), not Tuning.Gravity. Prefab physics values (mass, damping, friction) stay on the prefabs.

| Constant | Value |
|---|---|
| BirdsPerLevel | 5 |
| BorderThickness | 2 |
| LaunchPower | 9.0 |
| MaxDragRadius | 2.0 |
| MinDrag | 0.3 |
| GrabRadius | 1.0 |
| BirdStopSpeed | 0.25 |
| BirdStopSeconds | 1.0 |
| BirdMaxFlightSeconds | 8 |
| BoundsX | 12 |
| KillY | -7 |
| BirdDestroyDelay | 0.5 |
| NextBirdDelay | 0.75 |
| SettleSpeed | 0.3 |
| SettleMaxSeconds | 5 |
| WinDelay | 0.8 |
| PlankHealth, PlankMinImpulse | 14, 2.0 |
| TrunkHealth, TrunkMinImpulse | 18, 2.5 |
| TargetHealth, TargetMinImpulse | 6, 1.0 |
| AimDotCount | 14 |
| AimDotScale | 0.12 |
| AimDotTimeStep | 0.12 |
| AimMinY | -3.5 |
| AimDotSortingOrder | 6 |

## 9. UI (UGUI Canvas and TextMeshPro, not UI Toolkit)

Canvas: Screen Space Overlay, Canvas Scaler Scale With Screen Size, reference 1920x1080, match 0.5. An EventSystem with StandaloneInputModule (activeInputHandler is 2, so the legacy Input Manager is active).

- MenuPanel: full-screen dark overlay (black, alpha 0.55). First child Card: ui_panel.png, Image type Sliced with borders left and right 200, top and bottom 150, size 1200x760, centred, so it sits behind the text and button. TitleText "Alibi Hotel" size 100 at y +110. StartButton 480x144 at y -110, Image ui_button.png (Simple), TMP label "Start" size 64 in dark brown (#3B2A1A). Text and button sit fully inside the parchment oval.
- HUD: BirdsText at the top left, "Birds: 5", size 56, white with a TMP outline or shadow for contrast. HUDReplayButton at the top right, 128x128, Image ui_replay.png, no text label.
- WinPanel: dark overlay, Card as above, text "Level Cleared!" size 90 at y +110, ReplayButton 480x144 (ui_button.png, label "Replay") at y -110.
- LosePanel: dark overlay, Card as above, text "Out of Birds!" size 90 at y +110, ReplayButton 480x144 (ui_button.png, label "Replay") at y -110.

## 10. Input

S0 found activeInputHandler = 2 (both handlers active). Use the legacy Input class: Input.mousePosition, Input.GetMouseButtonDown and Input.GetMouseButtonUp, converted with Camera.main.ScreenToWorldPoint. Do not add an Input System reference to the asmdef. Dragging starts only when the mouse goes down within GrabRadius of a Ready bird and the state is Playing.

## 11. Acceptance criteria

1. Build Settings lists exactly 1 scene.
2. Press Play: the menu is visible. Press Start: the menu hides and the level appears.
3. Drag and release launches a bird on a physics arc.
4. The HUD counter shows the remaining birds.
5. Destroying all 3 targets shows the win panel.
6. Using all 5 birds with targets left shows the lose panel.
7. Replay on all three buttons resets the level without loading a scene.
8. The console has no errors after any of the above.
9. A full play takes 2 to 5 minutes.

## 12. Final art map

There is no swap stage. S2 uses the real sprites for the four prefabs and S3 uses the real UI sprites, exactly as listed in section 4. target_manager_dazed.png is used only by the optional stage S7b.

## 13. Rules for Cline

1. Do only the stage in the current prompt. Do not start the next stage.
2. Do not ask questions. If this plan is silent, choose the simplest option and append one line to docs/DECISIONS.md: date, stage, decision, reason.
3. If a step cannot be done through the Unity MCP tools, write and run an Editor script. If that fails, mark the item "manual" and give exact click steps.
4. After writing scripts, let Unity compile and read the console. Fix errors before reporting.
5. Update docs/TODO.md after each stage. Mark Done only with evidence. Mark anything unchecked "not executed".
6. No sound, no extra levels, no abilities, no downloaded assets. Do not copy any existing game's characters, names, art or sounds.
7. At the start of every stage read AGENTS.md. Its "Project override" section at the end wins over its older lines.
8. After each stage that changes scripts, read_console must show 0 errors. Then run the EditMode tests (activate the testing group first, as AGENTS.md says) and report the result.
9. Play mode checks: you may enter and exit Play mode through the Unity MCP when this plan asks for a check. If entering Play mode fails or hangs once, mark the check "manual", tell me what to look at, and stop.
10. Removing a temporary instance from the scene is allowed. Deleting assets or scenes is not. Keep every .meta file. Never git commit.

## 14. Existing project files (confirmed by the S0 report on 2026-12-16)

- Unity 6000.6.10f1, C# 9. Unity MCP package: com.coplaydev.unity-mcp. Packages installed: ugui 2.6.0, Input System 1.20.1, Test Framework 1.8.0, URP 17.6.0 (no pipeline asset is assigned in Graphics settings yet). activeInputHandler = 2.
- Root files: AGENTS.md and README.md. Assets/Scripts holds LanternHollow.asmdef (no references yet) and Tuning.cs (a static class with MoveSpeed, Gravity, JumpSpeed). Assets/Tests/EditMode holds the test asmdef and SmokeTests.cs (one test: Tuning.Gravity between 8 and 30).
- The one scene is at Assets/Main.unity, but Build Settings points to Assets/Scenes/Main.unity, which does not exist. The scene is empty except for Main Camera.
- Assets/TextMesh Pro does not exist, so TMP Essentials are not imported.

Rules:
1. Do not edit or delete AGENTS.md, README.md or SmokeTests.cs. Tuning.cs may only be appended to (section 8).
2. All new runtime scripts go in Assets/Scripts, in the LanternHollow assembly, in namespace LanternHollow with a block-scoped namespace. Edit LanternHollow.asmdef only to add the references Unity.TextMeshPro and UnityEngine.UI. Editor-only scripts go in Assets/Editor.
3. Move the scene with the Unity API (AssetDatabase.MoveAsset or the MCP asset move), never by moving files in the file system, so the GUID and the .meta file are kept. Create Assets/Scenes first. Afterwards Build Settings must list exactly Assets/Scenes/Main.unity.
4. The EditMode tests must still pass after every stage that adds scripts. Never delete or weaken a test.
5. TMP Essentials are imported by the user by hand (Window, TextMeshPro, Import TMP Essential Resources) before S3. If Assets/TextMesh Pro is still missing at the start of S3, report it and stop.

## 15. Changes after S0

1. The user adds a Project override section to the end of AGENTS.md: menus are allowed, Play mode checks through the MCP are allowed with a manual fallback, and game numbers go in Tuning.cs.
2. Tunable numbers moved from serialized fields to Tuning.cs (sections 5 and 8).
3. Input uses the legacy Input class and StandaloneInputModule because activeInputHandler is 2 (sections 9 and 10).
4. The scene is moved from Assets/Main.unity to Assets/Scenes/Main.unity (section 14).
5. The asmdef gets the references Unity.TextMeshPro and UnityEngine.UI.
6. After S1 all 11 real sprites exist at their planned sizes, so placeholder generation and the swap stage S7 are removed. S2 and S3 use the real art (sections 4, 5, 9 and 12). Collider fits changed: bird circle 0.55, manager box 0.9 x 1.55, trunk box 1.28 x 1.2.
7. Birds per level changed from 3 to 5 (Tuning.BirdsPerLevel). The HUD starts at Birds: 5. The number of targets is still 3.
8. Borders: GameManager.Awake creates an object named Borders with three invisible static walls (WallLeft, WallRight, WallTop), each a BoxCollider2D of thickness Tuning.BorderThickness, placed just outside the left, right and top edges of Camera.main's view (computed from orthographicSize and aspect). The ground is the bottom border. Birds, planks, trunks and targets bounce off the walls and cannot leave the view. The bird still ends by the section 7 rules (stopped for BirdStopSeconds, or BirdMaxFlightSeconds after launch).
9. LaunchPower raised from 6.0 to 9.0 (maximum launch speed 18 units per second). Plank, trunk and target health may need retuning in S8.
10. Aim preview (S6) is implemented in Assets/Scripts/AimPreview.cs. Bird creates one in Awake and destroys it in OnDestroy. While the pull is at least MinDrag, 14 dots follow p(t) = start + v t + 0.5 g t^2 at AimDotTimeStep spacing, and dots below AimMinY are hidden. The dot sprite is generated in code.
11. Score (S6b): managers give Tuning.TargetPoints = 2, trunks give Tuning.TrunkPoints = 5, planks give 0. The maximum is computed when a round begins (managers x 2 + trunks x 5; 11 for Level01). The score resets each round, ignores hits outside the Playing state, and Breakable has a broken flag so nothing scores twice. GameManager creates a ScoreText (TextMeshPro) in code at the top centre of the Canvas, between BirdsText and HUDReplayButton, and keeps it visible on the Win and Lose screens. Only the number is coloured: Color.Lerp from dark green (31,107,42) at 0 to neon green #39FF14 at the maximum score.
12. Music (S6b): an original loopable chiptune, 32 seconds, made in code (numpy) by Claude, saved as Assets/Resources/Audio/music_loop.wav. GameManager.Awake adds an AudioSource (loop, Tuning.MusicVolume = 0.4) and plays it from launch, including the menu. Any other track can replace it by using the same name and path.
