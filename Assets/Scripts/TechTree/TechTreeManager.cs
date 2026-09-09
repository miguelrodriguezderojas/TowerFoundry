using System;
using System.Threading.Tasks;
using UnityEngine;

public class TechTreeManager : MonoBehaviour, IGameSystem
{
    public static TechTreeManager Instance { get; private set; }

    [SerializeField] private TechTreeDefinition techTreeDefinition;

    private TechTreeProgress progress = new TechTreeProgress();

    public TechTreeDefinition Definition => techTreeDefinition;

    public event Action<TechTreeItemDefinition> OnItemStateChanged;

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
