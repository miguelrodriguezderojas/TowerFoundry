using System.Threading.Tasks;

public interface IGameSystem
{
    Task Initialize();
    Task InitializeWorld();
    Task StartGame();
}
