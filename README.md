# Cover Duel Mobile

A competitive mobile cover-shooter prototype inspired by simple hide–aim–shoot gameplay, redesigned around fair combat, tactical cover use, social play, and future league competition.

## Current milestone

Phase 1 — Offline Combat Prototype

Initial target loop:

1. Player starts hidden behind cover.
2. Player enters aiming state.
3. Player shoots using raycast hit detection.
4. Target receives damage.
5. Player returns to cover.
6. Match ends when one combatant reaches zero health.

## Planned development order

1. Offline combat foundation
2. Bot opponent
3. Mobile input and UI
4. Stable online 1v1
5. Friends and private rooms
6. League system
7. League-vs-League competition
8. Spectator mode

## Unity setup

- Unity 6 LTS
- 3D URP project
- C#
- Android first

## Development rules

- One feature per branch or pull request.
- Gameplay must work with gray-box assets before visual polish.
- Every gameplay system must have explicit validation and test cases.
- Online and league systems will not begin until offline combat is stable.
