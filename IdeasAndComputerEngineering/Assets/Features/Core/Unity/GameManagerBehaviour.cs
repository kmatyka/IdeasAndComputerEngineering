using UnityEngine;

namespace Battleships.Core
{
    public sealed class GameManagerBehaviour : MonoBehaviour
    {
        public GameManager Game { get; } = new GameManager();

        public void StartGame()
        {
            Game.TryStartGame();
        }

        public void FireAt(int column, int row)
        {
            Game.TryShoot(Side.Player, new Coord(column, row));
        }
    }
}
