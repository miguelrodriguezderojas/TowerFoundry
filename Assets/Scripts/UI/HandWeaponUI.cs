using System.Threading.Tasks;
using TMPro;
using UnityEngine;

public class HandWeaponUI : CoordinatedUI, IWorldInitializable
{
    protected override GameObject UIRoot => gameObject;
    protected override bool IsHUD => true;

    [SerializeField]
    private TextMeshProUGUI ammoText;

    public Task InitializeWorld()
    {
        HandWeaponManager.Instance.OnWeaponUpdate += LoadUI;

        LoadUI(null);

        return Task.CompletedTask;
    }

    private void LoadUI(HandWeapon handWeapon)
    {
        string ammoString = "";

        if (handWeapon != null)
        {
            ammoString = $"{handWeapon.GetAmmoInMagazine()} / {handWeapon.GetAmmoInReserve()}";
        }

        ammoText.text = ammoString;
    }
}
