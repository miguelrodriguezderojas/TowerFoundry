using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class ResearchUnlockCard : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text iconFallback;
    [SerializeField] private TMP_Text displayName;
    [SerializeField] private TMP_Text category;
    [SerializeField] private TMP_Text description;
    [SerializeField] private TMP_Text details;
    [SerializeField] private Button selectButton;

    private string optionId;
    private Action<string> select;

    private void Awake() => selectButton.onClick.AddListener(Select);
    private void OnDestroy() => selectButton.onClick.RemoveListener(Select);
    private void Select() => select?.Invoke(optionId);

    public void Bind(ResearchUnlockOption option, Action<string> onSelected)
    {
        optionId = option.Id;
        select = onSelected;
        displayName.text = option.DisplayName;
        category.text = option.Type switch
        {
            ResearchUnlockType.Weapon => "FPS WEAPON",
            ResearchUnlockType.TurretModule => "TURRET MODULE",
            _ => "TURRET SLOT"
        };
        description.text = option.Description;
        details.text = option.Details;
        icon.sprite = option.Icon;
        icon.enabled = option.Icon != null;
        // Existing weapon/module icons are dark silhouettes, so use the armory's light icon well.
        icon.transform.parent.GetComponent<Image>().color = option.Icon != null
            ? new Color32(125, 154, 163, 255) : new Color32(10, 20, 27, 248);
        iconFallback.gameObject.SetActive(option.Icon == null);
        iconFallback.text = option.Type == ResearchUnlockType.Turret ? "[ T ]" : "[ + ]";
    }
}
