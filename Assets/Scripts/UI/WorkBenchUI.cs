using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WorkBenchUI : MonoBehaviour, IInterface
{
    [SerializeField]
    private GameObject layout;

    [SerializeField]
    public Button closeButton;

    [SerializeField]
    public List<BuyModuleButton> buyModuleButtons;

    private void Start()
    {
        TryCloseUI();
    }

    private void OnEnable()
    {
        closeButton.onClick.AddListener(HandleCloseButton);
    }

    public bool TryOpenUI()
    {
        layout.SetActive(true);

        return true;
    }

    public void TryCloseUI()
    {
        layout.SetActive(false);
    }

    private void HandleCloseButton()
    {
        Player.Instance.CloseUI();
    }
}
