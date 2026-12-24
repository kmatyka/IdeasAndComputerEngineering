using System;
using System.Collections.Generic;

namespace Battleships.Core
{
    public sealed class Board : IPlacementBoard
    {
        public const int Size = 10;
        public static IReadOnlyList<int> FleetLengths { get; } =
            Array.AsReadOnly(new[] { 5, 4, 3, 3, 2 });

        private readonly Cell[,] cells = new Cell[Size, Size];

        public Board()
        {
            for (int column = 0; column < Size; column++)
                for (int row = 0; row < Size; row++)
                    cells[column, row] = new Cell();
        }

        private static bool Contains(Coord position) =>
            position.Column >= 0 && position.Column < Size &&
            position.Row >= 0 && position.Row < Size;

        public CellState GetCellState(Coord position)
        {
            if (!Contains(position))
                throw new ArgumentOutOfRangeException(nameof(position));

            return cells[position.Column, position.Row].State;
        }

        public bool TryPlaceShip(Ship ship, Coord start, Orientation orientation)
        {
            if (ship == null || ship.Positions.Count != 0 || !Contains(start))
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
            foreach (var position in positions)
                cells[position.Column, position.Row].Ship = ship;

            return true;
        }
    }
}
