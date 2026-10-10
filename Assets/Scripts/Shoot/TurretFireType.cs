public enum TurretFireType
{
    /// <summary>
    /// Defines how turret should shoot
    /// </summary>
    
    None, //Null state
    Simple, // Normal shot
    Sequential, // Iterate shots from muzzleOrigins
    Multiple // Multiple proyectiles from each muzzleOrigin
}
