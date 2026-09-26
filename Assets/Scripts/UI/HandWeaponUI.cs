using RainbowArt.CleanFlatUI;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

public class HandWeaponUI : CoordinatedUI, IWorldInitializable
{
    [SerializeField]
    private GameObject parent;

    protected override GameObject UIRoot => parent;

    protected override bool IsHUD => true;

    [SerializeField]
    private TextMeshProUGUI ammoText;

    [SerializeField]
    private TextMeshProUGUI reloadingText;

    [SerializeField]
    private ProgressBar progressBar;

    private bool reloading = false;

    [SerializeField]
    private GameObject ammoDisplay;

    public Task InitializeWorld()
    {
        HandWeaponManager.Instance.OnWeaponUpdate += LoadUI;
        HandWeaponManager.Instance.OnReloadProgress += HandleReloadUI;

        LoadUI(null);

        ShowReloadUI(false);

        return Task.CompletedTask;
    }

    private void LoadUI(HandWeapon handWeapon)
    {
        string ammoString = "";

        if (handWeapon != null)
        {
            ammoString = $"<b>{handWeapon.GetAmmoInMagazine()}</b>" +
                $"<size=45%><color=#69959F> / </color></size><size=52%><color=#9BB1BC>{handWeapon.GetAmmoInReserve()}</color></size>";

            ammoDisplay.SetActive(true);
        }
        else
        {
            ammoDisplay.SetActive(false);
        }

        ammoText.text = ammoString;
    }

    private void HandleReloadUI(float progress)
    {
        if(progress == 0f || progress == 1f)
        {
            if (reloading)
            {
                reloading = false;
                ShowReloadUI(false);
                SetProgressBar(0f);
            }
        }
        else
        {
            if (!reloading)
            {
                reloading = true;
                ShowReloadUI(true);
            }

            SetProgressBar(progress);
        }
    }

    private void ShowReloadUI(bool show)
    {
        reloadingText.gameObject.SetActive(show);
        progressBar.gameObject.SetActive(show);
    }

    private void SetProgressBar(float progress)
    {
        progressBar.CurrentValue = progress * 100f;
    }
}
