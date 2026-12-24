using System;
using System.Collections.Generic;
using Battleships.Core;
using NUnit.Framework;

namespace Battleships.AI.Tests
{
    public class RandomStrategyTests
    {
        [Test]
        public void NextShot_CoversEntireBoardWithoutDuplicates()
        {
            var board = new FakeBoardView();
            IShotStrategy strategy = new RandomStrategy(new Random(12345));
            var shotStates = new[] { CellState.Miss, CellState.Hit, CellState.Sunk };
            var shots = new HashSet<Coord>();

            int totalCells = Board.Size * Board.Size;
            for (int i = 0; i < totalCells; i++)
            {
                Coord target = strategy.NextShot(board);

                Assert.That(target.Column, Is.InRange(0, Board.Size - 1));
                Assert.That(target.Row, Is.InRange(0, Board.Size - 1));
                Assert.IsTrue(shots.Add(target), $"Duplicate shot at {target} on turn {i}.");

                board.SetCellState(target, shotStates[i % shotStates.Length]);
            }

            Assert.AreEqual(totalCells, shots.Count);
        }

        [TestCase(0, 0)]
        [TestCase(9, 9)]
        [TestCase(4, 7)]
        public void NextShot_SelectsOnlyRemainingUnknownCell(int expectedColumn, int expectedRow)
        {
            var board = new FakeBoardView();
            var expected = new Coord(expectedColumn, expectedRow);

            for (int column = 0; column < Board.Size; column++)
            {
                for (int row = 0; row < Board.Size; row++)
                {
                    var coord = new Coord(column, row);
                    CellState state = (column + row) % 3 == 0
                        ? CellState.Miss
                        : (column + row) % 3 == 1 ? CellState.Hit : CellState.Sunk;
                    board.SetCellState(coord, state);
                }
            }

            board.SetCellState(expected, CellState.Unknown);
            var strategy = new RandomStrategy(new Random(7));

            Assert.AreEqual(expected, strategy.NextShot(board));
        }

        [Test]
        public void NextShot_WhenAllCellsShot_ThrowsInvalidOperationException()
        {
            var board = new FakeBoardView();
            board.MarkAll(CellState.Miss);
            var strategy = new RandomStrategy(new Random(1));

            Assert.Throws<InvalidOperationException>(() => strategy.NextShot(board));
        }

        [Test]
        public void NextShot_WhenBoardViewIsNull_ThrowsArgumentNullException()
        {
            var strategy = new RandomStrategy(new Random(1));

            Assert.Throws<ArgumentNullException>(() => strategy.NextShot(null));
        }

        [Test]
        public void NextShot_WithSameSeed_ProducesIdenticalSequence_AndDiffersAcrossSeeds()
        {
            List<Coord> firstRun = PlayFullBoard(new RandomStrategy(new Random(42)));
            List<Coord> secondRun = PlayFullBoard(new RandomStrategy(new Random(42)));
            List<Coord> differentSeedRun = PlayFullBoard(new RandomStrategy(new Random(99)));

            CollectionAssert.AreEqual(firstRun, secondRun);
            CollectionAssert.AreNotEqual(firstRun, differentSeedRun);
        }

        [Test]
        public void NextShot_ReusedAcrossMatches_CoversSecondBoardCompletely()
        {
            var strategy = new RandomStrategy(new Random(2026));

            List<Coord> firstMatch = PlayFullBoard(strategy);
            List<Coord> secondMatch = PlayFullBoard(strategy);

            Assert.AreEqual(Board.Size * Board.Size, new HashSet<Coord>(firstMatch).Count);
            Assert.AreEqual(Board.Size * Board.Size, new HashSet<Coord>(secondMatch).Count);
        }

        [Test]
        public void Constructor_WithNullRandom_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new RandomStrategy(null));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void Constructor_WithNonPositiveBoardSize_ThrowsArgumentOutOfRangeException(int size)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new RandomStrategy(new Random(1), size));
        }

        private static List<Coord> PlayFullBoard(IShotStrategy strategy)
        {
            var board = new FakeBoardView();
            int totalCells = Board.Size * Board.Size;
            var shots = new List<Coord>(totalCells);

            for (int i = 0; i < totalCells; i++)
            {
                Coord target = strategy.NextShot(board);
                shots.Add(target);
                board.SetCellState(target, CellState.Miss);
            }

            return shots;
        }
    }
}
