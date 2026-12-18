# Alibi Hotel prototype: decisions log

| date | stage | decision | reason |
|------|-------|----------|--------|
| 2026-12-16 | S2 | Real sprites used for all four prefabs instead of placeholders | PLAN section 4 says all real sprites exist; no placeholder generation needed |
| 2026-12-16 | S2 | Physics materials stored in Assets/Scripts/ | No specific folder mandated; kept with game code for simplicity |
| 2026-12-16 | S2 | Breakable.kind made public | Needed to set Kind from prefab creation code in execute_code context |
| 2026-12-16 | S2 | Unity 6 Rigidbody2D property names used | linearDamping, angularDamping, interpolation, sleepMode, collisionDetectionMode |
| 2026-12-16 | S2b | Bird CircleCollider2D radius 0.55 offset (0,-0.05) | PLAN section 5 spec |
| 2026-12-16 | S2b | Target BoxCollider2D size (0.9, 1.55) offset (0,-0.02), replacing CircleCollider2D | PLAN section 5 spec |
| 2026-12-16 | S2b | WoodTrunk BoxCollider2D size (1.28, 1.2) offset (0,-0.04) | PLAN section 5 spec |
| 2026-12-16 | S2b | Level01 prefab rebuilt with updated sub-prefabs | To ensure Level01 uses the changed colliders |
| 2026-12-16 | S2b | Assets/Art/Placeholders/* and Assets/Editor/MakePlaceholders.cs unused | Real sprites used instead; no prefab references them; user may delete |
| 2026-12-17 | S5b | Graphic Raycaster added to the Canvas (added by the user in the Editor, scene saved 23:17) | The Canvas had none, so no UI button received clicks; earlier checks called StartGame() directly and never tested a real click |
| 2026-12-17 | S5b | Target.cs rewritten: Breakable.ApplyDamage now calls Target.NotifyDestroyed() when health reaches 0, and Target tells GameManager once | GameManager.TargetDestroyed() had no callers, so a win was impossible and the Lose panel always appeared |
| 2026-12-17 | S5b | Removed TargetDestroyedNotifier, OnBecameInvisible and the duplicate collision damage in Target; kill bounds now use Tuning.KillY and Tuning.BoundsX in Update | Notifier fired on every disable (including Replay), OnBecameInvisible also fires on destroy, and Breakable already handles collision damage (targets took double damage) |
| 2026-12-17 | S5b | StartGame and Replay now share BeginRound(): StopAllCoroutines, rebuild Level01, targetsAlive counted from the Target components in the new level | Replay did not reset targetsAlive and left old coroutines running (extra birds or a late Lose panel) |
| 2026-12-17 | S5b | DebugKillAllTargets now calls Target.Die() on each target | The old DestroyImmediate bypassed the win logic |
| 2026-12-17 | S5b | I asked Claude for these code edits and Claude edited the files directly, not through Cline | Unity MCP was not reachable from that session, so the console check and EditMode tests were NOT run for them |
| 2026-12-17 | S5c | Birds per level changed from 3 to 5 (Tuning.BirdsPerLevel) | My request. Number of targets stays 3 |
| 2026-12-17 | S5c | Invisible walls (left, right, top) created at runtime in GameManager.CreateBorders from the camera size and aspect; thickness Tuning.BorderThickness = 2 | My request: birds must not leave the visible area. Runtime creation avoids another scene edit and adapts to the Game view aspect. Edited by Claude at my request; console and tests not run |
| 2026-12-17 | S5d | LaunchPower raised from 6.0 to 9.0 | My request: more kinetic energy when pulled. Speed x1.5, energy x2.25. Edited by Claude at my request; console and tests not run |
| 2026-12-17 | S6 | Aim preview added as AimPreview.cs, created by Bird; dot sprite generated in code; four Aim constants added to Tuning.cs | PLAN section 8 aim preview. No art file needed. Edited by Claude at my request; console and tests not run |
| 2026-12-17 | S6b | Score added: managers 2, trunks 5, planks 0; green number from dark green to neon green at the maximum (11 in Level01); ScoreText built in code at top centre | My request. Built in code to avoid another scene edit. Edited by Claude at my request; console and tests not run |
| 2026-12-17 | S6b | Music: original synthesised chiptune loop (music_loop.wav) instead of an online track, started in GameManager.Awake | I asked for any game music found online. Claude cannot download files (network allowlist) and could not listen to the result. A CC0 track can replace it at the same path. Edited by Claude at my request; not played or compiled |
| 2026-12-17 | S6b | Fix: CreateScoreText threw UnassignedReferenceException (outlineWidth with no material) and stopped Awake, so there was no score and no music. Outline and material copy removed, music now starts before the score text | Found in Logs/Editor.log after I reported no score and no music. Edited by Claude at my request; not recompiled by Claude |
| 2026-12-17 | S7b | Dazed manager: Target swaps the sprite at half health (Tuning.TargetDazedFraction 0.5); sprite copied to Assets/Resources/Art so Resources.Load can find it | Avoids editing prefab or scene YAML. Edited by Claude at my request; not compiled or played by Claude |
| 2026-12-17 | S9 | Deleted Assets/Art/Placeholders, Assets/Editor/MakePlaceholders.cs and docs/.write_test | Nothing referenced them (checked by guid). User approved the delete request |
