using UnityEngine;

public class PoolingManager : MonoBehaviour
{
    public static PoolingManager Instance;

    [SerializeField]
    private GameObject projectilesPoolsParent;

    [SerializeField]
    private GameObject muzzleFlashVFXPoolsParent;

    [SerializeField]
    private GameObject impactAndExplosionVFXPoolsParent;

    private void Awake()
    {
        Instance = this;
    }

    public Transform GetProjectilesPoolsParent()
    {
        return projectilesPoolsParent.transform;
    }

    public Transform GetMuzzleFlashVFXPoolsParent()
    {
        return muzzleFlashVFXPoolsParent.transform;
    }

    public Transform GetImpactAndExplosionVFXPoolsParent()
    {
        return impactAndExplosionVFXPoolsParent.transform;
    }
}
