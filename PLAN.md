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

**Current state:** M4e implementation is in place and automated verification passes. Tournament bouts have a generated crowd-murmur loop, a restrained reaction to palm contact, and distinct win, loss, and draw responses. Pressing `R` stops the old reaction and restarts the ambience with the rematch. The generated WAV assets can be reproduced with `python3 tools/generate_crowd_audio.py`. Live play/listening verification remains pending. The M4d gyōji remains on the far-right corner of the clay platform in both the bout and the post drill; the yellow outline still marks the deciding contact.

**Launch / try it:** Run `dotnet run` with a .NET 8-compatible SDK and a desktop display. Tap `Q` or `P` and release; watch the foot lift from its shadow and plant beside the starting line. `W` / `O` drive the left / right palm. To try a counter, keep both feet down until `RED MISSED - COUNTER!`, then hold `O` for about half a second. Listen for the crowd to react to contact and to the decision; press `R` and check that the previous cue stops and a fresh bout starts over the ambience. `Esc` exits. `dotnet run -- --practice-post` opens the padded-post drill without tournament crowd audio.

**Verified:** `dotnet build --no-restore` succeeds with no warnings or errors. `dotnet run --no-build -- --check-crowd-audio`, `--check-stance`, `--check-shove`, `--check-faceoff`, `--check-bout`, `--check-opponent`, and `--check-full-bout` all pass. `git diff --check` passes. The crowd-audio check confirms decision routing and valid WAV assets. Interactive play/listening verification has not yet run.

**Open issues:** Crowd timbre and levels still need a live listening pass through a bout and rematch. Whether a first-time player reads the contact marker and the counter cue without coaching remains untested.

**Next suggested task (M4e listening pass):** Run `dotnet run` and play a bout through the decision and rematch. Confirm strike and decision responses match the action, ambience restarts cleanly, and tune the procedural mix if needed.

The owner assigns work one slice at a time. When handing a slice back, update the current state and next available task above with what actually works, how to run or verify it, and any unresolved issue. Treat the next task as a suggestion until assigned.
