using UnityEngine;

public class GearSpawner : MonoBehaviour
{
    [SerializeField]
    private bool generateMeshes = true;

    [SerializeField] 
    private Gear gearPrefab;

    [SerializeField]
    private float minForce;

    [SerializeField]
    private float maxForce;

    [SerializeField]
    [Range(0f, 1f)]
    private float horizontalSpread = 0.5f;

    public void Spawn(Vector3 position, int amount)
    {
        if (generateMeshes)
        {
            SpawnMeshes(position, amount);
        }
        else
        {
            AutoGetGears(amount);
        }
    }

    private void AutoGetGears(int amount)
    {
        PlayerEconomy.Instance.Add(amount);
    }

    private void SpawnMeshes(Vector3 position, int amount)
    {
        int gearMaxValue = gearPrefab.GetGearMaxValue();

        while (amount > 0)
        {
            int gearValue = gearMaxValue;

            if (amount < gearMaxValue)
            {
                gearValue = amount;
            }

            SpawnGear(position, gearValue);

            amount -= gearValue;
        }
    }

    private void SpawnGear(Vector3 position, int value)
    {
        Gear gear = GearsPool.instance.GetGear();

        if (gear == null)
            return;

        gear.transform.SetPositionAndRotation(position, Random.rotation);

        Rigidbody rb = gear.GetComponent<Rigidbody>();

        // Dirección horizontal aleatoria
        Vector2 horizontal = Random.insideUnitCircle.normalized;

        // Mucha componente vertical, poca horizontal
        Vector3 dir = new Vector3(horizontal.x * horizontalSpread, 1f, horizontal.y * horizontalSpread).normalized;

        rb.AddForce(
            dir * Random.Range(minForce, maxForce),
            ForceMode.Impulse);

        rb.AddTorque(
            Random.insideUnitSphere * 5f,
            ForceMode.Impulse);

        gear.SetGearValue(value);
    }
}