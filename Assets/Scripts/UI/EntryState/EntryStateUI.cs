using RainbowArt.CleanFlatUI;
using TMPro;
using UnityEngine;

public class EntryStateUI : MonoBehaviour
{
    [SerializeField]
    private AttackableTarget target;

    [SerializeField]
    private TextMeshProUGUI targetNameText;

    [SerializeField]
    private TextMeshProUGUI destroyedText;

    [SerializeField]
    private ProgressBar progressBar;

    private void Awake()
    {
        destroyedText.gameObject.SetActive(false);

        if(target != null)
        {
            progressBar.MaxValue = target.MaxHealth;
            progressBar.CurrentValue = target.MaxHealth;
            targetNameText.text = target.AttackableName;
        }
    }

    private void OnEnable()
    {
        if (target != null)
        {
            target.OnDamaged += HandleOnDamaged;
            target.OnDestroyed += HandleOnDestroyed;
            target.OnRepaired += HandleOnRepaired;
        }
    }

    private void OnDisable()
    {
        if (target != null)
        {
            target.OnDamaged -= HandleOnDamaged;
            target.OnDestroyed -= HandleOnDestroyed;
            target.OnRepaired -= HandleOnRepaired;
        }
    }

    private void HandleOnDamaged(float currentHealth)
    {
        progressBar.CurrentValue = target.CurrentHealth;
    }

    private void HandleOnDestroyed(AttackableTarget target)
    {
        progressBar.gameObject.SetActive(false);
        destroyedText.gameObject.SetActive(true);
    }

    private void HandleOnRepaired()
    {
        destroyedText.gameObject.SetActive(false);

        progressBar.CurrentValue = target.CurrentHealth;
        progressBar.gameObject.SetActive(true);
    }
}
