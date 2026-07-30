using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WorkBenchUI : MonoBehaviour
{
    [SerializeField]
    private GameObject layout;

    [SerializeField]
    public Button closeButton;

    [SerializeField]
    public List<BuyModuleButton> buyModuleButtons;

    private void Start()
    {
        CloseUI();
    }

    public void OpenUI()
    {
        layout.SetActive(true);
    }

    public void CloseUI()
    {
        layout.SetActive(false);
    }
}
