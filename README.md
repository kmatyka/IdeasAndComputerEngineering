# Battleships 3D

## Match rules

Both sides place five ships of lengths 5, 4, 3, 3 and 2 on separate 10×10 boards. The player goes first. **Every valid shot ends the turn, including a hit or a sinking shot.** The match ends immediately when the last ship on either board sinks.

## Game logic

Create one `GameManager` per match or use the `Game` property on `GameManagerBehaviour`. The scene component is optional. The rules live in the plain C# assembly `Battleships.Core`.

1. Place ships through `PlayerBoard` and `EnemyBoard` using zero-based `Coord(column, row)` values. Subscribe to events before starting.
2. Call `TryStartGame()` after both fleets are complete. A successful start locks placement and announces `PlayerTurn`.
3. Call `TryShoot(Side.Player, target)` for a player click. For AI, pass `EnemyTargets` to the shot strategy, then call `TryShoot(Side.Enemy, target)`. Use `PlayerTargets` to display the enemy grid. These views hide unshot cells.
4. A rejected shot returns `false` without changing the turn or raising events. This includes repeats, invalid coordinates and shots outside the shooter's turn.

| Event | Arguments | When it fires |
| --- | --- | --- |
| `OnShotFired` | Shooter, coordinate, result | Once per valid shot |
| `OnShipSunk` | Shooter, final hit coordinate | After the shot that sinks a ship |
| `OnTurnChanged` | New game state | At the start and after each non-final shot |
| `OnGameOver` | Winning side | Once after the last ship sinks, instead of a turn change |

Use the shooter supplied by the event to identify who fired. The state already reflects the result. Schedule the next move from `OnTurnChanged`. Unsubscribe scene listeners when they are disabled.

## Tests

In Unity, open **Window → General → Test Runner → EditMode** and run `Battleships.Core.Tests`. The game state tests cover setup, turn changes, rejected shots, event order and both winners.
