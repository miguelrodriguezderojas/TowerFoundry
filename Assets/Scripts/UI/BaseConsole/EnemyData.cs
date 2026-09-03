using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyData : MonoBehaviour
{
    [SerializeField]
    private Image icon;

    [SerializeField]
    private TextMeshProUGUI amount;

    public void SetIcon(Sprite sprite)
    {
        icon.sprite = sprite;
    }

    public void SetAmount(int amount)
    {
        this.amount.text = amount.ToString();
    }
}
