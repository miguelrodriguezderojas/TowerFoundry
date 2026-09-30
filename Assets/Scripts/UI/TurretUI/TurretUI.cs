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

    //[SerializeField]
    //private Button rotateLeftButton;

    //[SerializeField]
    //private Button rotateRightButton;

    //[SerializeField]
    //private List<ModuleStatus> moduleStatus;

    private Turret currentTurret;

    private TurretRangeVisualizer rangeVisualizer;

    public enum ViewState { Hidden, Preview, Inspect }

    public ViewState State { get; private set; }

    private bool interactionOpen => State == ViewState.Inspect;

    //[SerializeField] 
    //private TurretInspectionView inspectionView;

    [SerializeField]
    private TurretPreviewUI turretPreviewUI;

    [SerializeField]
    private ModulePreviewUI modulePreviewUI;

    public Task InitializeWorld()
    {
        rangeVisualizer = GetComponent<TurretRangeVisualizer>();
        if (rangeVisualizer == null) rangeVisualizer = gameObject.AddComponent<TurretRangeVisualizer>();
        TurretFinder.Instance.OnCurrentTurretChanged += HandleCurrentTurret;
        TurretFinder.Instance.OnTurretSelected += SelectTurret;

        //rotateLeftButton.onClick.AddListener(OnRotateLeftClicked);
        //rotateRightButton.onClick.AddListener(OnRotateRightClicked);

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
        //if (inspectionView != null) 
        //    inspectionView.SetState(state);
        //rotateLeftButton.interactable = rotateRightButton.interactable = interactionOpen;
        SetUIVisible(state != ViewState.Hidden);
    }

    protected override void OnVisibilityChanged(bool visible)
    {
        if (rangeVisualizer != null) rangeVisualizer.Show(visible ? currentTurret : null);
    }

    private void LoadUIData()
    {
        turretPreviewUI.LoadPreviewData(currentTurret);

        CheckModulePreview();
    }

    private void CheckModulePreview()
    {
        if (currentTurret.PreviewModule != null)
        {
            modulePreviewUI.LoadData(currentTurret);
            modulePreviewUI.gameObject.SetActive(true);
        }
        else
        {
            modulePreviewUI.gameObject.SetActive(false);
        }
    }

    //private void OnRotateLeftClicked()
    //{
    //    if (currentTurret == null || !interactionOpen || IsSuppressed)
    //        return;

    //    currentTurret.RotateTurretAngle(-15);
    //}

    //private void OnRotateRightClicked()
    //{
    //    if (currentTurret == null || !interactionOpen || IsSuppressed)
    //        return;

    //    currentTurret.RotateTurretAngle(15);
    //}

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

    //private void LoadModuleStatus()
    //{
    //    foreach(ModuleStatus status in moduleStatus)
    //    {
    //        BuiltModule module = currentTurret.GetBuiltModuleOfSlot(status.GetModuleSlot());

    //        status.LoadStatus(module);
    //    }
    //}
}
