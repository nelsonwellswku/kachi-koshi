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

**Current state:** M4d complete. A gyōji stands on the far-right corner of the clay platform in both the bout and the post drill. Look for the teal wide-sleeved robe, tall black cap, and raised gunbai (referee’s fan) below the suspended roof. The referee faces the wrestlers from outside the straw circle. The yellow outline still marks the deciding contact.

**Launch / try it:** Run `dotnet run` with a .NET 8-compatible SDK and a desktop display. Tap `Q` or `P` and release; watch the foot lift from its shadow and plant beside the starting line. `W` / `O` drive the left / right palm. To try a counter, keep both feet down until `RED MISSED - COUNTER!`, then hold `O` for about half a second. At the decision, compare the yellow contact marker with the straw boundary. `R` replays; `Esc` exits. `dotnet run -- --practice-post` opens the padded-post drill.

**Verified:** Inspected 1000 × 650 frames from the fixed camera during a planted counter, a post shove, and staged foot-outs on the near and referee sides. In the referee-side call, blue landed 1.4 cm outside: the deciding foot, yellow outline, and adjacent bale were visible below the referee. The cap and fan were distinct from the roof tassel. All six checks pass: `dotnet run -- --check-bout` covers rim calls; `--check-full-bout` covers the counter and waiting; `--check-stance`, `--check-shove`, `--check-faceoff`, and `--check-opponent` cover the remaining drills and opponent behavior.

**Open issues:** The rim views used staged landings. Whether a first-time player reads the contact marker and the counter cue without coaching remains untested.

**Next suggested task (M4e, pending assignment):** Add tournament crowd audio. Play a bout through the decision and rematch to check that the crowd response matches the action and restarts cleanly.

The owner assigns work one slice at a time. When handing a slice back, update the current state and next available task above with what actually works, how to run or verify it, and any unresolved issue. Treat the next task as a suggestion until assigned.
