# CS464 Assignment 05 · Abdullah · BSCS25017
**Video (90–180 s):**  https://drive.google.com/file/d/13upCX02m7efAK0oad3Pk2Fv65X_X6aaz/view?usp=drive_link
<p>
<img src="Docs/A5/level-1.png" width="320" alt="Level 1 in its own light">
<img src="Docs/A5/level-2.png" width="320" alt="Level 4 in its own light">
<img src="Docs/A5/build-framestats.png" width="240" alt="FrameStats on the HUD of a build">
</p>

## The lights

| Level | Mood | Sun · intensity | Ambient | Fog · density | Lamps · range | Lamp mode | Why |
|---|---|---|---|---|---|---|---|
| Menu (0) | a room with the lights on | #FFFFFF · 0.60 | #4A5568 | none | — | — | Flat and bright: nothing to look at but the buttons. |
| 1 | morning | #FFE9C8 · 1.10 | #6E86A8 | #9AA9BE · 0.000 | 1 · 6 m | baked | Brightest level, no fog: a clear start. The lamp never moves, so baking it costs no runtime. |
| 2 | late afternoon | #FFC178 · 0.95 | #5A6B8C | #C0B49E · 0.004 | 2 · 5, 4 m | mixed | Low warm sun; faint haze (90% fogged at about 379 m). Mixed so the lamps reach the moving player. |
| 3 | night, by the fire | #4A5A78 · 0.28 | #232C44 | #0E131C · 0.010 | 1 · 9 m | realtime | Dimmest sun: the fire is the only goal. Realtime so it can breathe; 90% fogged at about 152 m. |
| 4 | ice cavern | #BFE6FF · 0.55 | #3E5C78 | #16324A · 0.020 | 1 · 7 m | baked | Cold blue fills the shadows; thick fog closes the cave in (about 76 m). Static lamp, so baked. |
| 5 | the storm | #C8CFDC · 0.50 | #55606E | #3A4048 · 0.030 | 1 · 12 m | realtime | Grey and heavy: 90% fogged at about 51 m. A long-range lamp so you can still find the exit. |

## The door

| | Value | Why |
|---|---|---|
| Clips · swing | Door_Open, Door_Close reversed · 0.6 s · 92° | Clips own the swing, so it is tuned in the Animation window, not in C#. |
| The curve | an ease with a small overshoot: 68.7° at 0.15 s, peak 96.9° at 0.38 s | Front-loaded motion feels weighty; the overshoot settles into the frame instead of stopping dead. |
| Close delay · range | 1.5 s · 3 m | Long enough to walk through; 3 m is arm's reach plus a step. |
| Blend · exit time | 0.08 s · at a clip's end only | Short blend so input feels instant; exit time only where a clip must finish. |
| Animation Events | Door_Open 0.02 s door-open · Door_Close 0.58 s door-shut | The latch is the clip's frame 1; the thud lands as the door meets its frame. |

## The pickup

| Spin · bob | Phase across a row | Pooled | Why |
|---|---|---|---|
| 90° a second · 0.12 m at 1.5 bobs a second | bobPhase 0, 1.1, 2.2 … (radians) | pooled, 12 prewarmed | Degrees per second with deltaTime is frame-rate independent; a phase keeps a row out of step; a pool means no Instantiate or collection mid-game. |

## The frame, in a development build

Readings measured in a Windows Development Build on **Level 04**:

| Reading | Before | After | Cause |
|---|---|---|---|
| Average frame | 22 ms | 19 ms | Fewer batches and lower per-frame CPU overhead after static batching and pickup pooling. |
| Worst frame | 27 ms | 24 ms | Reduced spike from fewer draw calls and avoiding runtime pickup instantiation/destruction. |
| Batches | 115 | 91 | Marking never-moving `Props` (`BatchingStatic \| ContributeGI`) and sharing materials. |
| GC Allocated In Frame | 1732 B | 1072 B | Prewarming `PickupPool` (12 items) instead of `Instantiate`/`Destroy`, plus `StringBuilder` reuse in `FrameStats`. |

## Answers

1. **Which mode my sun and one lamp use, and what that costs me:** My Directional sun (`LevelLighting`) uses `Realtime` mode, which costs per-frame realtime lighting/shadow evaluation so `LevelIntro` can smoothly fade `sun.intensity` up over 1.5 s at level start. In Level 04 (ice cavern), `LevelLamp_1` (7 m range) uses `Baked` mode, which costs zero runtime per-pixel lamp shading on static `Props` in exchange for offline lightmap and `LightProbeGroup` baking.
2. **What my Animator Controller's parameter does, and why the swing is not in the script:** `Door.controller` has a single `Bool` parameter (`Open`, hashed once as `OpenId`) written only by `DoorController.SetOpen(bool)` to trigger transitions between `Closed`, `Opening`, `Open`, and `Closing`. Keeping the swing in `Door_Open.anim` and `Door_Close.anim` instead of C# lets the clips own the 0.6 s ease-out curve (68.7° at 0.15 s, 96.9° overshoot at 0.38 s, 92° rest) and Animation Events (`0.02 s` / `0.58 s`).
3. **What allocated in my Update, and what the fix was:** Spawning/destroying pickups and per-frame UI/string updates created garbage (`1732 B` GC on Level 04). `PickupPool` prewarms 12 `PooledPickup` objects and `PickupSpin` returns them via `SetActive(false)` instead of `Instantiate`/`Destroy`, `FrameStats` reuses one `StringBuilder(96)` at 4 Hz, and `GameManager.SetIfChanged` caches HUD strings, dropping Level 04 `GC Allocated In Frame` to `1072 B`.
4. **My worst frame before the fix: what it was, what caused it, what it became:** Before optimizing, Level 04 in the Development Build hit a worst frame of `27 ms` (`22 ms` average, `115` batches, `1732 B` GC) due to higher unbatched draw-call count and allocation overhead. After marking static `Props` (`BatchingStatic | ContributeGI`) and pooling the pickup row with `PickupPool`, batches fell to `91`, GC dropped to `1072 B`, average frame improved to `19 ms`, and worst frame became `24 ms`.
5. **What I cut, and why (Part D):** I cut a scripted intro camera flyover and player-input lock during the 1.5 s `LevelIntro` sequence. Locking control or panning the camera on every spawn would slow down quick retries in hazard-heavy levels; keeping full player movement from frame 1 lets the sun rise and door open cleanly in the background without interrupting gameplay flow.
