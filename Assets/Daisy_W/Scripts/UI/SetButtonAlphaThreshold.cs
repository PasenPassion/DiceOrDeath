using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SetButtonAlphaThreshold : MonoBehaviour
{
    [Range(0, 1)]
    public float alphaThreshold = 0.1f;
    private void Start()
    {
        GetComponent<Image>().alphaHitTestMinimumThreshold = alphaThreshold;
    }
}
