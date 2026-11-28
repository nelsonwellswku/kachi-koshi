# Kachi-koshi

A QWOP-style 3D sumo game built in C# with Raylib-cs. The player controls individual limbs against a computer opponent on a dohyō modeled after the one at Ryōgoku Kokugikan in Tokyo.

**Design test:** Plant your left foot, shove with your right palm, and try not to follow your opponent out of the ring. Success should feel intentional, and you should be able to tell why a failed attempt went wrong.

## Prototype decisions

- Use a fixed camera behind the player so left and right stay readable and both feet are visible.
- `Q` / `P`: hold to lift the left / right knee and bring the foot forward; release to lower it and take weight.
- `W` / `O`: hold to drive the left / right palm forward; release to draw the elbow back.
- Use Raylib-cs for input, rendering, and sound. Start with BepuPhysics v2 for fixed-timestep physics. Build wrestlers from boxes and capsules, with strength-limited joint motors driving target poses at the hips, knees, shoulders, and elbows.
- Give the pelvis weak upright assistance. Tune foot grip, motor strength, and balance assistance against the design test before adding controls or character art.

## Milestones

| ID | Deliverable | Playable acceptance check |
| --- | --- | --- |
| M1 | One wrestler, flat practice ring, padded post | From rest, step up, plant a foot, shove the post, and stay standing. Repeat with poor footing and check that the cause of the stumble is visible. |
| M2 | Two wrestlers, opening face-off, loss detection, instant rematch | A hand touching the clay loses; a foot landing outside loses; leaning over the boundary without touching outside does not. Restart the bout and play again. |
| M3 | Computer opponent using the same limb inputs | It shuffles into range, shoves, and plants its feet to recover. Its reaction delay gives the player a chance to exploit an overcommitted shove. |
| M4 | Wrestler meshes and Tokyo tournament setting | Play a bout on a raised square clay platform with a circular straw-bale boundary and two white starting lines. Both feet and the boundary remain readable with the suspended roof, ringside referee, and crowd audio in place. |

## Handoff

**Current state:** M4c complete. A cable-suspended tournament roof (tsuriyane) hangs over the raised clay platform in both the bout and the post drill. The fixed camera frames its timber gable, purple valance, and corner tassels above the wrestlers. The counter cue and decision panel sit in the upper right, clear of the near gable. The straw bales mark the 4.5 m scoring circle; the yellow outline marks the deciding contact.

**Launch / try it:** Run `dotnet run` with a .NET 8-compatible SDK and a desktop display. Tap `Q` or `P` and release; watch the foot lift from its shadow and plant beside the starting line. `W` / `O` drive the left / right palm. To try a counter, keep both feet down until `RED MISSED - COUNTER!`, then hold `O` for about half a second. At the decision, compare the yellow contact marker with the straw boundary. `R` replays; `Esc` exits. `dotnet run -- --practice-post` opens the padded-post drill.

**Verified:** Inspected 1000 × 650 gameplay frames with the roof in place. During blue’s planted counter and post shove, the wrapped right wrist and both planted feet were visible below the eaves. In the staged near-side loss, the full yellow marker sat beside blue’s left heel, 12.6 cm outside the circle, with the adjacent straw visible above the rematch bar. `dotnet run -- --check-shove` verifies the post contact and plant; `--check-bout` covers rim calls. `--check-full-bout` gave blue a win with the planted counter and a loss when waiting. `--check-stance`, `--check-faceoff`, and `--check-opponent` also pass.

**Open issues:** The near-rim check used a staged landing. Whether a first-time player reads the contact marker and the counter cue without coaching remains untested.

**Next suggested task (M4d, pending assignment):** Add the ringside referee. Check from the fixed camera that the referee is recognizable without obscuring the wrestlers or the deciding foot and bale at the rim. Crowd audio remains for a later slice.

The owner assigns work one slice at a time. When handing a slice back, update the current state and next available task above with what actually works, how to run or verify it, and any unresolved issue. Treat the next task as a suggestion until assigned.
