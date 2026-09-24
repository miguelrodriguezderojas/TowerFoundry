using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class RewardCardUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text iconFallback;
    [SerializeField] private TMP_Text displayName;
    [SerializeField] private TMP_Text category;
    [SerializeField] private TMP_Text description;
    [SerializeField] private TMP_Text details;
    [SerializeField] private Button selectButton;
    private Action<string> select;
    public RoundReward Reward { get; private set; }

    public void Setup(RoundReward reward, Action<string> onSelected)
    {
        selectButton.onClick.RemoveListener(Select);
        Reward = reward;
        select = onSelected;
        displayName.text = reward?.Name ?? string.Empty;
        category.text = reward?.Category ?? string.Empty;
        description.text = reward?.Description ?? string.Empty;
        details.text = reward?.Details ?? string.Empty;
        icon.sprite = reward?.Icon;
        icon.enabled = reward?.Icon != null;
        iconFallback.text = reward?.IconFallback ?? string.Empty;
        iconFallback.gameObject.SetActive(reward != null && reward.Icon == null);
        icon.transform.parent.GetComponent<Image>().color = reward?.Icon != null
            ? new Color32(125, 154, 163, 255) : new Color32(10, 20, 27, 248);
        selectButton.interactable = reward != null && select != null;
        if (reward != null) selectButton.onClick.AddListener(Select);
    }

    public void SetInteractable(bool value) => selectButton.interactable = value && Reward != null;

    private void Select() 
    { 
        if (selectButton.interactable && Reward != null) 
            select?.Invoke(Reward.Id); 
    }

    private void OnDestroy() 
    { 
        if (selectButton != null) 
            selectButton.onClick.RemoveListener(Select); 
    }
}
