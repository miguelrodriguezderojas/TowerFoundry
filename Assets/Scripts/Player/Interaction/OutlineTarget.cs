using UnityEngine;

[RequireComponent(typeof(Outline))]
public class OutlineTarget : MonoBehaviour, IHighlightable
{
    private Outline outline;

    private Holdable holdable;

    private void Awake()
    {
        outline = GetComponent<Outline>();
        outline.enabled = false;

        holdable = GetComponent<Holdable>();
    }

    public void Highlight(bool enabled)
    {
        //si no existe holdable o no esta siendo agarrado se enciende
        outline.enabled = enabled;
    }
}