using System;
using System.Collections.Generic;
using Battleships.Core;

namespace Battleships.AI.Tests
{
    /// <summary>
    /// Test-only board simulator implementing <see cref="IBoardView"/> with the same
    /// visibility semantics as A-2's opponent view (Unknown -> Miss / Hit -> Sunk).
    /// </summary>
    internal sealed class FakeShipBoard : IBoardView
    {
        private sealed class PlacedShip
        {
            public int Length { get; }
            public int Hits { get; private set; }
            public bool IsSunk => Hits == Length;

            public PlacedShip(int length)
            {
                Length = length;
            }

            public void RegisterHit() => Hits++;
        }

        private readonly PlacedShip[,] shipsGrid;
        private readonly bool[,] shotsGrid;
        private readonly List<PlacedShip> ships = new List<PlacedShip>();

        public int Size { get; }
        public int ShotsFired { get; private set; }
        public bool AllShipsSunk => ships.Count > 0 && ships.TrueForAll(ship => ship.IsSunk);

        public FakeShipBoard(int size = Board.Size)
        {
            if (size <= 0)
                throw new ArgumentOutOfRangeException(nameof(size), "Board size must be positive.");

            Size = size;
            shipsGrid = new PlacedShip[size, size];
            shotsGrid = new bool[size, size];
        }

        public void PlaceShip(Coord start, int length, Orientation orientation)
        {
            if (length <= 0)
                throw new ArgumentOutOfRangeException(nameof(length), "Ship length must be positive.");

            ValidatePosition(start);

            bool horizontal = orientation == Orientation.Horizontal;
            if (!horizontal && orientation != Orientation.Vertical)
                throw new ArgumentOutOfRangeException(nameof(orientation));

            var coords = new Coord[length];
            for (int i = 0; i < length; i++)
            {
                var coord = horizontal
                    ? new Coord(start.Column + i, start.Row)
                    : new Coord(start.Column, start.Row + i);

                ValidatePosition(coord);
                if (shipsGrid[coord.Column, coord.Row] != null)
                    throw new InvalidOperationException($"Cell {coord} is already occupied by another ship.");

                coords[i] = coord;
            }

            var ship = new PlacedShip(length);
            ships.Add(ship);
            for (int i = 0; i < coords.Length; i++)
                shipsGrid[coords[i].Column, coords[i].Row] = ship;
        }

        public ShotResult Shoot(Coord target)
        {
            ValidatePosition(target);

            if (shotsGrid[target.Column, target.Row])
                return ShotResult.AlreadyShot;

            shotsGrid[target.Column, target.Row] = true;
            ShotsFired++;

            PlacedShip ship = shipsGrid[target.Column, target.Row];
            if (ship == null)
                return ShotResult.Miss;

            ship.RegisterHit();
            return ship.IsSunk ? ShotResult.Sunk : ShotResult.Hit;
        }

        public CellState GetCellState(Coord position)
        {
            ValidatePosition(position);

            if (!shotsGrid[position.Column, position.Row])
                return CellState.Unknown;

            PlacedShip ship = shipsGrid[position.Column, position.Row];
            if (ship == null)
                return CellState.Miss;

            return ship.IsSunk ? CellState.Sunk : CellState.Hit;
        }

        private void ValidatePosition(Coord position)
        {
            if (position.Column < 0 || position.Column >= Size ||
                position.Row < 0 || position.Row >= Size)
            {
                throw new ArgumentOutOfRangeException(nameof(position));
            }
        }
    }
}
