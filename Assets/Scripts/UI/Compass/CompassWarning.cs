using UnityEngine;

public class CompassWarning : MonoBehaviour
{

    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    // Run after CompassUI.Update, regardless of script execution order.
    private void LateUpdate()
    {
        rectTransform.rotation = Quaternion.identity;
    }
}
