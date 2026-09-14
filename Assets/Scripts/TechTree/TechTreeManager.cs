using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class TechTreeManager : MonoBehaviour, IGameSystem
{
    public static TechTreeManager Instance { get; private set; }

    [SerializeField] private TechTreeDefinition techTreeDefinition;

    private TechTreeProgress progress = new TechTreeProgress();

    public TechTreeDefinition Definition => techTreeDefinition;

    public event Action<TechTreeItemDefinition> OnItemStateChanged;
    public event Action OnTreeConfigured;
    public bool IsInitialized { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public Task Initialize()
    {
        if (!TechTreeGraph.TryBuild(techTreeDefinition != null ? techTreeDefinition.Items : null, out _, out var error))
        {
            Debug.LogError("Invalid TechTreeDefinition: " + error, this);
            return Task.CompletedTask;
        }
        InitializeTechTree();
        IsInitialized = true;
        OnTreeConfigured?.Invoke();

        return Task.CompletedTask;
    }

    public Task InitializeWorld()
    {
        return Task.CompletedTask;
    }

    public Task StartGame()
    {
        return Task.CompletedTask;
    }

    public TechTreeItemState GetItemState(TechTreeItemDefinition item)
    {
        return progress.GetState(item);
    }

    public void UnlockItem(TechTreeItemDefinition item)
    {
        if (progress.UnlockItem(item))
        {
            OnItemStateChanged?.Invoke(item);
        }
    }

    /// <summary>Queries the existing progress rules without changing unlock state.</summary>
    public List<TechTreeItemDefinition> GetAvailableUnlocks()
    {
        var candidates = new List<TechTreeItemDefinition>();
        if (!IsInitialized || techTreeDefinition == null) return candidates;
        foreach (var item in techTreeDefinition.Items)
            if (item != null && item.Module != null && GetItemState(item) == TechTreeItemState.Available)
                candidates.Add(item);
        return candidates;
    }

    /// <summary>Validated research entry point; the existing individual unlock API is preserved.</summary>
    public bool TryUnlockAvailableItem(TechTreeItemDefinition item)
    {
        if (!GetAvailableUnlocks().Contains(item)) return false;
        UnlockItem(item);
        return true;
    }

    private void InitializeTechTree()
    {
        foreach(TechTreeItemDefinition item in techTreeDefinition.Items)
        {
            if (item.DefaultUnlocked)
            {
                progress.UnlockItem(item);
            }
        }
    }
}
