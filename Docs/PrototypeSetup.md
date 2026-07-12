# Offline Combat Prototype Setup

## Scene hierarchy

Create a scene named `PrototypeScene` with:

- `GameManager`
- `Player`
- `Enemy`
- `PlayerCover`
- `EnemyCover`
- `Main Camera`
- `Directional Light`
- `Ground`

Use capsules for Player and Enemy, cubes for covers, and a plane for Ground.

## Player components

Attach these components to `Player`:

1. `CombatStateController`
2. `Health`
3. `WeaponShooter`

Assign:

- `Health.stateController` → Player's `CombatStateController`
- `WeaponShooter.aimCamera` → Main Camera
- `WeaponShooter.stateController` → Player's `CombatStateController`

## Enemy components

Attach these components to `Enemy`:

1. `CombatStateController`
2. `Health`
3. A collider

## Layer setup

Create layers:

- `Combatant`
- `Cover`
- `Environment`

Put Player and Enemy on `Combatant`.
Set `WeaponShooter.hittableLayers` to include `Combatant`, `Cover`, and `Environment`.

## First manual test

1. Enter Play Mode.
2. Change Player state from `Hidden` to `Aiming` through a temporary test script or Inspector debug control.
3. Point Main Camera toward Enemy.
4. Call `WeaponShooter.TryShoot()`.
5. Confirm Enemy health changes from 100 to 75.
6. Confirm Player state returns to `Hidden`.

## Expected protections

- Shooting while not aiming is rejected.
- Invalid state transitions are rejected.
- Zero or negative damage is rejected.
- Health never drops below zero.
- A dead combatant cannot leave the `Dead` state.
- Missing references produce clear Unity Console errors instead of null-reference crashes.

## Next implementation

The next feature should add a small player input/controller layer for:

- Hold to aim
- Release or tap to shoot
- Return to cover

Do not add animation, online multiplayer, league features, or final art yet.
