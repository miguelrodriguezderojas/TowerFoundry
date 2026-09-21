using UnityEngine;

public class CompassUI : MonoBehaviour
{
    [SerializeField]
    private RectTransform compassParent;

    private void Update()
    {
        Player player = Player.Instance;

        if (player != null)
        {
            float rotation = player.GetPlayerVerticalRotation();

            compassParent.localEulerAngles = new Vector3(0f, 0f, rotation);
        }
    }
}
