using TMPro;
using UnityEngine;

public class Notification : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI header;

    [SerializeField]
    TextMeshProUGUI content;

    public void SetHeader(string header)
    {
        this.header.text = header;
    }

    public void SetContent(string content)
    {
        this.content.text = content;
    }
}
