using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
public interface IMakeable
{
    float damage { get; set; }
    void Make();
}
public class TEST : MonoBehaviour
{
    public GameObject DiceRoot;

    private void Awake()
    {
        StartCoroutine(AnimateInstantiateGrids());
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            Instantiate(DiceRoot);
        }
    }
    IEnumerator AnimateInstantiateGrids()
    {
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                // 缩放动画（协程）
                StartCoroutine("ScaleUp");
                Debug.Log("one coroutine end.");
                yield return new WaitForSeconds(0.05f); // 每个地块延迟出现
            }
        }
    }
    IEnumerator ScaleUp()
    {
        Debug.Log("one ScaleUp coroutine end.");
        yield return null;
    }
}
