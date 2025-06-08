using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GridDetail : MonoBehaviour
{
    GridMapGenerator gridMapGenerator;
    public GridManager GridManager;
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
    bool isFirst = true;
    private void Start()
    {
        gridMapGenerator = FindObjectOfType<GridMapGenerator>();
        showGridDetailText = Detail.GetComponentInChildren<TextMeshProUGUI>();
        gridImg = Detail.transform.GetChild(0).GetComponent<Image>();
    }
    public void Init()  //这个已经在gridmapgenerator调用了
    {
        for (int i = 0; i < GridManager.AllActiveGrids.Count; i++)
        {
            GridType gridType = GridManager.AllActiveGrids.ElementAt(i).Key;
            findIntTypeDic.Add(gridType, i);
            FrameList[i].transform.parent.GetComponent<Image>().sprite = GridManager.AllActiveGrids[gridType].sprite;
            FrameList[i].sprite = OriginalFrame;
            ActiveList.Add(FrameList[i]);
        }
        for (int i = GridManager.AllActiveGrids.Count; i < FrameList.Count; i++)
        {
            FrameList[i].sprite = NotActiveFrame;
        }
    }
    public void ShowDetail(int ButtonID)
    {
        var tutoPanel = FindObjectOfType<TutorialPanel>();
        if (GridManager.isXinShou && isFirst && tutoPanel != null)
        {
            var tuto = FindObjectOfType<TutorialProcessManager>();
            if (tutoPanel.textIndex == 8)
            {
                tuto.ShowDialog(9, 5);
                isFirst = false;
            }
        }
        if (ButtonID > GridManager.AllActiveGrids.Count - 1) return;
        GridType gridType = GridType.XuTai;
        foreach (var kvp in findIntTypeDic)
        {
            if (kvp.Value.Equals(ButtonID))
            {
                gridType = kvp.Key;
            }
        }
        Vector3 pos = TextRightPos.position;
        Detail.transform.position = pos;
        if (GridManager.havePowGrids.Contains(gridType))
        {
            showGridDetailText.text = string.Format(GridManager.AllActiveGrids[gridType].EffectTemplate,GridManager.AllActiveGrids[gridType].EffectNum);
        }
        if (!GridManager.havePowGrids.Contains(gridType))
        {
            showGridDetailText.text = GridManager.AllActiveGrids[gridType].EffectTemplate;
        }
        gridImg.sprite = GridManager.AllActiveGrids[gridType].sprite;
        Anima();
    }
    public void ChangeFrame(Vector2Int leftGrid, Vector2Int rightGrid)  //��ʼʱ����һ�Σ�����ÿ���ƶ����ã����������ҵؿ�����꣬�����ı�졢�ƿ�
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
    public void ChangeText(Vector2Int whichGrid)  //Ԥѡ�ؿ�ʱ��ʾ���飬������Ԥѡ�ؿ������
    {
        if (gridMapGenerator.grids.ContainsKey(whichGrid))
        {
            GridType gridType = gridMapGenerator.grids[whichGrid];
            //if (gridType == GridType.XuTai) { HideDetail(); return; }
            Vector3 pos = TextRightPos.position;
            Detail.transform.position = pos;
            if (GridManager.havePowGrids.Contains(gridType))
            {
                showGridDetailText.text = string.Format(GridManager.AllActiveGrids[gridType].EffectTemplate, GridManager.AllActiveGrids[gridType].EffectNum);
            }
            if (!GridManager.havePowGrids.Contains(gridType))
            {
                showGridDetailText.text = GridManager.AllActiveGrids[gridType].EffectTemplate;
            }
            gridImg.sprite = GridManager.AllActiveGrids[gridType].sprite;
            Anima();
        }
    }
    public void HideDetail()
    {
        Detail.SetActive(false);
    }
    public void UpUIAnima(bool isLeft)   //����UI�Ķ�����Ԥѡ�ؿ�Ŵ�
    {
        StopAllCoroutines(); // ֹ֮ͣǰ�Ķ�������ֹ����

        StartCoroutine(PlayUIAnimation(isLeft));
    }

    IEnumerator PlayUIAnimation(bool isLeft)
    {
        float enlargeTime = 0.15f;
        float shrinkTime = 0.2f;
        float maxScale = 1.2f;  // �Ŵ�1.2��
        Vector3 originalScale = Vector3.one;

        Transform enlargeTarget = isLeft ? UpLeftbg.transform : UpRightbg.transform;
        Transform shrinkTarget = isLeft ? UpRightbg.transform : UpLeftbg.transform;

        // �Ȱ�Ҫ���صĶ���ָ�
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

        // ����Ŀ�����Ŵ�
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
    public void ResetUIBgScale()  //��Ԥѡ�׶ε��ã�����������UI�Ĵ�С
    {
        UpLeftbg.transform.localScale = Vector3.one;
        UpRightbg.transform.localScale = Vector3.one;
    }

    void Anima()
    {
        Detail.SetActive(true);
        Detail.transform.localScale = Vector3.zero; // ����Ϊ0
        StartCoroutine(PlayScaleAnimation());
    }

    IEnumerator PlayScaleAnimation()
    {
        float enlargeTime = 0.15f; // �Ŵ�ʱ��
        float shrinkTime = 0.2f;   // ����ʱ��
        float maxScale = 1.2f;     // ���Ŵ�1.2��

        Vector3 targetScale = Vector3.one;
        Vector3 enlargedScale = Vector3.one * maxScale;

        float timer = 0f;

        // ��һ�����Ŵ�
        while (timer < enlargeTime)
        {
            timer += Time.deltaTime;
            float t = timer / enlargeTime;
            Detail.transform.localScale = Vector3.Lerp(Vector3.zero, enlargedScale, t);
            yield return null;
        }
        Detail.transform.localScale = enlargedScale;

        // �ڶ���������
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
}
