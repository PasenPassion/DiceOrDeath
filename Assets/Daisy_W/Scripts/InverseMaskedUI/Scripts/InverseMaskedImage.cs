using UnityEngine;
using UnityEngine.UI;

public class InverseMaskedImage : Image
{
    public RectTransform maskRect;

    public override bool Raycast(Vector2 screenPoint, Camera eventCamera)
    {
        if (maskRect == null)
            return base.Raycast(screenPoint, eventCamera);

        if (RectTransformUtility.RectangleContainsScreenPoint(maskRect, screenPoint, eventCamera))
            return false;

        return base.Raycast(screenPoint, eventCamera);
    }
}
