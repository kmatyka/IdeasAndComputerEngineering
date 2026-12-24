using System;
using System.Collections.Generic;
using Battleships.Core;

namespace Battleships.AI
{
    public sealed class HuntTargetStrategy : IShotStrategy
    {
        private readonly Random random;
        private readonly IShotStrategy huntStrategy;
        private readonly int boardSize;

        public HuntTargetStrategy()
            : this(new Random(), Board.Size)
        {
        }

        public HuntTargetStrategy(Random random, int boardSize = Board.Size)
            : this(random, CreateDefaultHuntStrategy(random, boardSize), boardSize)
        {
        }

        public HuntTargetStrategy(Random random, IShotStrategy huntStrategy, int boardSize = Board.Size)
        {
            if (random == null)
                throw new ArgumentNullException(nameof(random));
            if (huntStrategy == null)
                throw new ArgumentNullException(nameof(huntStrategy));
            if (boardSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(boardSize), "Board size must be positive.");

            this.random = random;
            this.huntStrategy = huntStrategy;
            this.boardSize = boardSize;
        }

        public Coord NextShot(IBoardView enemyBoard)
        {
            if (enemyBoard == null)
                throw new ArgumentNullException(nameof(enemyBoard));

            var states = new CellState[boardSize, boardSize];
            var hits = new List<Coord>();
            bool hasUnknown = false;

            for (int column = 0; column < boardSize; column++)
            {
                for (int row = 0; row < boardSize; row++)
                {
                    var coord = new Coord(column, row);
                    CellState state = enemyBoard.GetCellState(coord);
                    states[column, row] = state;

                    if (state == CellState.Unknown)
                        hasUnknown = true;
                    else if (state == CellState.Hit)
                        hits.Add(coord);
                }
            }

            if (!hasUnknown)
                throw new InvalidOperationException("No unshot cells remain on the board.");

            if (hits.Count > 0)
            {
                List<Coord> lineEndpoints = FindLineEndpointCandidates(states);
                if (lineEndpoints.Count > 0)
                    return lineEndpoints[random.Next(lineEndpoints.Count)];

                List<Coord> neighborCandidates = FindOrthogonalNeighborCandidates(states, hits);
                if (neighborCandidates.Count > 0)
                    return neighborCandidates[random.Next(neighborCandidates.Count)];
            }

            return huntStrategy.NextShot(enemyBoard);
        }

        private List<Coord> FindLineEndpointCandidates(CellState[,] states)
        {
            var candidates = new List<Coord>();
            var seen = new bool[boardSize, boardSize];

            // Horizontal contiguous runs of active hits (length >= 2).
            for (int row = 0; row < boardSize; row++)
            {
                int column = 0;
                while (column < boardSize)
                {
                    if (states[column, row] != CellState.Hit)
                    {
                        column++;
                        continue;
                    }

                    int start = column;
                    while (column < boardSize && states[column, row] == CellState.Hit)
                        column++;

                    if (column - start >= 2)
                    {
                        TryAddUnknownCandidate(states, start - 1, row, candidates, seen);
                        TryAddUnknownCandidate(states, column, row, candidates, seen);
                    }
                }
            }

            // Vertical contiguous runs of active hits (length >= 2).
            for (int column = 0; column < boardSize; column++)
            {
                int row = 0;
                while (row < boardSize)
                {
                    if (states[column, row] != CellState.Hit)
                    {
                        row++;
                        continue;
                    }

                    int start = row;
                    while (row < boardSize && states[column, row] == CellState.Hit)
                        row++;

                    if (row - start >= 2)
                    {
                        TryAddUnknownCandidate(states, column, start - 1, candidates, seen);
                        TryAddUnknownCandidate(states, column, row, candidates, seen);
                    }
                }
            }

            return candidates;
        }

        private List<Coord> FindOrthogonalNeighborCandidates(CellState[,] states, List<Coord> hits)
        {
            var candidates = new List<Coord>();
            var seen = new bool[boardSize, boardSize];

            for (int i = 0; i < hits.Count; i++)
            {
                Coord hit = hits[i];
                TryAddUnknownCandidate(states, hit.Column - 1, hit.Row, candidates, seen);
                TryAddUnknownCandidate(states, hit.Column + 1, hit.Row, candidates, seen);
                TryAddUnknownCandidate(states, hit.Column, hit.Row - 1, candidates, seen);
                TryAddUnknownCandidate(states, hit.Column, hit.Row + 1, candidates, seen);
            }

            return candidates;
        }

        private void TryAddUnknownCandidate(
            CellState[,] states,
            int column,
            int row,
            List<Coord> candidates,
            bool[,] seen)
        {
            if (column < 0 || column >= boardSize || row < 0 || row >= boardSize)
                return;

            if (states[column, row] != CellState.Unknown || seen[column, row])
                return;

            seen[column, row] = true;
            candidates.Add(new Coord(column, row));
        }

        private static IShotStrategy CreateDefaultHuntStrategy(Random random, int boardSize)
        {
            if (random == null)
                throw new ArgumentNullException(nameof(random));
            if (boardSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(boardSize), "Board size must be positive.");

            return new RandomStrategy(random, boardSize);
        }
    }
}
