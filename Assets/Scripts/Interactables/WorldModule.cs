using UnityEngine;

public class WorldModule
{
    /// <summary>
    /// Manages logic when a module is in the world, not placed in a turret
    /// </summary>

    private TurretModule turretModule;

    private Turret currentPointedTurret;

    //Flag to ensure correct events bindings
    private bool eventsBound;

    [SerializeField]
    private ItemPlacePreview itemPlacePreview;

    public WorldModule(TurretModule turretModule, ItemPlacePreview itemPlacePreview)
    {
        this.turretModule = turretModule;
        this.itemPlacePreview = itemPlacePreview;
        //AdjustPreviewMesh();
    }

    #region EVENTS

    public void BindEvents()
    {
        if (eventsBound) 
            return;
        // Recover a preview hidden by an external deactivation, now that activation has finished.
        itemPlacePreview.DisablePreview();
        eventsBound = true;
        TurretFinder.Instance.OnCurrentTurretChanged += HandleCurrentTurret;
        TryPlacePreview();
    }

    public void UnbindEvents()
    {
        UnsubscribeEvents();
        TryDisablePreview();
    }

    private void UnsubscribeEvents()
    {
        if (!eventsBound) return;
        eventsBound = false;
        if (currentPointedTurret != null) currentPointedTurret.ClearPreviewModuleStats();
        currentPointedTurret = null;
        if (TurretFinder.Instance != null)
            TurretFinder.Instance.OnCurrentTurretChanged -= HandleCurrentTurret;
    }

    private void HandleCurrentTurret(Turret turret)
    {
        if (currentPointedTurret != null) currentPointedTurret.ClearPreviewModuleStats();
        TryDisablePreview();
        currentPointedTurret = turret;

        if (currentPointedTurret != null)
        {
            //currentPointedTurret.PreviewApplyModuleStats(Built);
            TryPlacePreview();
        }
    }

    #endregion

    #region Interaction

    public void UseItem(Player player)
    {
        if (currentPointedTurret == null)
            return;

        TryBuildComponent();
    }

    public void EquipItem()
    {
        HandleCurrentTurret(TurretFinder.Instance.GetPointedTurret());
    }

    public  void UnequipItem()
    {
        // Return the preview before changing visibility or deactivating the owner.
        UnbindEvents();
    }

    #endregion    

    private bool TryBuildComponent()
    {
        if (currentPointedTurret == null)
            return false;

        bool built = currentPointedTurret.TryBuildModule(turretModule);

        if (built)
        {
            turretModule.SetDefaultLayer();
            TryDisablePreview();
            return true;
        }

        return false;
    }

    private void TryPlacePreview()
    {
        if (currentPointedTurret == null)
            return;

        TurretStatus turretStatus = currentPointedTurret.GetTurretStatus();

        PreviewData previewData = currentPointedTurret.GetPreviewData(turretModule);

        if (previewData.Anchorage == null)
            return;

        if (!previewData.ValidationResult.Valid || turretStatus == TurretStatus.Blocked)
        {
            itemPlacePreview.PlaceWrongPreview(previewData.Anchorage.transform);
        }
        else
        {
            itemPlacePreview.PlaceValidPreview(previewData.Anchorage.transform);
        }
    }

    private void TryDisablePreview()
    {
        if (itemPlacePreview != null && itemPlacePreview.placed)
            itemPlacePreview.DisablePreview();
    }

    //private void AdjustPreviewMesh()
    //{
    //    Transform builtMeshPosition = turretModule.transform;

    //    itemPlacePreview.SetMeshParentPosition(builtMeshPosition.localPosition);
    //}

    
}
