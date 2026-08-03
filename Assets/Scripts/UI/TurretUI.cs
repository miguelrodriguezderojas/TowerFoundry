using RainbowArt.CleanFlatUI;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TurretUI : MonoBehaviour, IWorldInitializable, IInterface
{
    [SerializeField]
    private GameObject layout;

    [SerializeField]
    private TextMeshProUGUI turretName;

    [SerializeField]
    private TextMeshProUGUI rangeText;

    [SerializeField]
    private TextMeshProUGUI weightText;

    [SerializeField]
    private PreviewProgressBar weightProgressBar;

    [SerializeField]
    private TextMeshProUGUI powerText;

    [SerializeField]
    private PreviewProgressBar powerProgressBar;

    [SerializeField]
    private TextMeshProUGUI statusText;

    [SerializeField]
    private Button rotateLeftButton;

    [SerializeField]
    private Button rotateRightButton;

    private Turret currentTurret;

    public Task InitializeWorld()
    {
        TurretFinder.Instance.OnCurrentTurretChanged += HandleCurrentTurret;
        TurretFinder.Instance.OnTurretSelected += SelectTurret;

        rotateLeftButton.onClick.AddListener(OnRotateLeftClicked);
        rotateRightButton.onClick.AddListener(OnRotateRightClicked);

        DisableUI();

        return Task.CompletedTask;
    }

    private void HandleCurrentTurret(Turret turret)
    {
        if (turret == null && currentTurret != null)
        {
            DisableUI();
            currentTurret.OnTurretUpdated -= LoadUIData;
        }
            
        currentTurret = turret;

        if (currentTurret != null)
        {
            EnableUI();
            LoadUIData();
            currentTurret.OnTurretUpdated += LoadUIData;
        }         
    }

    private void EnableUI()
    {
        layout.gameObject.SetActive(true);
    }

    private void DisableUI()
    {
        layout.gameObject.SetActive(false);
    }

    private void LoadUIData()
    {
        turretName.text = currentTurret.GetTurretDefinition().turretName;

        LoadRangeData();

        LoadWeightData();

        LoadPowerData();

        if (currentTurret.IsTowerActive())
        {
            statusText.text = "Active";
        }
        else
        {
            statusText.text = "Disabled";
        }
    }

    private void LoadWeightData()
    {
        int currentWeight = currentTurret.stats.CurrentWeight;
        int previewCurrentWeight = currentTurret.previewStats.CurrentWeight;

        int maxWeight = currentTurret.stats.MaxWeight;
        int previewMaxWeight = currentTurret.previewStats.MaxWeight;

        string weightString = "";

        weightString += $"{currentWeight}";

        if (previewCurrentWeight != 0)
        {
            string sign = previewCurrentWeight > 0 ? "+" : "-";
            weightString += $" {sign} {Mathf.Abs(previewCurrentWeight)}";
        }

        weightString += $" / {maxWeight}";

        if (previewMaxWeight != 0)
        {
            string sign = previewMaxWeight > 0 ? "+" : "-";
            weightString += $" {sign} {Mathf.Abs(previewMaxWeight)}";
        }

        weightText.text = weightString;

        PreviewProgressBarValues progressBarValues = new PreviewProgressBarValues
        {
            CurrentValue = currentWeight,
            CurrentMaxValue = maxWeight,
            PreviewValue = previewCurrentWeight + currentWeight,
            PreviewMaxValue = previewMaxWeight + maxWeight
        };

        weightProgressBar.SetValue(progressBarValues);
    }

    private void LoadPowerData()
    {
        int currentPower = currentTurret.stats.PowerConsumption;
        int previewCurrentPower = currentTurret.previewStats.PowerConsumption;

        int maxPower = currentTurret.stats.PowerGeneration;
        int previewMaxPower = currentTurret.previewStats.PowerGeneration;

        string powerString = "";

        powerString += $"{currentPower}";

        if (previewCurrentPower != 0)
        {
            string sign = previewCurrentPower > 0 ? "+" : "-";
            powerString += $" + {Mathf.Abs(previewCurrentPower)}";
        }

        powerString += $" / {maxPower}";

        if (previewMaxPower != 0)
        {
            string sign = previewMaxPower > 0 ? "+" : "-";
            powerString += $" + {Mathf.Abs(previewMaxPower)}";
        }

        powerText.text = powerString;

        PreviewProgressBarValues progressBarValues = new PreviewProgressBarValues
        {
            CurrentValue = currentPower,
            CurrentMaxValue = maxPower,
            PreviewValue = previewCurrentPower + currentPower,
            PreviewMaxValue = previewMaxPower + maxPower
        };

        powerProgressBar.SetValue(progressBarValues);
    }

    private void LoadRangeData()
    {
        int currentRange = currentTurret.stats.Range;
        int previewCurrentRange = currentTurret.previewStats.Range;

        string rangeString = "";

        rangeString += $"{currentRange}";

        if (previewCurrentRange != 0)
        {
            string sign = previewCurrentRange > 0 ? "+" : "-";
            rangeString += $" + {Mathf.Abs(previewCurrentRange)}";
        }

        rangeText.text = rangeString;
    }

    private void OnRotateLeftClicked()
    {
        if (currentTurret == null)
            return;

        currentTurret.RotateTurretAngle(-15);
    }

    private void OnRotateRightClicked()
    {
        if (currentTurret == null)
            return;

        currentTurret.RotateTurretAngle(15);
    }

    private void SelectTurret(Turret turret)
    {
        Player.Instance.OpenUI(this);
    }

    public bool TryOpenUI()
    {
        EnableUI();
        LoadUIData();

        return true;
    }

    public void TryCloseUI()
    {

    }
}
