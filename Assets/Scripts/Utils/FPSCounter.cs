using TMPro;
using UnityEngine;

public class FPSCounter : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI fpsText;

    [SerializeField]
    private float updateInterval = 0.5f;

    private float timer;
    private int frameCount;

    private void Update()
    {
        timer += Time.unscaledDeltaTime;
        frameCount++;

        if (timer >= updateInterval)
        {
            float fps = frameCount / timer;

            fpsText.text = Mathf.RoundToInt(fps).ToString();

            timer = 0f;
            frameCount = 0;
        }
    }
}