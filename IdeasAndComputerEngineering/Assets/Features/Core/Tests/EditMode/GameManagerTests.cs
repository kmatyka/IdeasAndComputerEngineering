using System.Collections.Generic;
using NUnit.Framework;

namespace Battleships.Core.Tests
{
    public class GameManagerTests
    {
        private GameManager game;
        private readonly Coord water = new Coord(9, 9);
        private readonly Coord ship = new Coord(0, 0);

        [SetUp]
        public void SetUp()
        {
            game = new GameManager();
        }

        private static void PlaceFleet(IPlacementBoard board)
        {
            int row = 0;
            foreach (int length in Board.FleetLengths)
            {
                Assert.IsTrue(board.TryPlaceShip(new Ship(length), new Coord(0, row), Orientation.Horizontal));
                row++;
            }
        }

        private void StartMatch()
        {
            PlaceFleet(game.PlayerBoard);
            PlaceFleet(game.EnemyBoard);
            Assert.IsTrue(game.TryStartGame());
        }

        [Test]
        public void Setup_RequiresBothFleetsAndRejectsShots()
        {
            Assert.AreEqual(GameState.Setup, game.State);
            Assert.IsNull(game.Winner);
            Assert.IsFalse(game.TryStartGame());
            PlaceFleet(game.PlayerBoard);
            Assert.IsFalse(game.TryStartGame());
            Assert.IsFalse(game.TryShoot(Side.Player, ship));
            Assert.IsFalse(game.TryShoot(Side.Enemy, ship));
            Assert.AreEqual(CellState.Unknown, game.EnemyTargets.GetCellState(ship));
        }

        [Test]
        public void Setup_RejectsFiveShipsWithWrongLengths()
        {
            PlaceFleet(game.PlayerBoard);
            for (int row = 0; row < 5; row++)
                Assert.IsTrue(game.EnemyBoard.TryPlaceShip(new Ship(2), new Coord(0, row), Orientation.Horizontal));
            Assert.IsFalse(game.TryStartGame());
            Assert.AreEqual(GameState.Setup, game.State);
        }

        [Test]
        public void Start_AnnouncesPlayerTurnOnceAndLocksPlacement()
        {
            var turns = new List<GameState>();
            game.OnTurnChanged += turns.Add;
            StartMatch();
            Assert.IsFalse(game.TryStartGame());
            Assert.IsFalse(game.PlayerBoard.TryPlaceShip(new Ship(2), new Coord(0, 8), Orientation.Horizontal));
            Assert.IsFalse(game.EnemyBoard.TryPlaceShip(new Ship(2), new Coord(0, 8), Orientation.Horizontal));
            CollectionAssert.AreEqual(new[] { GameState.PlayerTurn }, turns);
        }

        [Test]
        public void HitAndMiss_BothPassTheTurnAndUpdateOnlyTheTargetBoard()
        {
            StartMatch();
            var results = new List<ShotResult>();
            game.OnShotFired += (side, target, result) => results.Add(result);

            Assert.IsTrue(game.TryShoot(Side.Player, ship));
            Assert.AreEqual(GameState.EnemyTurn, game.State);
            Assert.AreEqual(CellState.Hit, game.PlayerTargets.GetCellState(ship));
            Assert.AreEqual(CellState.Unknown, game.EnemyTargets.GetCellState(ship));
            Assert.IsTrue(game.TryShoot(Side.Enemy, water));
            Assert.AreEqual(GameState.PlayerTurn, game.State);
            Assert.AreEqual(CellState.Miss, game.EnemyTargets.GetCellState(water));
            CollectionAssert.AreEqual(new[] { ShotResult.Hit, ShotResult.Miss }, results);
        }

        [Test]
        public void InvalidShots_DoNotEmitEventsOrUseTheTurn()
        {
            StartMatch();
            game.TryShoot(Side.Player, water);
            game.TryShoot(Side.Enemy, water);
            int events = 0;
            game.OnShotFired += (side, target, result) => events++;
            game.OnTurnChanged += state => events++;

            Assert.IsFalse(game.TryShoot(Side.Player, water));
            Assert.IsFalse(game.TryShoot(Side.Enemy, ship));
            Assert.IsFalse(game.TryShoot(Side.Player, new Coord(-1, 0)));
            Assert.IsFalse(game.TryShoot(Side.Player, new Coord(0, Board.Size)));
            Assert.AreEqual(GameState.PlayerTurn, game.State);
            Assert.AreEqual(0, events);
        }

        [Test]
        public void ShotListener_CannotFireBeforeTurnNotification()
        {
            StartMatch();
            game.OnShotFired += (side, target, result) =>
                Assert.IsFalse(game.TryShoot(Side.Enemy, water));
            Assert.IsTrue(game.TryShoot(Side.Player, ship));
            Assert.AreEqual(CellState.Unknown, game.EnemyTargets.GetCellState(water));
        }

        [TestCase(Side.Player)]
        [TestCase(Side.Enemy)]
        public void LastShip_EndsMatchOnceAndStopsAllFurtherShots(Side winner)
        {
            StartMatch();
            Side loser = winner == Side.Player ? Side.Enemy : Side.Player;
            int misses = 0;
            int sunk = 0;
            int endings = 0;
            var events = new List<string>();
            game.OnShotFired += (side, target, result) => events.Add(result.ToString());
            game.OnShipSunk += (side, target) =>
            {
                Assert.AreEqual(winner, side);
                sunk++;
                events.Add("Ship");
            };
            game.OnTurnChanged += state => events.Add("Turn");
            game.OnGameOver += side =>
            {
                Assert.AreEqual(winner, side);
                Assert.AreEqual(GameState.GameOver, game.State);
                endings++;
                events.Add("End");
            };

            for (int row = 0; row < Board.FleetLengths.Count; row++)
            {
                for (int column = 0; column < Board.FleetLengths[row]; column++)
                {
                    if (game.State == (loser == Side.Player ? GameState.PlayerTurn : GameState.EnemyTurn))
                    {
                        var miss = new Coord(misses % Board.Size, 5 + misses / Board.Size);
                        Assert.IsTrue(game.TryShoot(loser, miss));
                        misses++;
                    }

                    events.Clear();
                    Assert.IsTrue(game.TryShoot(winner, new Coord(column, row)));
                }
            }

            Assert.AreEqual(5, sunk);
            Assert.AreEqual(winner, game.Winner);
            Assert.IsFalse(game.TryShoot(loser, water));
            Assert.IsFalse(game.TryShoot(winner, water));
            Assert.IsFalse(game.TryStartGame());
            Assert.AreEqual(1, endings);
            CollectionAssert.AreEqual(new[] { "Sunk", "Ship", "End" }, events);
        }
    }
}
