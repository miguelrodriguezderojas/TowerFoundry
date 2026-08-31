using System.Collections.Generic;
using UnityEngine;

public class MuzzleFlashPool : MonoBehaviour
{
    private Queue<PooledMuzzleFlash> pool = new();

    private GameObject parent;

    public void CreatePool(WeaponBuiltModule weapon)
    {
        ParticleSystem muzzleVFX = weapon.GetMuzzleFlashVFX();

        int size = CalculatePoolSize(muzzleVFX, weapon.shotsPerMinute * weapon.projectilesPerShot);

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

        return poolSize * 2;
    }

    public PooledMuzzleFlash GetMuzzleFlashVFX()
    {
        if (pool.Count == 0)
            return null;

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
