using UnityEngine;

public class CompassWarning : MonoBehaviour
{

    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    private void Update()
    {
        rectTransform.rotation = Quaternion.identity;
    }
}
