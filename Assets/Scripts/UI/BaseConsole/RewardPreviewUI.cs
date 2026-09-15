using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class RewardPreviewUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text iconFallback;
    [SerializeField] private TMP_Text summary;
    public RoundReward Reward { get; private set; }

    public void Setup(RoundReward reward)
    {
        Reward = reward;
        summary.text = reward?.Preview ?? string.Empty;
        icon.sprite = reward?.Icon;
        icon.enabled = reward?.Icon != null;
        iconFallback.text = reward?.IconFallback ?? string.Empty;
        iconFallback.gameObject.SetActive(reward != null && reward.Icon == null);
        icon.transform.parent.GetComponent<Image>().color = reward?.Icon != null
            ? new Color32(125, 154, 163, 255) : new Color32(10, 20, 27, 248);
    }
}
