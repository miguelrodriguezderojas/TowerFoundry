using RainbowArt.CleanFlatUI;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TurretUI : CoordinatedUI, IWorldInitializable
{
    [SerializeField]
    private GameObject layout;

    protected override GameObject UIRoot => layout;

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

    [SerializeField]
    private List<ModuleStatus> moduleStatus;

    [SerializeField]
    private TextMeshProUGUI repairCost;

    private Turret currentTurret;

    private TurretRangeVisualizer rangeVisualizer;
    public enum ViewState { Hidden, Preview, Inspect }
    public ViewState State { get; private set; }
    private bool interactionOpen => State == ViewState.Inspect;
    [SerializeField] private TurretInspectionView inspectionView;

    public Task InitializeWorld()
    {
        rangeVisualizer = GetComponent<TurretRangeVisualizer>();
        if (rangeVisualizer == null) rangeVisualizer = gameObject.AddComponent<TurretRangeVisualizer>();
        TurretFinder.Instance.OnCurrentTurretChanged += HandleCurrentTurret;
        TurretFinder.Instance.OnTurretSelected += SelectTurret;

        rotateLeftButton.onClick.AddListener(OnRotateLeftClicked);
        rotateRightButton.onClick.AddListener(OnRotateRightClicked);

        DisableUI();

        return Task.CompletedTask;
    }

    private void HandleCurrentTurret(Turret turret)
    {
        if (interactionOpen) return;
        if (currentTurret != null) currentTurret.OnTurretUpdated -= LoadUIData;
            
        currentTurret = turret;
        if (currentTurret == null) DisableUI();

        if (currentTurret != null)
        {
            EnableUI();
            LoadUIData();
            currentTurret.OnTurretUpdated += LoadUIData;
        }         
    }

    private void EnableUI()
    {
        ChangeState(interactionOpen ? ViewState.Inspect : ViewState.Preview);
    }

    private void DisableUI()
    {
        ChangeState(ViewState.Hidden);
    }

    private void ChangeState(ViewState state)
    {
        State = state;
        if (inspectionView != null) inspectionView.SetState(state);
        rotateLeftButton.interactable = rotateRightButton.interactable = interactionOpen;
        SetUIVisible(state != ViewState.Hidden);
    }

    protected override void OnVisibilityChanged(bool visible)
    {
        if (rangeVisualizer != null) rangeVisualizer.Show(visible ? currentTurret : null);
    }

    private void LoadUIData()
    {
        if (currentTurret == null) 
            return;

        if (inspectionView != null) 
            inspectionView.Load(currentTurret);

        turretName.text = currentTurret.turretDefinition.turretName;

        LoadRangeData();

        LoadWeightData();

        LoadPowerData();

        LoadModuleStatus();

        if (currentTurret.IsTowerActive())
        {
            statusText.text = "Active";
        }
        else
        {
            statusText.text = "Disabled";
        }

        repairCost.text = currentTurret.GetTotalRepairCost().ToString();
    }

    private void LoadWeightData()
    {
        int currentWeight = currentTurret.turretStats.GetStatOfType(TurretStatType.Weight).GetCurrentValue();
        int previewWeight = currentTurret.turretStats.GetStatOfType(TurretStatType.Weight).GetCurrentPreviewValue();

        int maxWeight = currentTurret.turretStats.GetStatOfType(TurretStatType.MaxWeight).GetCurrentValue();
        int previewMaxWeight = currentTurret.turretStats.GetStatOfType(TurretStatType.MaxWeight).GetCurrentPreviewValue();

        int weightDifference = previewWeight - currentWeight;
        int maxWeightDifference = previewMaxWeight - maxWeight;

        string weightString = $"{currentWeight}";

        if (weightDifference != 0)
        {
            string sign = weightDifference > 0 ? "+" : "-";
            weightString += $" {sign} {Mathf.Abs(weightDifference)}";
        }

        weightString += $" / {maxWeight}";

        if (maxWeightDifference != 0)
        {
            string sign = maxWeightDifference > 0 ? "+" : "-";
            weightString += $" {sign} {Mathf.Abs(maxWeightDifference)}";
        }

        weightText.text = weightString;

        PreviewProgressBarValues progressBarValues = new PreviewProgressBarValues
        {
            CurrentValue = currentWeight,
            CurrentMaxValue = maxWeight,
            PreviewValue = previewWeight,
            PreviewMaxValue = previewMaxWeight
        };

        weightProgressBar.SetValue(progressBarValues);
    }

    private void LoadPowerData()
    {
        int currentPower = currentTurret.turretStats.GetStatOfType(TurretStatType.PowerConsumption).GetCurrentValue();
        int previewPower = currentTurret.turretStats.GetStatOfType(TurretStatType.PowerConsumption).GetCurrentPreviewValue();

        int maxPower = currentTurret.turretStats.GetStatOfType(TurretStatType.PowerGeneration).GetCurrentValue();
        int previewMaxPower = currentTurret.turretStats.GetStatOfType(TurretStatType.PowerGeneration).GetCurrentPreviewValue();

        int powerDifference = previewPower - currentPower;
        int maxPowerDifference = previewMaxPower - maxPower;

        string powerString = $"{currentPower}";

        if (powerDifference != 0)
        {
            string sign = powerDifference > 0 ? "+" : "-";
            powerString += $" {sign} {Mathf.Abs(powerDifference)}";
        }

        powerString += $" / {maxPower}";

        if (maxPowerDifference != 0)
        {
            string sign = maxPowerDifference > 0 ? "+" : "-";
            powerString += $" {sign} {Mathf.Abs(maxPowerDifference)}";
        }

        powerText.text = powerString;

        PreviewProgressBarValues progressBarValues = new PreviewProgressBarValues
        {
            CurrentValue = currentPower,
            CurrentMaxValue = maxPower,
            PreviewValue = previewPower,
            PreviewMaxValue = previewMaxPower
        };

        powerProgressBar.SetValue(progressBarValues);
    }

    private void LoadRangeData()
    {
        int currentRange = currentTurret.turretStats.GetStatOfType(TurretStatType.Range).GetCurrentValue();
        int previewCurrentRange = currentTurret.turretStats.GetStatOfType(TurretStatType.Range).GetCurrentPreviewValue();

        int rangeDifference = previewCurrentRange - currentRange;

        string rangeString = $"{currentRange}";

        if (rangeDifference != 0)
        {
            string sign = rangeDifference > 0 ? "+" : "-";
            rangeString += $" {sign} {Mathf.Abs(rangeDifference)}";
        }

        rangeText.text = rangeString;
    }

    private void OnRotateLeftClicked()
    {
        if (currentTurret == null || !interactionOpen || IsSuppressed)
            return;

        currentTurret.RotateTurretAngle(-15);
    }

    private void OnRotateRightClicked()
    {
        if (currentTurret == null || !interactionOpen || IsSuppressed)
            return;

        currentTurret.RotateTurretAngle(15);
    }

    private void SelectTurret(Turret turret)
    {
        if (interactionOpen || IsSuppressed) return;
        HandleCurrentTurret(turret);
        Player.Instance.OpenUI(this);
    }

    public override bool TryOpenUI()
    {
        if (currentTurret == null) return false;
        if (!base.TryOpenUI()) return false;
        ChangeState(ViewState.Inspect);
        LoadUIData();

        return true;
    }

    public override void TryCloseUI()
    {
        base.TryCloseUI();
        ChangeState(ViewState.Preview);
        HandleCurrentTurret(TurretFinder.Instance != null ? TurretFinder.Instance.GetPointedTurret() : null);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (TurretFinder.Instance != null)
        {
            TurretFinder.Instance.OnCurrentTurretChanged -= HandleCurrentTurret;
            TurretFinder.Instance.OnTurretSelected -= SelectTurret;
        }
        if (currentTurret != null) currentTurret.OnTurretUpdated -= LoadUIData;
        if (rangeVisualizer != null) rangeVisualizer.Show(null);
    }

    private void LoadModuleStatus()
    {
        foreach(ModuleStatus status in moduleStatus)
        {
            BuiltModule module = currentTurret.GetBuiltModuleOfSlot(status.GetModuleSlot());

            status.LoadStatus(module);
        }
    }
}
