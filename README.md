# CS464 Assignment 05 · [Your name] · BSCS25017
**Video (90–180 s):** [YouTube (unlisted) or Google Drive link]
<p>
<img src="Docs/level-1.png" width="320" alt="Level 1 in its own light">
<img src="Docs/level-4.png" width="320" alt="Level 4 in its own light">
<img src="Docs/build-framestats.png" width="240" alt="FrameStats on the HUD of a build">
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

| Reading | Before | After | Cause |
|---|---|---|---|
| Average frame | [ms] | [ms] | |
| Worst frame | [ms] | [ms] | [what made it] |
| Batches | [146] | [14] | [batching, shared materials] |
| GC Allocated In Frame | [B in a gameplay frame] | [0 B] | [the pool] |

## Answers

1. **Which mode my sun and one lamp use, and what that costs me:** [answer: sun = Realtime; name one lamp and its mode; 40–80 words]
2. **What my Animator Controller's parameter does, and why the swing is not in the script:** [answer; 40–80 words]
3. **What allocated in my Update, and what the fix was:** [answer; 40–80 words]
4. **My worst frame before the fix: what it was, what caused it, what it became:** [answer; 40–80 words]
5. **What I cut, and why (Part D):** [one piece of polish left out on purpose, not one of Parts A–C, and the reason.]

## Credits

- [Sound or track] · [who made it] · [link] · [licence]
