using System.Threading.Tasks;

namespace ArcadeShooter.Contracts.GameFlow
{
    public interface IGameSession
    {
        Task StartGameAsync();

        void RestartGame();
    }
}
