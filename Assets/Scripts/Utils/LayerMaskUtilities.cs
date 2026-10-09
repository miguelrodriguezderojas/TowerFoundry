using UnityEngine;

public static class LayerMaskUtilities
{
    public static LayerMask GetLayerMaskFromName(string layerName)
    {
        return LayerMask.GetMask(layerName);
    }
}
