# Levels 4-6: ideas for later

Written on 3 December 2026. **Postponed**: Assignment 14-15 comes first.
Nothing here is built or tested. The numbers are calculated from the shadow formula and must be tuned in Play.

## Goal
Harder and more interesting levels on the same one-screen camera (x -8.9..8.9, y -5..5):
bridges at an angle, bridges that connect different heights, and two floors.
Difficulty must come from order and timing: the lantern position for a bridge and the position
that stops an enemy have to be different (the rule from the 17 November playtest).

## Formulas used below
- Block 2 x 0.8 at depth 5, lantern depth 10, rail y = 4, lantern x = -6..6. So the shadow is a 4 x 1.6 copy:
  `shadow = 2 * block - lantern` (for x and for y).
- Bridge with its top at height `h`: block centre y = `(h + 3.2) / 2` (ground h = -2 gives 0.6, h = 1.2 gives 2.2).
- Flat bridge over the gap `[a, b]` with block x = `bx`: it works for lantern x in `[2bx - 2 - a, 2bx + 2 - b]`.
- An enemy is lit within distance 6 of the lantern. Horizontal reach = `sqrt(36 - (4 - enemyY)^2)`:
  y -1.6: 2.15, y -0.8: 3.6, y 1.6: 5.5, y 2.4: 5.8.
  **Enemies on an upper floor are lit from much farther**, so they must stand far from the bridge positions.

## What is already ready
- Themes: `WallTile_Frost / Ash / Overgrown`, `Ground_Frost / Ash / Overgrown`,
  `DoorArch_*` and `SpawnDoor_*` for the same themes.
- Backgrounds: `Prefabs/Backgrounds/Bg_04` (frost), `Bg_05` (ash), `Bg_06` (overgrown).
- Suggested ambient light: 4 = (0.70, 0.80, 1.00) x 0.30, 5 = (1.00, 0.75, 0.65) x 0.40, 6 = (0.75, 0.95, 0.80) x 0.28.

## Level 4: Frozen Slopes (frost, `Bg_04`)
**New idea:** sloped bridges. The hero walks up onto a higher ledge and down again.

```
                   [S]  shelter slab          (eye) Shooter
        [block /]                 [block \]
                       ___B___
              bridge /        \ bridge            door
 start ___A___     /            \     ___C_______[ ]
```

| Part | Draft values |
|---|---|
| Hero start | (-8.3, -1.4) |
| Ground A | x -8.9..-3.5, top -2 |
| Ledge B | x -0.5..3, top -1.2 |
| Ground C | x 6..8.9, top -2, door at about 8.2 |
| Block 1 | centre (-1.9, 0.81), rotation +15. Bridge A to B for lantern x about -2.35..-1.65 |
| Block 2 | centre (4.15, 0.81), rotation -15. Bridge B to C for lantern x about 3.65..4.35 |
| Shooter | about (8.4, 1.6), looks left |
| Shelter slab | about (5.75, 2.8), hides the Shooter while the lantern is at bridge 2 |
| Par time | 20 s |

**Solution idea:** bridge 1; on the ledge move the lantern far right to blind the Shooter;
at the end of the ledge come back to bridge 2 and cross before the Shooter finishes aiming.
**Punished:** moving the light while on a slope; parking at bridge 2 early (shot from the shelter).

## Level 5: Ash Stairway (ash, `Bg_05`)
**New idea:** two floors. The lower floor goes right, a stairway door takes the hero upstairs,
the upper floor goes left to the exit.

```
 (eye)  [exit]            [block]
 ______________________          _____[stair out]___   upper floor, hero walks left
                    [block]
 start ______           _______(Charger)___[stair in]  lower floor, hero walks right
```

| Part | Draft values |
|---|---|
| Lower ground | top -2: x -8.9..-3 and x 0..8.9 |
| Lower block | (-1.5, 0.6). Bridge for lantern x -2..-1 |
| Charger | home (5.5, -1.6). Lit for lantern x 3.35..6 |
| Stairway door | in at about (8.2, -1.4), out at about (8.2, 1.8); the hero turns left |
| Upper floor | top 1.2: x 3..8.9 and x -8.9..0 |
| Upper block | (2, 2.2). Bridge for lantern x 2..3 |
| Shooter | (-8.3, 2.4), looks right. Lit for lantern x -6..-2.5 |
| Exit door | about (-6.5, 1.9) |
| Par time | 28 s |

**Solution idea:** lower bridge; rush the light right to freeze the Charger; upstairs, hold the upper
bridge, then run the light to the left end to blind the Shooter.
**Punished:** leaving the lower bridge late; staying at the upper bridge after crossing.

## Level 6: The Overgrown Tower (overgrown, `Bg_06`)
**Idea:** all three enemies, two floors, one brazier as a checkpoint at the stairway exit.

| Part | Draft values |
|---|---|
| Lower ground | top -2: x -8.9..-5 and x -2..8.9 |
| Lower block | (-3.5, 0.6). Bridge for lantern x -4..-3 |
| Patroller | waypoints (2, -0.8) and (4, -0.8) |
| Charger | home (6.5, -1.6). Lit for lantern x 4.35..6 |
| Stairway door | in about (8.3, -1.4), out about (8.3, 1.8) |
| Checkpoint with brazier | upper floor, about (7.2, 1.2) |
| Upper floor | top 1.2: x 5..8.9, x -1..2, x -8.9..-4 |
| Upper block A | (3, 2.2). Bridge over x 2..5 for lantern x 2..3 |
| Upper block B | (-2.5, 2.2). Bridge over x -4..-1 for lantern x -3..-2 |
| Shooter | (-8.3, 2.4), looks right. Lit for lantern x -6..-2.5 |
| Exit door | about (-6.5, 1.9) |
| Par time | 35 s |

**Solution idea:** lower bridge; move right early enough to stop the Patroller and then the Charger;
upstairs cross bridge A, then use the narrow window -3..-2.5, which is bridge B and a blinded Shooter at once.
**Punished:** taking the wide end of window B (-2.5..-2) while the Shooter can still see the hero.

## How to get the hero upstairs
1. **Stairway door (recommended):** a trigger that moves the hero to the exit point and flips the walking direction.
   Little code, no new physics.
2. **Ramp plus a one-way upper floor** (`PlatformEffector2D`): looks nicer, but the junction of the ramp and
   the floor is a physics risk. A plain ramp under a solid upper floor does not work: the hero hits it from below.

## Code needed
- `Hero`: a walking direction (+1 / -1) used for the speed and the edge look-ahead, and the sprite flip.
- A small `StairDoor` script (target point, new direction). A respawn must restore the direction of the checkpoint.
- No change to `BlockShadow` or `FloatingBlock` for sloped bridges: rotate the block and, by hand in the prefab,
  the `Visual` child by the same angle.
- `MainMenu`: three more level select buttons (`PlayLevel(3..5)`) and locks.
- Three `LevelData` assets, three layout prefabs, `LevelList`.

## Prototype first (1-2 hours)
- [ ] Sloped bridge: can the hero (capsule collider) walk up and down? `groundCheckDistance` (0.6) will probably
  need about 0.75. Is there a lip at the joints, and is a lantern window of about 0.7 fair on a phone?
- [ ] Moving the lantern while the hero stands on a slope: no jitter, no push through the ground.
- [ ] Upper bridge shadows hang 1.6 below their top (down to -0.4): they must not touch a hero on the lower floor.
- [ ] Upper blocks (y 1.8..2.6) are drawn over a hero on the upper floor, and lower blocks (y 0.2..1.0) come close
  to the upper floor slab. Check that it is still readable.
- [ ] The rail and the lantern must not cover the upper floor.
- [ ] If slopes fail: build levels 4-6 with flat bridges and the stairway door only.

## After building
- Play every level by hand on a phone and ask one new player.
- Check that no level can be finished with one lantern position.
- Update `docs/CONTEXT.md`, `DECISIONS.md` and the README.

Estimate: about 2 days.
