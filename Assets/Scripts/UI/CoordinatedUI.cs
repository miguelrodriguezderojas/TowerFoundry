using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>Coordinates windows and HUD visibility without scene references.</summary>
public abstract class CoordinatedUI : MonoBehaviour, IInterface
{
    private static readonly HashSet<CoordinatedUI> interfaces = new HashSet<CoordinatedUI>();
    private static readonly HashSet<CoordinatedUI> HUDInterfaces = new HashSet<CoordinatedUI>();
    private static CoordinatedUI exclusiveUI;
    private bool wantsVisible;

    protected abstract GameObject UIRoot { get; }
    protected virtual bool ClosesOtherInterfaces => false;
    protected virtual bool IsHUD => false;
    protected bool IsSuppressed => exclusiveUI != null && exclusiveUI != this;

    public bool allowsEscClose = true;

    protected List<CoordinatedUI> hudInterfaces => interfaces.Where(x => x.IsHUD).ToList();

    protected virtual void Awake()
    {
        interfaces.Add(this);
        wantsVisible = UIRoot != null && UIRoot.activeSelf;
        ApplyVisibility();
    }

    public virtual bool TryOpenUI()
    {
        if (IsSuppressed && !ClosesOtherInterfaces) return false;

        if (ClosesOtherInterfaces)
        {
            exclusiveUI = this;
            // Closing can invoke callbacks, so iterate over a snapshot.
            foreach (var ui in new List<CoordinatedUI>(interfaces))
            {
                if (ui == null || ui == this) 
                    continue;

                ////HUD elements won´t close when opening regular UIs
                //if (!ui.IsHUD) 
                //    ui.TryCloseUI();

                ui.ApplyVisibility();
            }
        }

        SetUIVisible(true);
        return true;
    }

    public virtual void TryCloseUI()
    {
        SetUIVisible(false);
        ReleaseExclusivity();
    }

    // Automatic previews must use this method too, so they respect exclusivity.
    protected void SetUIVisible(bool visible)
    {
        wantsVisible = visible;
        ApplyVisibility();
    }

    private void ApplyVisibility()
    {
        bool visible = wantsVisible && !IsSuppressed;
        if (UIRoot != null) UIRoot.SetActive(visible);
        OnVisibilityChanged(visible);
    }

    protected virtual void OnVisibilityChanged(bool visible) { }

    private void ReleaseExclusivity()
    {
        if (exclusiveUI != this) 
            return;

        exclusiveUI = null;

        SetHUDVisibility(true);

        foreach (var ui in new List<CoordinatedUI>(interfaces))
            if (ui != null) ui.ApplyVisibility();
    }

    protected virtual void OnDestroy()
    {
        interfaces.Remove(this);
        ReleaseExclusivity();
    }

    private void SetHUDVisibility(bool visible)
    {
        foreach(CoordinatedUI hud in hudInterfaces)
        {
            hud.SetUIVisible(visible);
        }
    }
}
