using System;

namespace Battleships.Core
{
    public enum Side { Player, Enemy }

    public sealed class GameManager
    {
        private readonly Board playerBoard = new Board();
        private readonly Board enemyBoard = new Board();
        private bool resolvingShot;

        public GameState State { get; private set; } = GameState.Setup;
        public Side? Winner { get; private set; }

        public IPlacementBoard PlayerBoard => playerBoard;
        public IPlacementBoard EnemyBoard => enemyBoard;
        public IBoardView PlayerTargets => enemyBoard.OpponentView;
        public IBoardView EnemyTargets => playerBoard.OpponentView;

        public event Action<Side, Coord, ShotResult> OnShotFired;
        public event Action<Side, Coord> OnShipSunk;
        public event Action<GameState> OnTurnChanged;
        public event Action<Side> OnGameOver;

        public bool TryStartGame()
        {
            if (State != GameState.Setup || !playerBoard.HasCompleteFleet() || !enemyBoard.HasCompleteFleet())
                return false;

            playerBoard.LockPlacement();
            enemyBoard.LockPlacement();
            State = GameState.PlayerTurn;
            OnTurnChanged?.Invoke(State);
            return true;
        }

        public bool TryShoot(Side shooter, Coord target)
        {
            bool playerTurn = State == GameState.PlayerTurn && shooter == Side.Player;
            bool enemyTurn = State == GameState.EnemyTurn && shooter == Side.Enemy;
            if (resolvingShot || (!playerTurn && !enemyTurn))
                return false;

            if (!Board.Contains(target))
                return false;

            Board board = playerTurn ? enemyBoard : playerBoard;
            ShotResult result = board.Shoot(target);
            if (result == ShotResult.AlreadyShot)
                return false;

            if (board.AllShipsSunk)
            {
                State = GameState.GameOver;
                Winner = shooter;
            }
            else
            {
                State = playerTurn ? GameState.EnemyTurn : GameState.PlayerTurn;
            }

            // Finish reporting this shot before the next side can fire.
            resolvingShot = true;
            try
            {
                OnShotFired?.Invoke(shooter, target, result);
                if (result == ShotResult.Sunk)
                    OnShipSunk?.Invoke(shooter, target);
            }
            finally
            {
                resolvingShot = false;
            }

            if (State == GameState.GameOver)
                OnGameOver?.Invoke(shooter);
            else
                OnTurnChanged?.Invoke(State);

            return true;
        }
    }
}
