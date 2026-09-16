using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField]
    private GameOverUI gameOverUI;

    private void Awake()
    {
        Instance = this;
    }

    public void LoseGame()
    {
        Player.Instance.OpenUI(gameOverUI);
    }
}
