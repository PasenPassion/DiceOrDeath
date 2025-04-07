using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

public class DiceEffectCard : MonoBehaviour, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
{
    DiceConstructionSystem constructionSystem;
    ProcessManager processManager;
    DiceManager diceManager;
    Transform diceParent;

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

        originalPosition = transform.position;
        originalScale = transform.localScale;
        rectTransform = GetComponent<RectTransform>();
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
        int cost;
        if (effectType == DiceEffectType.ChangePoint)
        {
            cost = 5;
        }
        else if (effectType == DiceEffectType.Coexist)
        {
            cost = 8;
        }
        else if (effectType == DiceEffectType.Upgrade)
        {
            cost = 12;
        }
        else
            cost = 0;
        detailText.text = "cost: " + cost + '\n' + "效果:" + description;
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

    // Process the card drop, apply effects, and reset position
    private void ProcessCardDrop()
    {
        RectTransform targetUIWithMaxOverlap = GetTargetUIWithMaxOverlap();

        if (targetUIWithMaxOverlap != null)
        {
            int index = targetUIWithMaxOverlap.GetSiblingIndex();
            //先判断钱是否充足和骰子面是否还有共用的位置
            if (!processManager.isEnoughCoins(cost) || !CanCoexist(index))
            {
                transform.DOMove(originalPosition, 0.4f);
                highlightGrid.gameObject.SetActive(false);
                return;
            }
            processManager.ChangeCoinsNumber(-cost);
            //花完钱后更新刷新按钮的可交互性
            constructionSystem.SetUpdateButtonActive();

            highlightGrid.gameObject.SetActive(false);
            Debug.Log("Add " + effect + " effect to " + targetUIWithMaxOverlap.name);

            ApplyEffectAndAnimate(targetUIWithMaxOverlap);
        }
        else
        {
            //回到原位
            transform.DOMove(originalPosition, 0.4f);
        }
    }
    bool CanCoexist(int index)
    {
        if (effectType == DiceEffectType.Coexist)
        {
            int count = diceManager.DiceRoot.GetChild(index).GetComponent<DiceBase>().Points.Count;
            //最多三个点数共用
            if (count >= 3)
            {
                return false;
            }
        }
        return true;
    }
    //得到与卡片重叠面积最大的目标UI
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

    //更新骰子面的效果，播放卡片动效
    private void ApplyEffectAndAnimate(RectTransform targetUIWithMaxOverlap)
    {
        // Get the target index and add the effect
        int index = targetUIWithMaxOverlap.GetSiblingIndex();
        diceManager.AddEffect(index, effect);

        targetUIWithMaxOverlap.GetComponent<DiceSideInfo>().UpdateSprite();
        // Animate card movement and scaling
        var sequence = DOTween.Sequence();
        sequence.Append(transform.DOMove(targetUIWithMaxOverlap.position, 0.2f));
        sequence.Append(transform.DOScale(0, 0.5f));
        sequence.AppendCallback(() =>
        {
            transform.position = originalPosition;
        });
        sequence.Append(transform.DOScale(originalScale, 0.5f));
    }

    //检查两个UI是否重叠
    private bool IsOverlapping(RectTransform rect1, RectTransform rect2)
    {
        Rect r1 = GetScreenRect(rect1);
        Rect r2 = GetScreenRect(rect2);
        return r1.Overlaps(r2);
    }

    //计算两个UI的重叠面积
    private float CalculateOverlapArea(RectTransform rect1, RectTransform rect2)
    {
        Rect r1 = GetScreenRect(rect1);
        Rect r2 = GetScreenRect(rect2);

        float xOverlap = Mathf.Max(0, Mathf.Min(r1.xMax, r2.xMax) - Mathf.Max(r1.xMin, r2.xMin));
        float yOverlap = Mathf.Max(0, Mathf.Min(r1.yMax, r2.yMax) - Mathf.Max(r1.yMin, r2.yMin));

        return xOverlap * yOverlap;
    }

    //获取UI在屏幕上的Rect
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
