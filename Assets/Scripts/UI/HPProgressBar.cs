using RainbowArt.CleanFlatUI;
using UnityEngine;

public class HPProgressBar : MonoBehaviour
{
    [SerializeField]
    private Enemy enemy;

    [SerializeField]
    private ProgressBar progressBar;

    //private void Start()
    //{
    //    UpdateProgressBar();
    //}

    private void OnEnable()
    {
        enemy.OnHpModified += UpdateProgressBar;
    }

    private void OnDisable()
    {
        enemy.OnHpModified -= UpdateProgressBar;
    }

    private void UpdateProgressBar()
    {
        progressBar.CurrentValue = enemy.CurrentHealth;
        progressBar.MaxValue = enemy.definition.maxHealth;
    }
}
