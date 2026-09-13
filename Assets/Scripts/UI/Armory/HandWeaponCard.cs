using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HandWeaponCard : MonoBehaviour
{
    [SerializeField]
    private HandWeaponDefinition definition;

    [SerializeField]
    private Image weaponIcon;

    [SerializeField]
    private TextMeshProUGUI weaponName;

    [SerializeField]
    private TextMeshProUGUI weaponPrice;

    [SerializeField]
    private Button weaponButton;

    public event Action<HandWeaponDefinition> OnWeaponCardClicked;

    private void Awake()
    {
        LoadData();

        weaponButton.onClick.AddListener(HandleWeaponButtonClicked);
    }

    private void LoadData()
    {
        if (definition == null)
            return;

        weaponIcon.sprite = definition.icon;

        weaponName.text = definition.weaponName;

        weaponPrice.text = definition.price.ToString();
    }

    private void HandleWeaponButtonClicked()
    {
        OnWeaponCardClicked?.Invoke(definition);
    }
}
