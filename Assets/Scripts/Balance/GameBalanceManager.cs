using UnityEngine;

public class GameBalanceManager : MonoBehaviour
{
    [SerializeField]
    private ProjectileBalanceConfig projectileBalanceConfig;

    private void Awake()
    {
        ProjectileStatsFactory.Initialize(projectileBalanceConfig);
    }
}