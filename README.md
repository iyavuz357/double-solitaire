# Double Solitaire

A 2D, two-player, real-time solitaire game for mobile (portrait), built with **Unity 6** and **C#**. Each player plays their own Klondike board and uses their foundation piles to attack the opponent's.

> This repository contains **source code only**. Art, audio, scenes and third-party assets are not included, so it is meant to be read rather than opened and played.

## Game rules in short

- Each player has a 52-card deck, 7 tableau columns and 4 foundations, with standard Klondike rules and single-card draw.
- A foundation can attack the opponent's foundation of the **same suit**. The higher top card wins, and the loser drops as many cards as the difference back into their own stock.
- Ability cards are shuffled into the stock after the deal:
  - **Bomb:** hidden from the opponent; sends the attacker's whole pile back to their stock.
  - **Shield:** visible to the opponent; blocks one attack, then breaks.
- Matches are timed. Completing all foundations wins instantly; otherwise the highest score wins.

## Architecture

1. **Game logic does not depend on Unity.** `Core` is plain C#, enforced by `noEngineReferences` in its assembly definition, so it can later run on a server.
2. **State changes only through commands.** Every move is a command with `Validate()` and `Execute()`, and refers to cards by ID instead of object reference.
3. **The visual layer only listens and draws.** Core publishes events; views react to them and never change game state directly.
4. **Time and randomness are injected.** This keeps the logic deterministic and testable with fixed seeds.

## Project structure

| Path | Contents |
| --- | --- |
| `Scripts/Core/Cards`, `Piles`, `Board` | Card model, pile rules, player board |
| `Scripts/Core/Commands` | Moves, drawing, attacks, ability cards |
| `Scripts/Core/Events` | Event bus and game events |
| `Scripts/Core/Scoring`, `Match` | Scoring, match timer and result |
| `Scripts/Core/Randomness` | Seeded random and Fisher-Yates shuffle |
| `Scripts/Visual` | Board and card views, touch/mouse input, camera fitting, main menu |
| `Scripts/Tests/EditMode` | 92 unit tests for the core logic |
| `Scripts/Debug` | Console demo of the core logic |

The visual layer uses the Unity Input System, and card visuals rely on the third-party *uVegas* asset (not included). Code comments are in Turkish.

## Status

In development.

- [x] Core rules: Klondike, attacks, abilities, scoring, match result
- [x] Playable single board with drag-and-drop, tap-to-move and main menu
- [ ] Attacks and match flow connected to the visual layer
- [ ] AI opponent
- [ ] Animation and visual polish
- [ ] Online and hotseat modes
