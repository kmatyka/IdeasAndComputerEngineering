using System;
using System.Collections.Generic;
using Battleships.Core;
using NUnit.Framework;

namespace Battleships.AI.Tests
{
    public class HuntTargetStrategyTests
    {
        private sealed class FixedHuntStrategy : IShotStrategy
        {
            private readonly Coord fixedTarget;
            public int Calls { get; private set; }

            public FixedHuntStrategy(Coord fixedTarget)
            {
                this.fixedTarget = fixedTarget;
            }

            public Coord NextShot(IBoardView enemyBoard)
            {
                Calls++;
                return fixedTarget;
            }
        }

        [Test]
        public void NextShot_WhenBoardViewIsNull_ThrowsArgumentNullException()
        {
            var strategy = new HuntTargetStrategy(new Random(1));

            Assert.Throws<ArgumentNullException>(() => strategy.NextShot(null));
        }

        [Test]
        public void Constructor_WithNullRandom_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new HuntTargetStrategy(null));
            Assert.Throws<ArgumentNullException>(() => new HuntTargetStrategy(null, new FixedHuntStrategy(new Coord(0, 0))));
        }

        [Test]
        public void Constructor_WithNullHuntStrategy_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new HuntTargetStrategy(new Random(1), null));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void Constructor_WithNonPositiveBoardSize_ThrowsArgumentOutOfRangeException(int size)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new HuntTargetStrategy(new Random(1), size));
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new HuntTargetStrategy(new Random(1), new FixedHuntStrategy(new Coord(0, 0)), size));
        }

        [Test]
        public void NextShot_WhenAllCellsShot_ThrowsInvalidOperationException()
        {
            var board = new FakeBoardView();
            board.MarkAll(CellState.Miss);
            var strategy = new HuntTargetStrategy(new Random(1));

            Assert.Throws<InvalidOperationException>(() => strategy.NextShot(board));
        }

        [Test]
        public void NextShot_CoversEntireBoardWithoutDuplicates()
        {
            var board = new FakeBoardView();
            IShotStrategy strategy = new HuntTargetStrategy(new Random(12345));
            var shots = new HashSet<Coord>();

            int totalCells = Board.Size * Board.Size;
            for (int i = 0; i < totalCells; i++)
            {
                Coord target = strategy.NextShot(board);

                Assert.That(target.Column, Is.InRange(0, Board.Size - 1));
                Assert.That(target.Row, Is.InRange(0, Board.Size - 1));
                Assert.IsTrue(shots.Add(target), $"Duplicate shot at {target} on turn {i}.");

                board.SetCellState(target, CellState.Miss);
            }

            Assert.AreEqual(totalCells, shots.Count);
        }

        [Test]
        public void NextShot_WithSameSeed_ProducesIdenticalSequence_AndDiffersAcrossSeeds()
        {
            List<Coord> firstRun = PlayStandardFleet(new HuntTargetStrategy(new Random(42)));
            List<Coord> secondRun = PlayStandardFleet(new HuntTargetStrategy(new Random(42)));
            List<Coord> differentSeedRun = PlayStandardFleet(new HuntTargetStrategy(new Random(99)));

            CollectionAssert.AreEqual(firstRun, secondRun);
            CollectionAssert.AreNotEqual(firstRun, differentSeedRun);
        }

        [Test]
        public void NextShot_ReusedAcrossMatches_SinksSecondFleetWithoutDuplicates()
        {
            var strategy = new HuntTargetStrategy(new Random(2026));

            List<Coord> firstMatch = PlayStandardFleet(strategy);
            List<Coord> secondMatch = PlayStandardFleet(strategy);

            Assert.AreEqual(firstMatch.Count, new HashSet<Coord>(firstMatch).Count);
            Assert.AreEqual(secondMatch.Count, new HashSet<Coord>(secondMatch).Count);
        }

        [Test]
        public void NextShot_WithCustomHuntStrategy_DelegatesInHuntMode_AndTargetsAfterHit()
        {
            var huntTarget = new Coord(9, 9);
            var customHunt = new FixedHuntStrategy(huntTarget);
            var strategy = new HuntTargetStrategy(new Random(7), customHunt);
            var board = new FakeBoardView();

            Assert.AreEqual(huntTarget, strategy.NextShot(board));
            Assert.AreEqual(1, customHunt.Calls);

            board.SetCellState(new Coord(4, 4), CellState.Hit);
            Coord targetShot = strategy.NextShot(board);

            Assert.AreEqual(1, customHunt.Calls);
            Assert.AreNotEqual(huntTarget, targetShot);
            Assert.That(IsOrthogonalNeighbor(new Coord(4, 4), targetShot), Is.True);
        }

        [Test]
        public void NextShot_AfterSingleHitInCenter_SelectsOrthogonalNeighbor()
        {
            var board = new FakeBoardView();
            var hit = new Coord(4, 5);
            board.SetCellState(hit, CellState.Hit);
            var expected = new HashSet<Coord>
            {
                new Coord(3, 5),
                new Coord(5, 5),
                new Coord(4, 4),
                new Coord(4, 6)
            };

            for (int seed = 0; seed < 20; seed++)
            {
                var strategy = new HuntTargetStrategy(new Random(seed));
                Coord target = strategy.NextShot(board);

                Assert.IsTrue(expected.Contains(target), $"Unexpected target {target} for seed {seed}.");
            }
        }

        [TestCase(0, 0)]
        [TestCase(9, 9)]
        [TestCase(0, 9)]
        [TestCase(9, 0)]
        public void NextShot_AfterSingleHitInCorner_SelectsOnlyInBoundsOrthogonalNeighbor(int column, int row)
        {
            var board = new FakeBoardView();
            var hit = new Coord(column, row);
            board.SetCellState(hit, CellState.Hit);

            for (int seed = 0; seed < 15; seed++)
            {
                var strategy = new HuntTargetStrategy(new Random(seed));
                Coord target = strategy.NextShot(board);

                Assert.That(target.Column, Is.InRange(0, Board.Size - 1));
                Assert.That(target.Row, Is.InRange(0, Board.Size - 1));
                Assert.IsTrue(IsOrthogonalNeighbor(hit, target));
            }
        }

        [Test]
        public void NextShot_AfterSingleHit_SkipsAlreadyShotNeighbors()
        {
            var board = new FakeBoardView();
            board.SetCellState(new Coord(4, 4), CellState.Hit);
            board.SetCellState(new Coord(3, 4), CellState.Miss);
            board.SetCellState(new Coord(5, 4), CellState.Sunk);
            board.SetCellState(new Coord(4, 3), CellState.Miss);

            var strategy = new HuntTargetStrategy(new Random(1));

            Assert.AreEqual(new Coord(4, 5), strategy.NextShot(board));
        }

        [Test]
        public void NextShot_AfterTwoHorizontalHits_ContinuesAlongHorizontalAxis()
        {
            var board = new FakeBoardView();
            board.SetCellState(new Coord(4, 5), CellState.Hit);
            board.SetCellState(new Coord(5, 5), CellState.Hit);
            var expected = new HashSet<Coord> { new Coord(3, 5), new Coord(6, 5) };

            for (int seed = 0; seed < 20; seed++)
            {
                var strategy = new HuntTargetStrategy(new Random(seed));
                Coord target = strategy.NextShot(board);

                Assert.IsTrue(expected.Contains(target), $"Expected horizontal endpoint, got {target}.");
            }
        }

        [Test]
        public void NextShot_AfterTwoVerticalHits_ContinuesAlongVerticalAxis()
        {
            var board = new FakeBoardView();
            board.SetCellState(new Coord(4, 5), CellState.Hit);
            board.SetCellState(new Coord(4, 6), CellState.Hit);
            var expected = new HashSet<Coord> { new Coord(4, 4), new Coord(4, 7) };

            for (int seed = 0; seed < 20; seed++)
            {
                var strategy = new HuntTargetStrategy(new Random(seed));
                Coord target = strategy.NextShot(board);

                Assert.IsTrue(expected.Contains(target), $"Expected vertical endpoint, got {target}.");
            }
        }

        [Test]
        public void NextShot_WhenOneAxisEndIsBlocked_ReversesToOpenEnd()
        {
            // Blocked by Miss on the right -> must shoot left.
            var missBlocked = new FakeBoardView();
            missBlocked.SetCellState(new Coord(4, 5), CellState.Hit);
            missBlocked.SetCellState(new Coord(5, 5), CellState.Hit);
            missBlocked.SetCellState(new Coord(6, 5), CellState.Miss);
            Assert.AreEqual(new Coord(3, 5), new HuntTargetStrategy(new Random(1)).NextShot(missBlocked));

            // Blocked by Sunk on the left -> must shoot right.
            var sunkBlocked = new FakeBoardView();
            sunkBlocked.SetCellState(new Coord(3, 5), CellState.Sunk);
            sunkBlocked.SetCellState(new Coord(4, 5), CellState.Hit);
            sunkBlocked.SetCellState(new Coord(5, 5), CellState.Hit);
            Assert.AreEqual(new Coord(6, 5), new HuntTargetStrategy(new Random(1)).NextShot(sunkBlocked));

            // Blocked by board bottom edge -> must shoot upward.
            var edgeBlocked = new FakeBoardView();
            edgeBlocked.SetCellState(new Coord(2, 8), CellState.Hit);
            edgeBlocked.SetCellState(new Coord(2, 9), CellState.Hit);
            Assert.AreEqual(new Coord(2, 7), new HuntTargetStrategy(new Random(1)).NextShot(edgeBlocked));
        }

        [Test]
        public void NextShot_AfterShipIsSunk_ReturnsToHuntMode()
        {
            var huntTarget = new Coord(9, 9);
            var customHunt = new FixedHuntStrategy(huntTarget);
            var strategy = new HuntTargetStrategy(new Random(5), customHunt);

            var board = new FakeBoardView();
            board.SetCellState(new Coord(2, 2), CellState.Sunk);
            board.SetCellState(new Coord(3, 2), CellState.Sunk);
            board.SetCellState(new Coord(4, 2), CellState.Sunk);

            Assert.AreEqual(huntTarget, strategy.NextShot(board));
            Assert.AreEqual(1, customHunt.Calls);
        }

        [Test]
        public void NextShot_AdjacentParallelShips_FallsBackToOrthogonalNeighborsWhenFalseAxisBlocked()
        {
            // Snapshot check: vertical run (3,2)-(3,3) is blocked at (3,1) and (3,4) by misses.
            var snapshot = new FakeBoardView();
            snapshot.SetCellState(new Coord(3, 1), CellState.Miss);
            snapshot.SetCellState(new Coord(3, 2), CellState.Hit);
            snapshot.SetCellState(new Coord(3, 3), CellState.Hit);
            snapshot.SetCellState(new Coord(3, 4), CellState.Miss);

            var expectedFallback = new HashSet<Coord>
            {
                new Coord(2, 2),
                new Coord(4, 2),
                new Coord(2, 3),
                new Coord(4, 3)
            };

            Coord next = new HuntTargetStrategy(new Random(11)).NextShot(snapshot);
            Assert.IsTrue(expectedFallback.Contains(next), $"Expected orthogonal fallback cell, got {next}.");

            // Full simulation of two touching horizontal ships after hitting both in the middle column.
            for (int seed = 0; seed < 10; seed++)
            {
                var board = new FakeShipBoard();
                board.PlaceShip(new Coord(2, 2), 3, Orientation.Horizontal);
                board.PlaceShip(new Coord(2, 3), 3, Orientation.Horizontal);

                Assert.AreEqual(ShotResult.Hit, board.Shoot(new Coord(3, 2)));
                Assert.AreEqual(ShotResult.Hit, board.Shoot(new Coord(3, 3)));

                var strategy = new HuntTargetStrategy(new Random(seed));
                int followUpShots = 0;

                while (!board.AllShipsSunk)
                {
                    Coord shot = strategy.NextShot(board);
                    ShotResult result = board.Shoot(shot);
                    Assert.AreNotEqual(ShotResult.AlreadyShot, result);
                    followUpShots++;
                }

                // 4 remaining ship cells + at most 2 vertical misses + at most 2 horizontal end misses = 8.
                Assert.That(followUpShots, Is.LessThanOrEqualTo(10),
                    $"Expected touching parallel ships to sink quickly, took {followUpShots} follow-up shots (seed {seed}).");
            }
        }

        [Test]
        public void NextShot_TouchingPerpendicularShips_SinksBothWithoutWandering()
        {
            for (int seed = 0; seed < 10; seed++)
            {
                var board = new FakeShipBoard();
                board.PlaceShip(new Coord(2, 2), 3, Orientation.Horizontal);
                board.PlaceShip(new Coord(3, 3), 3, Orientation.Vertical);

                // First hit touches the junction of both ships.
                Assert.AreEqual(ShotResult.Hit, board.Shoot(new Coord(3, 2)));
                Assert.AreEqual(ShotResult.Hit, board.Shoot(new Coord(3, 3)));

                var strategy = new HuntTargetStrategy(new Random(seed));
                int followUpShots = 0;

                while (!board.AllShipsSunk)
                {
                    Coord shot = strategy.NextShot(board);
                    ShotResult result = board.Shoot(shot);
                    Assert.AreNotEqual(ShotResult.AlreadyShot, result);
                    followUpShots++;
                }

                // 4 remaining ship cells + a few boundary misses; never wanders into random hunt.
                Assert.That(followUpShots, Is.LessThanOrEqualTo(9),
                    $"Expected perpendicular touching ships to sink quickly, took {followUpShots} follow-up shots (seed {seed}).");
            }
        }

        [TestCase(Orientation.Horizontal, 4, 3, 5, 4, 5)] // interior hit on horizontal ship
        [TestCase(Orientation.Horizontal, 4, 3, 5, 3, 5)] // endpoint hit on horizontal ship
        [TestCase(Orientation.Vertical, 5, 6, 2, 6, 4)]   // interior hit on vertical ship
        [TestCase(Orientation.Vertical, 5, 6, 2, 6, 2)]   // endpoint hit on vertical ship
        public void NextShot_AfterFirstHitOnSingleShip_SinksShipWithinTightShotBound(
            Orientation orientation,
            int length,
            int startCol,
            int startRow,
            int firstHitCol,
            int firstHitRow)
        {
            for (int seed = 0; seed < 15; seed++)
            {
                var board = new FakeShipBoard();
                board.PlaceShip(new Coord(startCol, startRow), length, orientation);
                Assert.AreEqual(ShotResult.Hit, board.Shoot(new Coord(firstHitCol, firstHitRow)));

                var strategy = new HuntTargetStrategy(new Random(seed));
                int followUpShots = 0;

                while (!board.AllShipsSunk)
                {
                    Coord shot = strategy.NextShot(board);
                    ShotResult result = board.Shoot(shot);
                    Assert.AreNotEqual(ShotResult.AlreadyShot, result);
                    followUpShots++;
                }

                // Exact worst-case bound after first hit: (length - 1) hits + at most 3 misses = length + 2.
                Assert.That(followUpShots, Is.LessThanOrEqualTo(length + 2),
                    $"Ship of length {length} ({orientation}) took {followUpShots} follow-up shots (seed {seed}).");
            }
        }

        [Test]
        public void NextShot_FullStandardFleet_SinksAllLayoutsAndOutperformsRandomStrategy()
        {
            var layouts = new Action<FakeShipBoard>[]
            {
                PlaceSpreadOutFleet,
                PlaceEdgeFleet,
                PlaceTouchingFleet
            };

            const int seedsPerLayout = 20;
            int totalHuntTargetShots = 0;
            int totalRandomShots = 0;
            int totalGames = layouts.Length * seedsPerLayout;

            for (int layoutIndex = 0; layoutIndex < layouts.Length; layoutIndex++)
            {
                for (int seed = 1; seed <= seedsPerLayout; seed++)
                {
                    var huntBoard = new FakeShipBoard();
                    layouts[layoutIndex](huntBoard);
                    int huntShots = SimulateFullGame(huntBoard, new HuntTargetStrategy(new Random(seed * 31 + layoutIndex)));
                    totalHuntTargetShots += huntShots;

                    var randomBoard = new FakeShipBoard();
                    layouts[layoutIndex](randomBoard);
                    int randomShots = SimulateFullGame(randomBoard, new RandomStrategy(new Random(seed * 31 + layoutIndex)));
                    totalRandomShots += randomShots;
                }
            }

            double huntTargetAverage = (double)totalHuntTargetShots / totalGames;
            double randomAverage = (double)totalRandomShots / totalGames;

            Assert.That(huntTargetAverage, Is.LessThan(randomAverage - 15.0),
                $"Expected HuntTargetStrategy ({huntTargetAverage:F1} avg shots) to significantly outperform RandomStrategy ({randomAverage:F1} avg shots).");
        }

        private static bool IsOrthogonalNeighbor(Coord a, Coord b)
        {
            int deltaColumn = Math.Abs(a.Column - b.Column);
            int deltaRow = Math.Abs(a.Row - b.Row);
            return deltaColumn + deltaRow == 1;
        }

        private static List<Coord> PlayStandardFleet(IShotStrategy strategy)
        {
            var board = new FakeShipBoard();
            PlaceSpreadOutFleet(board);
            var shots = new List<Coord>();

            while (!board.AllShipsSunk)
            {
                Coord target = strategy.NextShot(board);
                Assert.AreNotEqual(ShotResult.AlreadyShot, board.Shoot(target));
                shots.Add(target);
            }

            return shots;
        }

        private static int SimulateFullGame(FakeShipBoard board, IShotStrategy strategy)
        {
            var seen = new HashSet<Coord>();

            while (!board.AllShipsSunk)
            {
                Coord target = strategy.NextShot(board);
                Assert.IsTrue(seen.Add(target), $"Duplicate shot at {target}.");
                Assert.AreNotEqual(ShotResult.AlreadyShot, board.Shoot(target));
            }

            return board.ShotsFired;
        }

        private static void PlaceSpreadOutFleet(FakeShipBoard board)
        {
            board.PlaceShip(new Coord(0, 0), 5, Orientation.Horizontal);
            board.PlaceShip(new Coord(9, 1), 4, Orientation.Vertical);
            board.PlaceShip(new Coord(2, 4), 3, Orientation.Horizontal);
            board.PlaceShip(new Coord(5, 6), 3, Orientation.Vertical);
            board.PlaceShip(new Coord(1, 8), 2, Orientation.Horizontal);
        }

        private static void PlaceEdgeFleet(FakeShipBoard board)
        {
            board.PlaceShip(new Coord(0, 0), 5, Orientation.Vertical);
            board.PlaceShip(new Coord(6, 0), 4, Orientation.Horizontal);
            board.PlaceShip(new Coord(9, 7), 3, Orientation.Vertical);
            board.PlaceShip(new Coord(0, 9), 3, Orientation.Horizontal);
            board.PlaceShip(new Coord(4, 9), 2, Orientation.Horizontal);
        }

        private static void PlaceTouchingFleet(FakeShipBoard board)
        {
            board.PlaceShip(new Coord(2, 2), 5, Orientation.Horizontal);
            board.PlaceShip(new Coord(2, 3), 4, Orientation.Horizontal);
            board.PlaceShip(new Coord(2, 4), 3, Orientation.Horizontal);
            board.PlaceShip(new Coord(7, 2), 3, Orientation.Vertical);
            board.PlaceShip(new Coord(6, 3), 2, Orientation.Vertical);
        }
    }
}
