using UnityEngine;

public class PooledMuzzleFlash : MonoBehaviour
{
    private MuzzleFlashPool pool;

    private ParticleSystem muzzleFlashVFX;

    private void Awake()
    {
        muzzleFlashVFX = GetComponent<ParticleSystem>();

        var main = muzzleFlashVFX.main;
        main.stopAction = ParticleSystemStopAction.Callback;
    }

    public void SetPool(MuzzleFlashPool pool)
    {
        this.pool = pool;
    }

    private void OnParticleSystemStopped()
    {
        pool.ReturnMuzzleFlashVFX(this);
    }

    public void PlayVFX()
    {
        muzzleFlashVFX.Play();
    }

    public void ForceStopVFX()
    {
        muzzleFlashVFX.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }
}
