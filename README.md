# Launcher Man

A 2D platformer built with Unity. Dash, double-jump, and wall-jump through the cave,
collect all 7 gems, and reach the exit door.

## Requirements

- Unity 6.3 LTS (6000.3.x) — install via Unity Hub

## Controls

| Action | Keys |
| --- | --- |
| Move | A / D or Arrow Keys |
| Jump / Double Jump | Space or Up Arrow |
| Wall Jump | Jump while sliding on a wall |
| Dash | Left Shift |

## Gameplay

- Collect all **7 gems** before the exit door will let you through.
- Spikes and falling cost a life and send you back to the start of the level.
- You have **3 lives** per run — lose them all and it's game over.

## Movement features

The controller supports modern platformer feel:

- **Coyote time** — you can still jump for a fraction of a second after walking off a ledge.
- **Jump buffering** — a jump pressed just before landing still fires.
- **Variable jump height** — release the jump key early for a shorter hop.
- **Dash with cooldown** — a fast burst in the facing direction; it respects walls.
- **Wall slide & wall jump** — slide down walls slowly and kick off them.

All timings and speeds are tunable on the player's `MovementController` component
in the Inspector.

## Project structure

- `Assets/Scenes` — Intro → MainMenu → Level1 → Win/Lost
- `Assets/Scripts` — gameplay code (movement, gems, exit door, hazards, menus)
- `Assets/Tiles`, `Assets/RuleTile` — cave tilemap and rule tiles
- `Assets/Sprites` — art
