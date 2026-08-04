# TetrisClone

A guideline-inspired Tetris implementation built entirely in C# on top of **Timefall**, a
custom C++ game engine. Every gameplay system — piece spawning, movement, rotation, line
clears, scoring — is pure scripting against the engine's entity API, with **zero engine
changes** required to build it.

## Why this project exists

TetrisClone is Phase 8 of the Timefall engine's roadmap: a full, non-trivial game used as an
end-to-end proving ground for the engine's scripting layer. Tetris was chosen because it's
small enough to finish, but its rules (SRS rotation + kicks, DAS/ARR input timing, lock delay,
scoring/leveling) exercise input handling, timing, collision, and rendering in ways a toy demo
wouldn't. The governing rule during development: if a feature turned out to need a new engine
capability, that capability had to be added as a *generic, reusable* engine system — never a
Tetris-specific workaround. The result doubles as both a playable game and a real-world
regression test for the engine.

## Gameplay features

- **7-bag randomizer** — every piece appears once per bag of 7 before the bag reshuffles, so
  droughts of a given piece are bounded.
- **SRS rotation with wall/floor kicks** — all 7 tetrominoes rotate using the Super Rotation
  System kick tables (separate tables for JLSTZ, I, and O).
- **DAS/ARR horizontal movement** — tap-to-step movement plus delayed auto-shift and auto-repeat
  while a direction is held, tuned for responsive control.
- **Soft drop & hard drop** — hold to drop faster (scores 1 pt/cell) or slam instantly
  (2 pts/cell).
- **Lock delay** — a grounded piece gets a short grace window, refreshed by moves/rotations
  (capped) so last-second adjustments are possible without pieces locking instantly.
- **Hold piece** — swap the active piece into a hold slot once per spawn.
- **Next-piece queue** — a 5-piece lookahead preview.
- **Ghost piece** — a projected landing preview for the active piece.
- **Line clears** — full rows flash briefly before clearing, with rows above collapsing down.
- **Scoring & leveling** — points for line clears (scaled by level), soft/hard drops; level
  rises every 10 lines and speeds up gravity along a geometric curve.
- **Pause & game over** — pause/resume mid-game, and a game-over screen with instant restart.

### Controls

| Action | Keys |
|---|---|
| Move left / right | Left Arrow / A, Right Arrow / D |
| Soft drop | Down Arrow / S |
| Hard drop | Space |
| Rotate CW / CCW | Up Arrow or X / Z |
| Hold | C or Left Shift |
| Pause | P |
| Restart (on game over) | R or Enter |

## Building & running

This project is a script module for the Timefall engine, so it requires a local Timefall
engine checkout to build and run against:

1. Set the `TIMEFALL_DIR` environment variable to your Timefall engine checkout.
2. Run `Assets/Scripts/Win-GenProjects.bat` to generate the Visual Studio solution via premake.
3. Build `TetrisClone.csproj` (Debug) — output is copied automatically to the Timefall editor's
   `Resources/Scripts` folder.
4. Open `TetrisClone.tfproj` in the Timefall editor and hit Play.
