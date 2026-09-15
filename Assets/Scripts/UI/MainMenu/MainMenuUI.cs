using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField]
    private Button playButton;

    private const string gameSceneName = "GameScene";

    private void OnEnable()
    {
        playButton.onClick.AddListener(HandlePlayButtonClicked);
    }

    private void OnDisable()
    {
        playButton.onClick.RemoveListener(HandlePlayButtonClicked);
    }

    private void HandlePlayButtonClicked()
    {
        Play();
    }

    private void Play()
    {
        StartCoroutine(LoadGame());
    }

    private IEnumerator LoadGame()
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(gameSceneName);

        while (!operation.isDone)
        {
            yield return null;
        }
    }
}
