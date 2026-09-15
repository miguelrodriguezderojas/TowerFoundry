using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using RainbowArt.CleanFlatUI;



#if UNITY_EDITOR
using UnityEditor;
#endif

public class MainMenuUI : MonoBehaviour
{
    [SerializeField]
    private Button playButton;

    [SerializeField]
    private Button quitButton;

    [SerializeField]
    private TextMeshProUGUI progressText;

    [SerializeField]
    private ProgressBar progressBar;

    private void Awake()
    {
        progressText.gameObject.SetActive(false);

        progressText.text = "0";
        progressBar.CurrentValue = 0;
    }

    private void OnEnable()
    {
        playButton.onClick.AddListener(HandlePlayButtonClicked);
        quitButton.onClick.AddListener(HandleQuitButtonClicked);
    }

    private void OnDisable()
    {
        playButton.onClick.RemoveListener(HandlePlayButtonClicked);
        quitButton.onClick.RemoveListener(HandleQuitButtonClicked);
    }

    private void HandlePlayButtonClicked()
    {
        Play();
    }

    private void Play()
    {
        var presentation = GetComponent<MainMenuPresentation>();
        if (presentation != null)
            presentation.BeginLoading();
        else
            playButton.gameObject.SetActive(false);
        progressText.gameObject.SetActive(true);

        StartCoroutine(LoadGame());
    }

    private IEnumerator LoadGame()
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(Scenes.Game);

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f) * 100f;

            progressText.text = Mathf.RoundToInt(progress) + "%";

            progressBar.CurrentValue = progress;

            yield return null;
        }
    }

    private void HandleQuitButtonClicked()
    {
        Quit();
    }

    public void Quit()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}
