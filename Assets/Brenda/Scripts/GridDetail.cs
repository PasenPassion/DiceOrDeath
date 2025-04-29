using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GridDetail : MonoBehaviour
{
    GridMapGenerator gridMapGenerator;
    public GridEffectCS gridEffectCS;
    public List<Image> FrameList = new List<Image>();
    List<Image> ActiveList = new List<Image>();
    Dictionary<GridType, int> findIntTypeDic = new Dictionary<GridType, int>();
    public Sprite leftFrame;
    public Sprite rightFrame;
    public Sprite OriginalFrame;
    public Sprite NotActiveFrame;
    public Image UpLeftbg;
    public Image UpRightbg;
    public Transform TextRightPos;
    TextMeshProUGUI showGridDetailText;
    Image gridImg;
    public GameObject Detail;
    public static bool isTutoFirstShowDetail = false;//新手教程第一关第一次显示详情
    private void Start()
    {
        gridMapGenerator = FindObjectOfType<GridMapGenerator>();
        showGridDetailText = Detail.GetComponentInChildren<TextMeshProUGUI>();
        gridImg = Detail.transform.GetChild(0).GetComponent<Image>();
    }
    public void Init()
    {
        if (isTutoFirstShowDetail)
        {
            gridEffectCS.StartLoad();
        }
        for (int i = 0; i < GridEffectCS.AllActiveGrids.Count; i++)
        {
            GridType gridType = GridEffectCS.AllActiveGrids.ElementAt(i).Key;
            findIntTypeDic.Add(gridType, i);
            FrameList[i].transform.parent.GetComponent<Image>().sprite = GridEffectCS.AllActiveGrids[gridType].sprite;
            FrameList[i].sprite = OriginalFrame;
            ActiveList.Add(FrameList[i]);
        }
        for (int i = GridEffectCS.AllActiveGrids.Count; i < FrameList.Count; i++)
        {
            FrameList[i].sprite = NotActiveFrame;
        }
    }
    public void ShowDetail(int ButtonID)
    {
        if (isTutoFirstShowDetail)
        {
            isTutoFirstShowDetail = false;
            ProcessManager.Instance.ShowDialog(10, 6);
        }
        if (ButtonID > GridEffectCS.AllActiveGrids.Count - 1) return;
        GridType gridType = GridType.XuTai;
        foreach (var kvp in findIntTypeDic)
        {
            if (kvp.Value.Equals(ButtonID))
            {
                gridType = kvp.Key;
                if (gridType == GridType.XuTai) { HideDetail(); return; }
            }
        }
        Vector3 pos = TextRightPos.position;
        Detail.transform.position = pos;
        showGridDetailText.text = GridEffectCS.AllActiveGrids[gridType].CurrentEffect;
        gridImg.sprite = GridEffectCS.AllActiveGrids[gridType].sprite;
        Anima();
    }
    public void ChangeFrame(Vector2Int leftGrid, Vector2Int rightGrid)  //开始时调用一次，骰子每次移动调用，传过来左右地块的坐标，用来改变红、黄框
    {

        foreach (Image image in ActiveList)
        {
            image.sprite = OriginalFrame;
        }
        if (gridMapGenerator.grids.ContainsKey(leftGrid))
        {
            GridType leftgridType = gridMapGenerator.grids[leftGrid];
            int leftindex = findIntTypeDic[leftgridType];
            FrameList[leftindex].sprite = leftFrame;
        }
        if (gridMapGenerator.grids.ContainsKey(rightGrid))
        {
            GridType rightgridType = gridMapGenerator.grids[rightGrid];
            int rightindex = findIntTypeDic[rightgridType];
            FrameList[rightindex].sprite = rightFrame;
        }

    }
    public void ChangeText(Vector2Int whichGrid)  //预选地块时显示详情，传过来预选地块的坐标
    {
        if (gridMapGenerator.grids.ContainsKey(whichGrid))
        {
            GridType gridType = gridMapGenerator.grids[whichGrid];
            if (gridType == GridType.XuTai) { HideDetail(); return; }
            Vector3 pos = TextRightPos.position;
            Detail.transform.position = pos;
            showGridDetailText.text = GridEffectCS.AllActiveGrids[gridType].CurrentEffect;
            gridImg.sprite = GridEffectCS.AllActiveGrids[gridType].sprite;
            Anima();
        }
    }
    public void HideDetail()
    {
        Detail.SetActive(false);
    }
    public void UpUIAnima(bool isLeft)   //上面UI的动画，预选地块放大
    {
        StopAllCoroutines(); // 停止之前的动画，防止叠加

        StartCoroutine(PlayUIAnimation(isLeft));
    }

    IEnumerator PlayUIAnimation(bool isLeft)
    {
        float enlargeTime = 0.15f;
        float shrinkTime = 0.2f;
        float maxScale = 1.2f;  // 放大到1.2倍
        Vector3 originalScale = Vector3.one;

        Transform enlargeTarget = isLeft ? UpLeftbg.transform : UpRightbg.transform;
        Transform shrinkTarget = isLeft ? UpRightbg.transform : UpLeftbg.transform;

        // 先把要缩回的对象恢复
        float timer = 0f;
        Vector3 startScale = shrinkTarget.localScale;
        while (timer < shrinkTime)
        {
            timer += Time.deltaTime;
            float t = timer / shrinkTime;
            shrinkTarget.localScale = Vector3.Lerp(startScale, originalScale, t);
            yield return null;
        }
        shrinkTarget.localScale = originalScale;

        // 再让目标对象放大
        timer = 0f;
        Vector3 enlargedScale = originalScale * maxScale;
        while (timer < enlargeTime)
        {
            timer += Time.deltaTime;
            float t = timer / enlargeTime;
            enlargeTarget.localScale = Vector3.Lerp(originalScale, enlargedScale, t);
            yield return null;
        }
        enlargeTarget.localScale = enlargedScale;
    }
    public void ResetUIBgScale()  //非预选阶段调用，重置下上面UI的大小
    {
        UpLeftbg.transform.localScale = Vector3.one;
        UpRightbg.transform.localScale = Vector3.one;
    }

    void Anima()
    {
        Detail.SetActive(true);
        Detail.transform.localScale = Vector3.zero; // 先设为0
        StartCoroutine(PlayScaleAnimation());
    }

    IEnumerator PlayScaleAnimation()
    {
        float enlargeTime = 0.15f; // 放大时间
        float shrinkTime = 0.2f;   // 缩回时间
        float maxScale = 1.2f;     // 最大放大到1.2倍

        Vector3 targetScale = Vector3.one;
        Vector3 enlargedScale = Vector3.one * maxScale;

        float timer = 0f;

        // 第一步：放大
        while (timer < enlargeTime)
        {
            timer += Time.deltaTime;
            float t = timer / enlargeTime;
            Detail.transform.localScale = Vector3.Lerp(Vector3.zero, enlargedScale, t);
            yield return null;
        }
        Detail.transform.localScale = enlargedScale;

        // 第二步：缩回
        timer = 0f;
        while (timer < shrinkTime)
        {
            timer += Time.deltaTime;
            float t = timer / shrinkTime;
            Detail.transform.localScale = Vector3.Lerp(enlargedScale, targetScale, t);
            yield return null;
        }
        Detail.transform.localScale = targetScale;
    }
    /* public void Test()
     {
         ChangeFrame(TestLeft, TestRight);
     }*/
}
