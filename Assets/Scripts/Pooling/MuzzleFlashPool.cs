using System.Collections.Generic;
using UnityEngine;

public class MuzzleFlashPool : MonoBehaviour
{
    private Queue<PooledMuzzleFlash> pool = new();

    private GameObject parent;
    private PooledMuzzleFlash prefab;

    public void CreatePool(WeaponBuiltModule weapon)
    {
        prefab = weapon.muzzleFlashVFX;
        ParticleSystem muzzleVFX = weapon.GetMuzzleFlashVFX();

        int size = CalculatePoolSize(muzzleVFX, weapon.ShotsPerMinute * weapon.projectilesPerShot);

        parent = new GameObject($"{weapon.GetModuleDefinition().moduleName}MuzzleFlashVFX Pool");
        parent.transform.SetParent(PoolingManager.Instance.GetMuzzleFlashVFXPoolsParent());

        for (int i = 0; i < size; i++)
        {
            PooledMuzzleFlash vfx = Instantiate(weapon.muzzleFlashVFX, parent.transform).GetComponent<PooledMuzzleFlash>();

            vfx.SetPool(this);
            vfx.gameObject.SetActive(false);

            pool.Enqueue(vfx);
        }
    }

    private int CalculatePoolSize(ParticleSystem particleSystem, float shotsPerMinute)
    {
        float duration = particleSystem.main.duration * particleSystem.main.simulationSpeed;

        float shotsInterval = 60f / shotsPerMinute;

        int poolSize = Mathf.RoundToInt(duration / shotsInterval);

        return Mathf.Clamp(poolSize * 3, 1, 256);
    }

    public PooledMuzzleFlash GetMuzzleFlashVFX()
    {
        if (pool.Count == 0)
        {
            var extra = Instantiate(prefab, parent.transform);
            extra.SetPool(this);
            pool.Enqueue(extra);
        }

        PooledMuzzleFlash muzzleFlashVFX = pool.Dequeue();

        muzzleFlashVFX.gameObject.SetActive(true);
        muzzleFlashVFX.PlayVFX();

        return muzzleFlashVFX;
    }

    public void ReturnMuzzleFlashVFX(PooledMuzzleFlash particleSystem)
    {
        particleSystem.gameObject.SetActive(false);
        particleSystem.ForceStopVFX();

        pool.Enqueue(particleSystem);
    }
}
