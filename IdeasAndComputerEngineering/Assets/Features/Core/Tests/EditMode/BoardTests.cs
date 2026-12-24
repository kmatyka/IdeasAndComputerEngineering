using System;
using NUnit.Framework;

namespace Battleships.Core.Tests
{
    public class BoardTests
    {
        private Board board;

        [SetUp]
        public void SetUp()
        {
            board = new Board();
        }

        [Test]
        public void NewBoard_HasTenRowsAndTenColumnsOfEmptyCells()
        {
            Assert.AreEqual(10, Board.Size);
            for (int column = 0; column < Board.Size; column++)
                for (int row = 0; row < Board.Size; row++)
                    Assert.AreEqual(CellState.Empty, board.GetCellState(new Coord(column, row)));
        }

        [Test]
        public void HorizontalShip_CanEndAtRightEdge()
        {
            var ship = new Ship(3);
            bool placed = board.TryPlaceShip(ship, new Coord(7, 2), Orientation.Horizontal);

            Assert.IsTrue(placed);
            CollectionAssert.AreEqual(new[] { new Coord(7, 2), new Coord(8, 2), new Coord(9, 2) },
                ship.Positions);
            Assert.AreEqual(0, ship.Hits);
            Assert.IsFalse(ship.IsSunk);
            foreach (var position in ship.Positions)
                Assert.AreEqual(CellState.Ship, board.GetCellState(position));
        }

        [Test]
        public void VerticalShip_CanEndAtBottomEdge()
        {
            var ship = new Ship(2);
            Assert.IsTrue(board.TryPlaceShip(ship, new Coord(4, 8), Orientation.Vertical));
            Assert.AreEqual(new Coord(4, 9), ship.Positions[1]);
            Assert.AreEqual(CellState.Ship, board.GetCellState(new Coord(4, 9)));
            Assert.AreEqual(CellState.Empty, board.GetCellState(new Coord(5, 8)));
        }

        [TestCase(-1, 0, Orientation.Horizontal)]
        [TestCase(0, -1, Orientation.Vertical)]
        [TestCase(10, 0, Orientation.Vertical)]
        [TestCase(0, 10, Orientation.Horizontal)]
        [TestCase(9, 5, Orientation.Horizontal)]
        [TestCase(5, 9, Orientation.Vertical)]
        public void OutsideBoard_RejectsPlacement(int column, int row, Orientation orientation)
        {
            var ship = new Ship(2);
            Assert.IsFalse(board.TryPlaceShip(ship, new Coord(column, row), orientation));
            Assert.IsEmpty(ship.Positions);
        }

        [Test]
        public void OverlapAtLastCell_LeavesBothShipsAndBoardUnchanged()
        {
            var first = new Ship(2);
            var second = new Ship(3);
            Assert.IsTrue(board.TryPlaceShip(first, new Coord(2, 0), Orientation.Vertical));
            Assert.IsFalse(board.TryPlaceShip(second, new Coord(0, 1), Orientation.Horizontal));

            Assert.IsEmpty(second.Positions);
            Assert.AreEqual(CellState.Empty, board.GetCellState(new Coord(0, 1)));
            Assert.AreEqual(CellState.Empty, board.GetCellState(new Coord(1, 1)));
            Assert.AreEqual(CellState.Ship, board.GetCellState(new Coord(2, 1)));
            Assert.IsTrue(board.TryPlaceShip(second, new Coord(0, 2), Orientation.Horizontal));
        }

        [Test]
        public void SameShip_CannotBePlacedTwice()
        {
            var ship = new Ship(2);
            Assert.IsTrue(board.TryPlaceShip(ship, new Coord(0, 0), Orientation.Horizontal));
            Assert.IsFalse(board.TryPlaceShip(ship, new Coord(0, 4), Orientation.Horizontal));
            Assert.AreEqual(CellState.Empty, board.GetCellState(new Coord(0, 4)));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void Ship_RequiresPositiveLength(int length)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Ship(length));
        }

        [Test]
        public void StandardFleet_FitsOnBoard()
        {
            CollectionAssert.AreEqual(new[] { 5, 4, 3, 3, 2 }, Board.FleetLengths);
            int row = 0;
            foreach (int length in Board.FleetLengths)
            {
                Assert.IsTrue(board.TryPlaceShip(new Ship(length), new Coord(0, row), Orientation.Horizontal));
                row++;
            }
        }
    }
}
