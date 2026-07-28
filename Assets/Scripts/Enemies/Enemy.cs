using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Transform aimOrigin;

    private void Start()
    {
        EnemyManager.Instance.enemies.Add(this);
    }
}
