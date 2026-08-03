using UnityEngine;

[RequireComponent(typeof(Outline))]
public class OutlineTarget : MonoBehaviour, IHighlightable
{
    private Outline outline;

    private void Awake()
    {
        outline = GetComponent<Outline>();
        outline.enabled = false;
    }

    public void Highlight(bool enabled)
    {
        //si no existe holdable o no esta siendo agarrado se enciende
        outline.enabled = enabled;
    }
}