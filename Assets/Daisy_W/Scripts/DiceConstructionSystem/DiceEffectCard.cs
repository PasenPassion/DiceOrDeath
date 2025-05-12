using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections.Generic;

public class DiceEffectCard : MonoBehaviour, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
{
    DiceConstructionSystem constructionSystem;
    ProcessManager processManager;
    DiceManager diceManager;
    Transform diceParent;

    int max_useTimes = 3;
    static Dictionary<DiceEffect, int> current_useTimes = new()
    {
        { DiceEffect.ChangePoint1,0 },
        { DiceEffect.ChangePoint2,0 },
        { DiceEffect.ChangePoint3,0 },
        { DiceEffect.ChangePoint4,0 },
        { DiceEffect.Coexist1,0 },
        { DiceEffect.Coexist2,0 },
        { DiceEffect.Coexist3,0 },
        { DiceEffect.Coexist4,0 },
        { DiceEffect.ScoreMultiply2,0 },
        { DiceEffect.PointAdd2,0 },
        { DiceEffect.GridAdd40,0 },
        { DiceEffect.CoinAdd2,0 },
        { DiceEffect.NextMultiply3,0}
    };
    public DiceEffect effect;
    public DiceEffectType effectType;
    public int cost;
    public string description;

    public Image detailImage;
    TextMeshProUGUI detailText;
    public Image highlightGrid;

    Vector3 originalPosition;
    Vector3 originalScale;
    RectTransform rectTransform;

    private void Start()
    {
        constructionSystem = FindObjectOfType<DiceConstructionSystem>();
        processManager = ProcessManager.Instance;
        diceManager = FindObjectOfType<DiceManager>();
        diceParent = constructionSystem.diceParent;

        detailText = detailImage.GetComponentInChildren<TextMeshProUGUI>();
        rectTransform = GetComponent<RectTransform>();
    }
    public void SetOriginalData()
    {
        //����ʹ�ô���
        current_useTimes = new()
        {
            { DiceEffect.ChangePoint1,0 },
            { DiceEffect.ChangePoint2,0 },
            { DiceEffect.ChangePoint3,0 },
            { DiceEffect.ChangePoint4,0 },
            { DiceEffect.Coexist1,0 },
            { DiceEffect.Coexist2,0 },
            { DiceEffect.Coexist3,0 },
            { DiceEffect.Coexist4,0 },
            { DiceEffect.ScoreMultiply2,0 },
            { DiceEffect.PointAdd2,0 },
            { DiceEffect.GridAdd40,0 },
            { DiceEffect.CoinAdd2,0 },
            { DiceEffect.NextMultiply3,0}
        };
        originalPosition = transform.position;
        originalScale = transform.localScale;
    }
    public void OnDrag(PointerEventData eventData)
    {
        UpdateCardPosition(eventData);
        HandleHighlightGrid();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        ProcessCardDrop();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        detailImage.gameObject.SetActive(true);
        //int cost;
        //if (effectType == DiceEffectType.ChangePoint)
        //{
        //    cost = 7;
        //}
        //else if (effectType == DiceEffectType.Coexist)
        //{
        //    cost = 9;
        //}
        //else if (effectType == DiceEffectType.Upgrade)
        //{
        //    cost = 10;
        //}
        //else
        //    cost = 0;
        detailText.text = "cost: " + cost + '\n' + "Ч��:" + description;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        detailImage.gameObject.SetActive(false);
    }

    // Update the position of the card while dragging
    private void UpdateCardPosition(PointerEventData eventData)
    {
        Vector2 localPoint;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform.parent as RectTransform,
            eventData.position, eventData.pressEventCamera, out localPoint))
        {
            rectTransform.anchoredPosition = localPoint;
        }
    }

    // Handle highlighting grid when dragging over potential targets
    private void HandleHighlightGrid()
    {
        RectTransform targetUIWithMaxOverlap = GetTargetUIWithMaxOverlap();
        if (targetUIWithMaxOverlap != null)
        {
            highlightGrid.gameObject.SetActive(true);
            highlightGrid.rectTransform.position = targetUIWithMaxOverlap.position;
        }
        else
        {
            highlightGrid.gameObject.SetActive(false);
        }
    }
    //������Ƭ����
    private void ProcessCardDrop()
    {
        RectTransform targetUIWithMaxOverlap = GetTargetUIWithMaxOverlap();

        if (targetUIWithMaxOverlap != null)
        {
            int index = targetUIWithMaxOverlap.GetSiblingIndex();
            //���ж�Ǯ�Ƿ������Ƿ�������Ӹ�Ч������ʹ�ô����Ƿ񳬳�����
            if (!processManager.isEnoughCoins(cost) || !CanAddEffect(index) || current_useTimes[effect] >= max_useTimes)
            {
                transform.DOMove(originalPosition, 0.4f);
                highlightGrid.gameObject.SetActive(false);
                return;
            }
            processManager.ChangeCoinsNumber(-cost);
            current_useTimes[effect]++;
            //����Ǯ�����ˢ�°�ť�Ŀɽ�����
            constructionSystem.SetUpdateButtonActive();

            highlightGrid.gameObject.SetActive(false);
            Debug.Log("Add " + effect + " effect to " + targetUIWithMaxOverlap.name);

            ApplyEffectAndAnimate(targetUIWithMaxOverlap);
        }
        else
        {
            //�ص�ԭλ
            transform.DOMove(originalPosition, 0.4f);
        }
    }
    bool CanAddEffect(int index)
    {
        if (effectType == DiceEffectType.Coexist)
        {
            int addPoint = 0;

            if (effect == DiceEffect.Coexist1)
                addPoint = 1;
            else if (effect == DiceEffect.Coexist2)
                addPoint = 2;
            else if (effect == DiceEffect.Coexist3)
                addPoint = 3;
            else if (effect == DiceEffect.Coexist4)
                addPoint = 4;

            var points = diceManager.DiceRoot.GetChild(index).GetComponent<DiceBase>().Points;
            int count = points.Count;
            //��������������ã������������е���
            if (count >= 3 || points.Contains(addPoint))
            {
                return false;
            }
        }
        else if (effectType == DiceEffectType.ChangePoint)
        {
            int changePoint = 0;

            if (effect == DiceEffect.ChangePoint1)
                changePoint = 1;
            else if (effect == DiceEffect.ChangePoint2)
                changePoint = 2;
            else if (effect == DiceEffect.ChangePoint3)
                changePoint = 3;
            else if (effect == DiceEffect.ChangePoint4)
                changePoint = 4;
            var points = diceManager.DiceRoot.GetChild(index).GetComponent<DiceBase>().Points;
            //���ܱ�����е���
            if (points.Contains(changePoint))
            {
                return false;
            }
        }
        else if (effectType == DiceEffectType.Upgrade)
        {
            var mat = diceManager.DiceRoot.GetChild(index).GetComponent<DiceBase>().Material;
            var seal = diceManager.DiceRoot.GetChild(index).GetComponent<DiceBase>().Seal;
            //���ܱ�����в��ʻ���������ӡ��
            if ((effect == DiceEffect.ScoreMultiply2 && mat == DiceMaterial.ScoreMultiply2)
                || (effect == DiceEffect.PointAdd2 && mat == DiceMaterial.PointAdd2)
                || (effect == DiceEffect.GridAdd40 && mat == DiceMaterial.GridAdd40)
                || (effect == DiceEffect.CoinAdd2 && seal == Seal.CoinAdd2)
                || (effect == DiceEffect.NextMultiply3 && seal == Seal.NextMultiply3))
            {
                return false;
            }
        }
        return true;
    }
    //�õ��뿨Ƭ�ص��������Ŀ��UI
    private RectTransform GetTargetUIWithMaxOverlap()
    {
        RectTransform targetUIWithMaxOverlap = null;
        float maxOverlapArea = 0;

        foreach (Transform child in diceParent.transform)
        {
            var targetUI = child.GetComponent<RectTransform>();
            if (IsOverlapping(rectTransform, targetUI))
            {
                float overlapArea = CalculateOverlapArea(rectTransform, targetUI);
                if (overlapArea > maxOverlapArea)
                {
                    maxOverlapArea = overlapArea;
                    targetUIWithMaxOverlap = targetUI;
                }
            }
        }

        return targetUIWithMaxOverlap;
    }

    //�ɹ�����Ч���������������Ч�������ſ�Ƭ��Ч
    private void ApplyEffectAndAnimate(RectTransform targetUIWithMaxOverlap)
    {
        AudioManager.Instance.PlaySfx("add_dice_effect");
        int index = targetUIWithMaxOverlap.GetSiblingIndex();
        diceManager.AddEffect(index, effect);

        targetUIWithMaxOverlap.GetComponent<DiceSideInfo>().UpdateSprite();
        var sequence = DOTween.Sequence();
        sequence.Append(transform.DOMove(targetUIWithMaxOverlap.position, 0.2f));
        sequence.Append(transform.DOScale(0, 0.5f));
        sequence.AppendCallback(() =>
        {
            transform.position = originalPosition;
        });
        sequence.Append(transform.DOScale(originalScale, 0.5f));
    }

    //�������UI�Ƿ��ص�
    private bool IsOverlapping(RectTransform rect1, RectTransform rect2)
    {
        Rect r1 = GetScreenRect(rect1);
        Rect r2 = GetScreenRect(rect2);
        return r1.Overlaps(r2);
    }

    //��������UI���ص����
    private float CalculateOverlapArea(RectTransform rect1, RectTransform rect2)
    {
        Rect r1 = GetScreenRect(rect1);
        Rect r2 = GetScreenRect(rect2);

        float xOverlap = Mathf.Max(0, Mathf.Min(r1.xMax, r2.xMax) - Mathf.Max(r1.xMin, r2.xMin));
        float yOverlap = Mathf.Max(0, Mathf.Min(r1.yMax, r2.yMax) - Mathf.Max(r1.yMin, r2.yMin));

        return xOverlap * yOverlap;
    }

    //��ȡUI����Ļ�ϵ�Rect
    private Rect GetScreenRect(RectTransform rectTransform)
    {
        Vector3[] corners = new Vector3[4];
        rectTransform.GetWorldCorners(corners);
        float x = corners[0].x;
        float y = corners[0].y;
        float width = corners[2].x - corners[0].x;
        float height = corners[2].y - corners[0].y;
        return new Rect(x, y, width, height);
    }

}
