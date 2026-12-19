namespace Battleships.Core
{
    public readonly struct Coord
    {
        public int Column { get; }
        public int Row { get; }

        public Coord(int column, int row)
        {
            Column = column;
            Row = row;
        }

        public override string ToString() => $"({Column}, {Row})";
    }

    public enum Orientation { Horizontal, Vertical }
    public enum ShotResult { Miss, Hit, Sunk, AlreadyShot }
    public enum GameState { Setup, PlayerTurn, EnemyTurn, GameOver }
    public enum CellState { Unknown, Empty, Ship, Miss, Hit, Sunk }

    public interface IPlacementBoard
    {
        bool TryPlaceShip(Ship ship, Coord start, Orientation orientation);
        CellState GetCellState(Coord position);
    }

    public interface IBoard : IPlacementBoard
    {
        ShotResult Shoot(Coord target);
        bool AllShipsSunk { get; }
    }

    // Opponent view: unshot cells always return Unknown, even if occupied.
    public interface IBoardView
    {
        CellState GetCellState(Coord position);
    }

    public interface IShotStrategy
    {
        Coord NextShot(IBoardView enemyBoard);
    }
}
