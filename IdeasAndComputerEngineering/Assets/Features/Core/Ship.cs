using System;
using System.Collections.Generic;

namespace Battleships.Core
{
    public sealed class Ship
    {
        public int Length { get; }
        public IReadOnlyList<Coord> Positions { get; private set; } = Array.Empty<Coord>();
        public int Hits { get; private set; }
        public bool IsSunk => Hits == Length;

        public Ship(int length)
        {
            if (length <= 0)
                throw new ArgumentOutOfRangeException(nameof(length));

            Length = length;
        }

        internal void Place(Coord[] positions) => Positions = Array.AsReadOnly(positions);

        internal void RegisterHit() => Hits++;
    }

    public sealed class Cell
    {
        public Ship Ship { get; internal set; }
        public bool WasShot { get; private set; }

        public CellState State
        {
            get
            {
                if (!WasShot)
                    return Ship == null ? CellState.Empty : CellState.Ship;
                if (Ship == null)
                    return CellState.Miss;
                return Ship.IsSunk ? CellState.Sunk : CellState.Hit;
            }
        }

        internal void MarkShot()
        {
            if (WasShot)
                return;

            WasShot = true;
            Ship?.RegisterHit();
        }
    }
}
