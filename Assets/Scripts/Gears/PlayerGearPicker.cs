using UnityEditor.SceneManagement;
using UnityEngine;

public class PlayerGearPicker : MonoBehaviour
{
    [SerializeField] private float radius = 10;

    [SerializeField] private float angle = 360;

    [SerializeField] private float searchInterval = 0.1f;

    [SerializeField] private LayerMask gearLayer;

    [SerializeField]
    private GearCollector collector;

    private GearAttractor attractor;

    private void Awake()
    {
        attractor = new GearAttractor(transform, radius, angle, searchInterval, gearLayer); 

        attractor.Begin();
    }

    private void OnEnable()
    {
        collector.OnScrewCollected += HandleGearCollected;
    }

    private void OnDisable()
    {
        collector.OnScrewCollected -= HandleGearCollected;
    }

    private void Update()
    {
        attractor.Tick();
    }

    private void HandleGearCollected(Gear gear)
    {
        attractor.TryRemoveAttractedGear(gear);

        PlayerEconomy.Instance.Add(gear.GetGearCurrentValue());

        GearsPool.instance.ReturnGear(gear);
    }
}
