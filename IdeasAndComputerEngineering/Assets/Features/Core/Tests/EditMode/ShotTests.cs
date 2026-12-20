using System;
using NUnit.Framework;

namespace Battleships.Core.Tests
{
    public class ShotTests
    {
        private Board board;
        private Ship ship;
        private readonly Coord first = new Coord(2, 7);
        private readonly Coord last = new Coord(3, 7);
        private readonly Coord water = new Coord(7, 2);

        [SetUp]
        public void SetUp()
        {
            board = new Board();
            ship = new Ship(2);
            Assert.IsTrue(board.TryPlaceShip(ship, first, Orientation.Horizontal));
        }

        [Test]
        public void Miss_IsRecordedOnlyOnce()
        {
            Assert.AreEqual(ShotResult.Miss, board.Shoot(water));
            Assert.AreEqual(ShotResult.AlreadyShot, board.Shoot(water));
            Assert.AreEqual(CellState.Miss, board.GetCellState(water));
            Assert.AreEqual(0, ship.Hits);
        }

        [Test]
        public void RepeatedHit_DoesNotSinkTheShip()
        {
            Assert.AreEqual(ShotResult.Hit, board.Shoot(first));
            Assert.AreEqual(ShotResult.AlreadyShot, board.Shoot(first));
            Assert.AreEqual(1, ship.Hits);
            Assert.IsFalse(ship.IsSunk);
            Assert.IsFalse(board.AllShipsSunk);
        }

        [Test]
        public void FinalHit_SinksTheShipOnlyOnce()
        {
            board.Shoot(last);
            Assert.AreEqual(ShotResult.Sunk, board.Shoot(first));
            Assert.AreEqual(ShotResult.AlreadyShot, board.Shoot(last));
            Assert.AreEqual(ShotResult.AlreadyShot, board.Shoot(first));
            Assert.AreEqual(2, ship.Hits);
            Assert.IsTrue(ship.IsSunk);
            Assert.IsTrue(board.AllShipsSunk);
        }

        [Test]
        public void AllShipsSunk_RequiresEveryPlacedShip()
        {
            Assert.IsFalse(new Board().AllShipsSunk);
            var end = new Coord(7, 3);
            Assert.IsTrue(board.TryPlaceShip(new Ship(2), water, Orientation.Vertical));
            board.Shoot(first);
            board.Shoot(last);
            Assert.IsFalse(board.AllShipsSunk);
            board.Shoot(water);
            Assert.IsFalse(board.AllShipsSunk);
            Assert.AreEqual(ShotResult.Sunk, board.Shoot(end));
            Assert.IsTrue(board.AllShipsSunk);
        }

        [Test]
        public void OpponentView_HidesShipsAndWaterUntilShot()
        {
            IBoardView view = board.OpponentView;
            Assert.IsFalse(view is IBoard);
            Assert.AreEqual(CellState.Ship, board.GetCellState(first));
            Assert.AreEqual(CellState.Empty, board.GetCellState(water));
            Assert.AreEqual(CellState.Unknown, view.GetCellState(first));
            Assert.AreEqual(CellState.Unknown, view.GetCellState(water));

            board.Shoot(water);
            board.Shoot(first);
            Assert.AreEqual(CellState.Miss, view.GetCellState(water));
            Assert.AreEqual(CellState.Hit, view.GetCellState(first));
            Assert.AreEqual(CellState.Unknown, view.GetCellState(last));

            board.Shoot(last);
            Assert.AreEqual(CellState.Sunk, view.GetCellState(first));
            Assert.AreEqual(CellState.Sunk, view.GetCellState(last));
            Assert.AreEqual(CellState.Unknown, view.GetCellState(new Coord(0, 0)));
        }

        [TestCase(-1, 0)]
        [TestCase(0, -1)]
        [TestCase(10, 9)]
        [TestCase(9, 10)]
        public void InvalidCoordinates_ThrowWithoutChangingTheBoard(int column, int row)
        {
            var target = new Coord(column, row);
            Assert.Throws<ArgumentOutOfRangeException>(() => board.Shoot(target));
            Assert.Throws<ArgumentOutOfRangeException>(() => board.OpponentView.GetCellState(target));
            Assert.AreEqual(0, ship.Hits);
            Assert.AreEqual(ShotResult.Hit, board.Shoot(first));
        }
    }
}
