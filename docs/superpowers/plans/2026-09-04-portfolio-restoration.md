# Launcher-Man Portfolio Restoration Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Turn Launcher-Man into a polished Unity/C# portfolio artifact that clearly preserves its 2023 origin and its 2026 Unity 6/gameplay modernization.

**Architecture:** Keep the validated Unity 6000.3.7f1 project and current gameplay code as the modernized baseline. Do not perform another gameplay rewrite; focus on documentation, validation, repository hygiene, and a clean public-facing branch name.

**Tech Stack:** Unity 6000.3.7f1, C#, Rigidbody2D/Physics2D, Tilemap, TextMesh Pro/uGUI, Unity Test Framework.

**Spec:** `docs/superpowers/specs/2026-09-04-portfolio-restoration-design.md`

## Global Constraints

- Preserve the original 2023 commit history.
- Preserve the original project identity and title.
- Label Unity 6 and gameplay-overhaul work as 2026 modernization.
- Do not claim the 2026 movement features existed in the original college submission.
- Do not add levels, enemies, combat, new art direction, or a new input architecture during this restoration.
- Keep Unity editor version `6000.3.7f1` unless validation proves that version is unusable.
- Keep Unity-required `.meta` files intact.

---

### Task 1: Replace the minimal README with a portfolio-grade project narrative

**Files:**
- Modify: `README.md`
- Create: `docs/MODERNIZATION.md`
- Create: `docs/TECHNICAL_OVERVIEW.md`

**Interfaces:**
- README links to both docs files.
- `docs/MODERNIZATION.md` is the canonical provenance timeline.
- `docs/TECHNICAL_OVERVIEW.md` explains systems without inventing unsupported architecture.

- [ ] **Step 1: Rewrite README using the approved positioning**

Use this structure and opening copy:

```markdown
# Launcher Man

A 2D Unity platformer originally built as a college project in 2023 and revisited in 2026. The modernized version upgrades the project to Unity 6 and improves movement feel, state handling, respawning, and progression while preserving the original game's identity.

## Gameplay
## Controls
## Movement systems
## Technical highlights
## Project structure
## Running the project
## 2023 → 2026 modernization
## Known limitations
```

The gameplay section must state that the player collects all 7 gems before reaching the exit and has 3 lives per run.

The controls table must document:

```markdown
| Action | Keys |
| --- | --- |
| Move | A / D or Arrow Keys |
| Jump / Double Jump | Space or Up Arrow |
| Wall Jump | Jump while sliding on a wall |
| Dash | Left Shift |
```

The movement systems section may claim only functionality present in the current controller: acceleration/deceleration, coyote time, jump buffering, variable jump height, double jump, wall slide, wall jump, dash duration/cooldown, lives, respawn, and checkpoint support.

The running section must specify **Unity 6000.3.7f1**, instruct the reader to open the repository root through Unity Hub, and identify `Assets/Scenes/Intro.unity` as the first scene to open for the full flow. Also note that `Assets/Scenes/MainMenu.unity` can be opened directly when skipping the intro during development.

Do not add a screenshot section unless an actual gameplay capture is available during validation.

- [ ] **Step 2: Add the modernization timeline**

Create `docs/MODERNIZATION.md` with these dated milestones:

```markdown
# Modernization History

## May 2023 — Original college project
Launcher-Man was created as a Unity 2D platformer project. The original repository history is preserved.

## June 9, 2026 — Unity 6 upgrade
The project was upgraded from Unity 2021.3.8f1 to Unity 6000.3.7f1. Package dependencies were refreshed and deprecated/unused packages were removed.

## June 9, 2026 — Gameplay overhaul
The movement controller was revised around Rigidbody2D velocity and received acceleration/deceleration, coyote time, jump buffering, variable jump height, a bounded double jump, velocity-based dashing, wall jumping, lives/respawn behavior, and checkpoint support. Gem/replay and scene-navigation defects were also corrected.

## September 4, 2026 — Portfolio restoration
Documentation and repository presentation were cleaned up without rewriting the original project history or presenting the 2026 modernization as college-era work.
```

End with a note that commit history is the source of truth for exact code changes.

- [ ] **Step 3: Add a technical overview**

Create `docs/TECHNICAL_OVERVIEW.md` with this Mermaid diagram:

```mermaid
flowchart TD
    Input[Keyboard Input] --> Movement[MovementController]
    Movement --> Body[Rigidbody2D]
    Movement --> Ground[Physics2D Ground / Wall Checks]
    Hazards[Spikes / Fall Detector] --> Respawn[Lives + Respawn]
    Checkpoint[Checkpoint Trigger] --> Respawn
    Gems[Gem Triggers] --> Progress[Gem Counter / Progression]
    Scenes[Intro / MainMenu / Level1 / Win / Lost] --> Flow[Game Flow]
```

Below it, describe:

- `MovementController.cs` as the movement/state hub.
- `CollectGem.cs` as collectible count/HUD state.
- `Checkpoint.cs` as respawn-position state.
- `Spikes.cs` as hazard interaction.
- `MainMenu.cs` as scene-entry navigation.
- `Assets/Scenes`, `Assets/Tiles`, `Assets/RuleTile`, and `Assets/Sprites` as content organization.

Do not describe a formal state-machine class or service architecture that does not exist.

- [ ] **Step 4: Review every documentation claim against current source**

Check `MovementController.cs`, `CollectGem.cs`, `Checkpoint.cs`, `Spikes.cs`, `MainMenu.cs`, `ProjectSettings/ProjectVersion.txt`, `Packages/manifest.json`, and the scenes under `Assets/Scenes/`. Remove any claim not supported by those files or project assets.

- [ ] **Step 5: Commit documentation**

```bash
git add README.md docs/MODERNIZATION.md docs/TECHNICAL_OVERVIEW.md
git commit -m "docs: restore Launcher-Man for portfolio presentation"
```

---

### Task 2: Validate the modernized Unity project without introducing another rewrite

**Files:**
- No planned source changes.
- Modify only a concrete broken script/configuration discovered by validation, and stop for a focused review before expanding scope.

**Interfaces:**
- Validated editor version: `6000.3.7f1`.
- Required package manifest remains `Packages/manifest.json`.

- [ ] **Step 1: Import/compile the project in the documented Unity editor**

On the user's Windows development machine, run Unity in batch mode from the default Unity Hub installation path:

```powershell
& 'C:\Program Files\Unity\Hub\Editor\6000.3.7f1\Editor\Unity.exe' `
  -batchmode `
  -nographics `
  -quit `
  -projectPath . `
  -logFile unity-import.log
```

Expected: process exits successfully with no blocking C# compile error. Review `unity-import.log` for `error CS` and `Scripts have compiler errors`.

- [ ] **Step 2: Perform the gameplay smoke test in Editor Play Mode**

Start with `Assets/Scenes/Intro.unity` and validate this exact checklist:

```text
[ ] Intro progresses into the menu/game flow.
[ ] Main menu enters the playable level.
[ ] A/D and arrow-key movement work.
[ ] Ground jump works.
[ ] Releasing jump early produces a shorter jump.
[ ] One airborne extra jump works; repeated air jumps do not.
[ ] Coyote-time jump works immediately after leaving a ledge.
[ ] Buffered jump fires when jump is pressed just before landing.
[ ] Wall slide reduces fall speed.
[ ] Wall jump pushes the player away from the wall.
[ ] Left Shift dash moves in facing direction and respects cooldown.
[ ] Falling consumes one life and respawns the player.
[ ] Spikes consume one life and respawn the player.
[ ] Lives reaching zero enter the Lost scene.
[ ] Gem HUD starts at 0 / 7.
[ ] Collecting gems increments the HUD.
[ ] A new run resets stale gem count.
[ ] Collecting the required gems permits completion/win flow.
```

- [ ] **Step 3: Treat any validation failure as a separate bounded bugfix**

Do not opportunistically refactor `MovementController.cs`. For each reproducible failure, record the exact failed checklist item, identify the smallest affected script, write the smallest regression test practical for that behavior, fix it, rerun the failed check, then rerun the full smoke test.

- [ ] **Step 4: Verify repository hygiene**

Confirm `.gitignore` continues to exclude Unity-generated directories including `Library/`, `Temp/`, `Obj/`, `Build/`, `Builds/`, `Logs/`, and `UserSettings/`.

Run:

```bash
git status --short
```

Expected after a Unity import: generated Unity cache/build files do not appear as tracked additions.

- [ ] **Step 5: Commit only real validation fixes, if any**

Use one commit per independently reproducible defect, for example:

```bash
git commit -m "fix: preserve gem reset across replay"
```

Skip this task's source-code commit entirely if validation passes unchanged.

---

### Task 3: Clean the public branch surface while preserving history

**Files:**
- No source files required.

**Interfaces:**
- New public-facing branch: `main`.
- Historical implementation-session branch: `claude/modest-bohr-xudmo5` remains intact until `main` is verified.

- [ ] **Step 1: Create `main` from the fully validated restoration commit**

```bash
git branch main
git push origin main
```

Do not force-push and do not squash the original history.

- [ ] **Step 2: Verify `main` contains the expected provenance**

Run:

```bash
git log --oneline --decorate --max-count=12 main
```

Expected: the 2023 commits remain reachable, followed by the June 2026 modernization commits and September 2026 restoration commits.

- [ ] **Step 3: Change the GitHub default branch to `main`**

Set `main` as the repository default through GitHub repository settings/API only after Task 2 validation succeeds.

- [ ] **Step 4: Keep the old Claude branch temporarily**

Do not delete `claude/modest-bohr-xudmo5` during the same change that switches the default. Confirm repository browsing, README rendering, and clone behavior use `main` first.

- [ ] **Step 5: Apply repository description and topics**

Use this exact description:

```text
2D Unity platformer built in 2023 and modernized in 2026 with physics-based movement, coyote time, jump buffering, wall movement, dashing, collectibles, checkpoints, and lives.
```

Set topics:

```text
unity
csharp
unity2d
platformer
game-development
physics
portfolio
```

- [ ] **Step 6: Open the restoration pull request before changing the default branch when review is available**

PR title:

```text
Portfolio restoration: document and validate Launcher-Man modernization
```

PR body must explain the 2023 origin, June 2026 Unity/gameplay modernization, September 2026 documentation work, validation performed, and the planned `main` default-branch switch.

---

### Task 4: Final portfolio review

**Files:**
- Modify documentation only if review finds an inaccurate statement.

**Interfaces:**
- README is the primary recruiter-facing surface.
- `docs/MODERNIZATION.md` is the provenance reference.

- [ ] **Step 1: Review the repository as a first-time recruiter**

Confirm the landing page answers these questions without opening source files:

```text
What is Launcher-Man?
What did the player actually do?
What C#/Unity systems are demonstrated?
What was original to 2023?
What was modernized in 2026?
Which Unity version opens the project?
Where are the gameplay scripts and scenes?
```

- [ ] **Step 2: Verify no authorship inflation**

Ensure documentation never describes Unity 6, coyote time, jump buffering, the modernized dash, wall jump, lives overhaul, or 2026 bug fixes as original 2023 implementation work.

- [ ] **Step 3: Verify project import instructions from a clean clone**

Clone `main`, open through Unity Hub with 6000.3.7f1, open `Assets/Scenes/Intro.unity`, and confirm the repository does not depend on a local `Library/` directory or generated IDE project files.

- [ ] **Step 4: Add real media only if captured from the validated build**

If a screenshot or short gameplay capture is produced from the validated project, store it under `docs/media/` and reference it from README. If no genuine capture is produced, leave the README image-free rather than adding placeholder or unrelated artwork.

- [ ] **Step 5: Commit any final documentation corrections**

```bash
git add README.md docs
git commit -m "docs: finalize Launcher-Man portfolio presentation"
```

Skip this commit if no corrections are needed.
