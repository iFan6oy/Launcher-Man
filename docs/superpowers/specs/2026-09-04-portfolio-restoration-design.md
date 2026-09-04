# Launcher-Man Portfolio Restoration Design

## Purpose

Restore Launcher-Man as a clean portfolio artifact that preserves its 2023 Unity/C# origins while presenting the 2026 Unity 6 modernization honestly. The repository should demonstrate gameplay programming and legacy-project modernization without implying that the modernized controller or Unity 6 work existed in the original college submission.

## Positioning

Launcher-Man should be presented as a 2D Unity platformer originally created in 2023 and revisited in 2026. The portfolio story should emphasize both the original game systems and the later modernization work: upgrading the Unity version, repairing gameplay defects, and improving movement feel.

## Restoration Strategy: Museum + Modernization

The current polished/modernized code should become the primary repository experience, while documentation preserves the historical timeline.

### Historical preservation

- Keep the original 2023 commits in repository history.
- Preserve the original project identity and title.
- Clearly label 2026 gameplay and engine upgrades as later work.
- Avoid rewriting the repository history to make the modernization appear contemporary with the college project.

### 2026 presentation layer

The repository landing page should clearly communicate:

- What the game is.
- Controls and gameplay loop.
- Unity/C# technology stack.
- Core gameplay systems.
- A short original-2023 / modernized-2026 timeline.
- Project structure.
- Setup/run instructions.
- Screenshots or short gameplay media if recoverable.
- Known limitations and scope.

## Gameplay Surface to Highlight

Documentation should focus on capabilities supported by the current project:

- Rigidbody2D-based player movement.
- Acceleration/deceleration.
- Coyote time.
- Jump buffering.
- Variable jump height.
- Double jump.
- Wall slide and wall jump.
- Directional dash with duration and cooldown.
- Lives and respawn flow.
- Checkpoint support.
- Gem collection and gated exit progression.
- Hazards and game-over flow.
- Scene-based menu/win/loss navigation.
- Tilemap-based level construction.

These are useful portfolio signals because they show state management, physics interaction, input handling, gameplay tuning, and scene lifecycle work rather than only static Unity scene assembly.

## Branch Hygiene

The repository currently uses `claude/modest-bohr-xudmo5` as its default branch. That branch name is implementation-session residue and should not remain the public-facing default.

The restoration should:

1. Create a clean branch name such as `main` from the validated modernized state.
2. Verify the project and documentation on that branch.
3. Make `main` the default branch after validation.
4. Preserve the old Claude branch temporarily for traceability, then optionally delete it only after the new default branch is confirmed healthy.

No force-push or history rewrite is required.

## README and Documentation

Upgrade the existing README rather than replacing the project narrative with marketing copy.

Recommended sections:

1. Hero/title and one-sentence game description.
2. Screenshot/gameplay preview.
3. Gameplay loop.
4. Controls.
5. Movement systems.
6. Technical highlights.
7. Project structure.
8. 2023 to 2026 modernization timeline.
9. Running the project in Unity 6.3 LTS.
10. Known limitations.

Optional `docs/` content may include a movement-state diagram or modernization notes if it materially improves understanding.

## Minimal Code Modernization

The existing 2026 modernization already upgraded the project to Unity 6.3 LTS and overhauled the movement system. The restoration should avoid another broad gameplay rewrite.

Allowed changes:

- Fix concrete gameplay or compatibility bugs discovered during validation.
- Tighten null-safety or inspector configuration where failures are reproducible.
- Add lightweight edit-mode/play-mode tests for pure or stable gameplay behavior where practical.
- Improve comments and Inspector tooltips.
- Add CI/static validation that is realistic for a Unity repository.
- Remove obvious repository clutter that should not be version-controlled, provided Unity-required `.meta` files remain intact.

Deferred changes:

- New levels.
- New enemies or combat systems.
- New art direction.
- Full Input System rewrite solely for modernization optics.
- Rebuilding the game into another engine.
- Large architecture refactors that are not required to make the project understandable or runnable.

## Repository Presentation

Recommended repository description:

> 2D Unity platformer originally built in 2023 and modernized in 2026, featuring physics-based movement, coyote time, jump buffering, wall movement, dashing, collectibles, checkpoints, and lives.

Recommended topics include `unity`, `csharp`, `unity2d`, `platformer`, `game-development`, `physics`, and `portfolio`.

## Testing and Validation

Before the restoration PR is complete:

- Open/import succeeds in Unity 6.3 LTS without blocking compile errors.
- All C# scripts compile.
- Main scene progression is validated: menu -> level -> win/loss path.
- Movement checks cover run, jump, double jump, wall jump, dash, fall respawn, and lives depletion.
- Gem progression allows exit after the required collection count.
- Replay/reset behavior does not retain stale gem state.
- README controls and gameplay claims match actual behavior.
- The clean `main` branch points to the validated modernized state.

## Success Criteria

The restoration is successful when a recruiter or engineer can open the repository and immediately understand:

1. This was originally a 2023 college Unity project.
2. The project was deliberately modernized in 2026 rather than quietly rewritten.
3. The code demonstrates meaningful gameplay programming in C#.
4. The project can be opened with a documented Unity version.
5. The repository has professional branch names, documentation, and visual presentation without losing its history.