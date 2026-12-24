using System;
using System.Collections.Generic;
using Battleships.Core;

namespace Battleships.AI
{
    public sealed class RandomStrategy : IShotStrategy
    {
        private readonly Random random;
        private readonly int boardSize;

        public RandomStrategy()
            : this(new Random(), Board.Size)
        {
        }

        public RandomStrategy(Random random, int boardSize = Board.Size)
        {
            if (random == null)
                throw new ArgumentNullException(nameof(random));
            if (boardSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(boardSize), "Board size must be positive.");

            this.random = random;
            this.boardSize = boardSize;
        }

        public Coord NextShot(IBoardView enemyBoard)
        {
            if (enemyBoard == null)
                throw new ArgumentNullException(nameof(enemyBoard));

            var candidates = new List<Coord>(boardSize * boardSize);
            for (int column = 0; column < boardSize; column++)
            {
                for (int row = 0; row < boardSize; row++)
                {
                    var coord = new Coord(column, row);
                    if (enemyBoard.GetCellState(coord) == CellState.Unknown)
                        candidates.Add(coord);
                }
            }

            if (candidates.Count == 0)
                throw new InvalidOperationException("No unshot cells remain on the board.");

            return candidates[random.Next(candidates.Count)];
        }
    }
}
