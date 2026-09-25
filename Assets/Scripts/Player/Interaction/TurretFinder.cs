using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

public class TurretFinder : MonoBehaviour, IWorldInitializable
{
    public static TurretFinder Instance;

    [SerializeField]
    private LayerMask turretLayer;

    [SerializeField]
    private int detectionRange;

    private Turret currentTurret;

    public Turret CurrentTurret => currentTurret;

    public event Action<Turret> OnCurrentTurretChanged;

    public event Action<Turret> OnTurretSelected;

    private void Awake()
    {
        Instance = this;
    }

    public Task InitializeWorld()
    {
        InputManager.Instance.Actions.Player.Interact.performed += TrySelectTurret;

        return Task.CompletedTask;
    }

    private void Update()
    {
        TryFindTurret();
    }

    private void TryFindTurret()
    {
        Ray ray = new(Camera.main.transform.position, Camera.main.transform.forward);

        Turret turret = null;

        if (Physics.Raycast(ray, out RaycastHit hit, detectionRange, turretLayer))
        {
            turret = hit.collider.GetComponentInParent<Turret>();
        }

        if (turret == currentTurret)
            return;

        currentTurret = turret;

        OnCurrentTurretChanged?.Invoke(currentTurret);
    }

    private void TrySelectTurret(InputAction.CallbackContext ctx)
    {
        if(currentTurret == null)
            return;

        OnTurretSelected?.Invoke(currentTurret);
    } 

    public Turret GetPointedTurret()
    {
        return currentTurret;
    }
}
