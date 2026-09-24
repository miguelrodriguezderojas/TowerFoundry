using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public class CompassUI : CoordinatedUI
{
    [SerializeField]
    private RectTransform compassParent;

    [SerializeField]
    private List<CompassWarning> compassWarnings;

    [SerializeField]
    private GameObject parent;

    protected override GameObject UIRoot => parent;

    protected override bool IsHUD => true;

    private void Start()
    {
        DisableCompassWarnings();

        EnemyManager.Instance.OnEnemyRegistered += HandleEnemiesUpdate;
        EnemyManager.Instance.OnEnemyUnregistered += HandleEnemiesUpdate;
    }

    private void Update()
    {
        Player player = Player.Instance;

        if (player != null)
        {
            float rotation = player.GetPlayerVerticalRotation();

            compassParent.localEulerAngles = new Vector3(0f, 0f, rotation);
        }
    }

    private void HandleEnemiesUpdate(Enemy enemy)
    {
        CompassWarning compassWarning = compassWarnings.FirstOrDefault(x => x.direction == enemy.spawnDirection);

        int directionCount = EnemyManager.Instance.GetAliveCount(enemy.spawnDirection);

        if(directionCount <= 0)
        {
            if (compassWarning.gameObject.activeSelf)
            {
                compassWarning.gameObject.SetActive(false);
            }
        }
        else
        {
            if (!compassWarning.gameObject.activeSelf)
            {
                compassWarning.gameObject.SetActive(true);
            }
        }
    }

    private void DisableCompassWarnings()
    {
        foreach (CompassWarning warning in compassWarnings)
        {
            warning.gameObject.SetActive(false);
        }
    }
}
