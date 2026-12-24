using System;
using Battleships.Core;

namespace Battleships.AI.Tests
{
    internal sealed class FakeBoardView : IBoardView
    {
        private readonly CellState[,] cells;

        public int Size { get; }

        public FakeBoardView(int size = Board.Size)
        {
            if (size <= 0)
                throw new ArgumentOutOfRangeException(nameof(size), "Board size must be positive.");

            Size = size;
            cells = new CellState[size, size];
            MarkAll(CellState.Unknown);
        }

        public CellState GetCellState(Coord position)
        {
            ValidatePosition(position);
            return cells[position.Column, position.Row];
        }

        public void SetCellState(Coord position, CellState state)
        {
            ValidatePosition(position);
            cells[position.Column, position.Row] = state;
        }

        public void MarkAll(CellState state)
        {
            for (int column = 0; column < Size; column++)
                for (int row = 0; row < Size; row++)
                    cells[column, row] = state;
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
