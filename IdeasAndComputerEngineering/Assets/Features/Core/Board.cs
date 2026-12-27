using System;
using System.Collections.Generic;

namespace Battleships.Core
{
    public sealed class Board : IBoard
    {
        public const int Size = 10;
        public static IReadOnlyList<int> FleetLengths { get; } =
            Array.AsReadOnly(new[] { 5, 4, 3, 3, 2 });

        private readonly Cell[,] cells = new Cell[Size, Size];
        private readonly List<Ship> ships = new List<Ship>();
        private bool placementLocked;

        internal bool HasCompleteFleet()
        {
            var remaining = new List<int>(FleetLengths);
            foreach (Ship ship in ships)
            {
                if (!remaining.Remove(ship.Length))
                    return false;
            }
            return remaining.Count == 0;
        }

        internal void LockPlacement() => placementLocked = true;

        public IBoardView OpponentView { get; }
        public bool AllShipsSunk => ships.Count > 0 && ships.TrueForAll(ship => ship.IsSunk);

        public Board()
        {
            OpponentView = new HiddenBoardView(this);
            for (int column = 0; column < Size; column++)
                for (int row = 0; row < Size; row++)
                    cells[column, row] = new Cell();
        }

        internal static bool Contains(Coord position) =>
            position.Column >= 0 && position.Column < Size &&
            position.Row >= 0 && position.Row < Size;

        private Cell GetCell(Coord position)
        {
            if (!Contains(position))
                throw new ArgumentOutOfRangeException(nameof(position));

            return cells[position.Column, position.Row];
        }

        public CellState GetCellState(Coord position) => GetCell(position).State;

        public ShotResult Shoot(Coord target)
        {
            Cell cell = GetCell(target);
            if (cell.WasShot)
                return ShotResult.AlreadyShot;

            cell.MarkShot();
            if (cell.Ship == null)
                return ShotResult.Miss;

            return cell.Ship.IsSunk ? ShotResult.Sunk : ShotResult.Hit;
        }

        // Give the AI a separate read-only object so it cannot access the full board.
        private sealed class HiddenBoardView : IBoardView
        {
            private readonly Board board;

            public HiddenBoardView(Board board)
            {
                this.board = board;
            }

            public CellState GetCellState(Coord position)
            {
                Cell cell = board.GetCell(position);
                return cell.WasShot ? cell.State : CellState.Unknown;
            }
        }

        public bool TryPlaceShip(Ship ship, Coord start, Orientation orientation)
        {
            if (placementLocked || ship == null || ship.Positions.Count != 0 || !Contains(start))
                return false;

            bool horizontal = orientation == Orientation.Horizontal;
            if (!horizontal && orientation != Orientation.Vertical)
                return false;

            int available = horizontal ? Size - start.Column : Size - start.Row;
            if (ship.Length > available)
                return false;

            // Validate the entire footprint before changing the board or the ship.
            var positions = new Coord[ship.Length];
            for (int i = 0; i < ship.Length; i++)
            {
                var position = horizontal
                    ? new Coord(start.Column + i, start.Row)
                    : new Coord(start.Column, start.Row + i);

                if (GetCellState(position) != CellState.Empty)
                    return false;

                positions[i] = position;
            }

            ship.Place(positions);
            ships.Add(ship);
            foreach (var position in positions)
                cells[position.Column, position.Row].Ship = ship;

            return true;
        }
    }
}
