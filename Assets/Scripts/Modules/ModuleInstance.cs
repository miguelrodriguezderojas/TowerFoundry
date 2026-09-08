using UnityEngine;

public enum ModuleState { World, Inventory, Equipped, Mounted }

// Per-item data. This component survives every inventory and turret transfer.
[DisallowMultipleComponent]
public class ModuleInstance : MonoBehaviour
{
    [SerializeField] private ModuleDefinition definition;
    [SerializeField, Range(0f, 100f)] private float currentWear = 100f;
    [SerializeField] private Transform[] worldObjects = new Transform[0];
    [SerializeField] private Transform[] builtObjects = new Transform[0];

    public ModuleDefinition Definition => definition;
    public float CurrentWear => currentWear;
    public ModuleState State { get; private set; }
    public Turret MountedTurret { get; private set; }

    private void Awake()
    {
        if (State == ModuleState.World) SetState(ModuleState.World);
    }

    public void SetWear(float value) => currentWear = Mathf.Clamp(value, 0f, 100f);

    public void SetState(ModuleState state, Turret turret = null)
    {
        State = state;
        MountedTurret = turret;
        bool mounted = state == ModuleState.Mounted;
        foreach (var obj in worldObjects) if (obj != null) obj.gameObject.SetActive(!mounted);
        foreach (var obj in builtObjects) if (obj != null) obj.gameObject.SetActive(mounted);
        var body = GetComponent<Rigidbody>();
        body.isKinematic = state != ModuleState.World;
        body.useGravity = state == ModuleState.World;
    }
}
