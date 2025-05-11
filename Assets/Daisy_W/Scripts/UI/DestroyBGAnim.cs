using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyBGAnim : MonoBehaviour
{
    void OnDestroy()
    {
        //Ïú»Ù±³¾°¶¯»­
        transform.GetChild(0).DOKill();
        transform.GetChild(1).DOKill();
    }
}
