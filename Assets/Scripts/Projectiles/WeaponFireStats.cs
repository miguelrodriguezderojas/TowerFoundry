using UnityEngine;

// Value data shared by all firing sources.
[System.Serializable]
public struct WeaponFireStats
{
    public float shotsPerMinute, range, projectileSpeed;
    public int projectilePiercings;
    public float directDamage, explosionDamage, explosionRadius;
    public float dotDamage, dotDuration;
    [Range(0f, 1f)] public float slowAmount;
    public float slowDuration, stunDuration;
    public float ProjectileLifetime => projectileSpeed > 0f ? Mathf.Max(0f, range) / projectileSpeed : 0f;
    public bool CanFire => shotsPerMinute > 0f && projectileSpeed > 0f && range > 0f;
}
