using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum DiceEffectType
{
    ChangePoint,
    Coexist,
    Upgrade
}
public enum DiceEffect
{
    NoMaterial,
    NoSeal,
    ChangePoint1,
    ChangePoint2,
    ChangePoint3,
    ChangePoint4,
    Coexist1,
    Coexist2,
    Coexist3,
    Coexist4,
    ScoreMultiply2,
    PointAdd2,
    GridAdd40,
    CoinAdd2,
    NextMultiply3
}
#region 不同类型的骰子效果
public enum ChangePointType
{
    ChangePoint1,
    ChangePoint2,
    ChangePoint3,
    ChangePoint4,
}
public enum CoexistType
{
    Coexist1,
    Coexist2,
    Coexist3,
    Coexist4,
}
public enum UpgradeType
{
    ScoreMultiply2,
    PointAdd2,
    GridAdd40,
    CoinAdd2,
    NextMultiply3
}

#endregion
public class DiceConstructionSystem : MonoBehaviour
{
    ProcessManager processManager;
    DiceManager diceManager;

    public GameObject diceDetailPanel;
    public GameObject effectPanel;
    public GameObject rightUI;
    public float detailPanelExitX = -10f;
    public float detailPanelEnterX = -2f;
    public float rightUIExitX = -10f;
    public float rightUIEnterX = -2f;
    public Transform diceParent;
    public Transform effectParent;
    public TextMeshProUGUI updateMoneyText;
    public Button updateButton;

    public List<Sprite> effectSprite;
    [Tooltip("第一个升级效果的索引")]
    int firstUpgradeIndex = 10;
    List<int> changePointIndexList = new List<int>() { 2, 3, 4, 5 };
    List<int> coexistIndexList = new List<int>() { 6, 7, 8, 9 };
    List<int> upgradeIndexList = new List<int>() { 10, 11, 12, 13, 14 };

    static Dictionary<DiceEffect, string> effectDescription = new Dictionary<DiceEffect, string>();
    List<DiceEffectCard> randomEffectTypeList = new();
    int updateTimes = 1;
    ProcessState nextProcessState;
    void Start()
    {
        processManager = ProcessManager.Instance;
        diceManager = FindObjectOfType<DiceManager>();
        foreach (Transform child in effectParent)
        {
            DiceEffectCard effectCard = child.GetComponent<DiceEffectCard>();
            if (effectCard != null)
            {
                randomEffectTypeList.Add(effectCard);
                effectCard.SetOriginalData();
            }
        }

        LoadEffectCardText();

        diceDetailPanel.SetActive(false);
        effectPanel.SetActive(false);
    }
    void LoadEffectCardText()
    {
        if (effectDescription.Count == 0)
        {
            //读取效果描述文本，存入字典
            string[] effectCardData = LanguageChange.effectCardDescription.text.Split('\n');
            foreach (string line in effectCardData)
            {
                string[] effectInfo = line.Split('|');
                if (effectInfo.Length == 2)
                {
                    DiceEffect effect = (DiceEffect)System.Enum.Parse(typeof(DiceEffect), effectInfo[0]);
                    string description = effectInfo[1];
                    effectDescription.Add(effect, description);
                }
            }
        }
    }
    public void IdentifyNextProcess(ProcessState state)
    {
        effectPanel.SetActive(true);
        effectPanel.transform.localScale = Vector3.zero;
        var sequence = DOTween.Sequence();
        ShowDiceDetailPanel(sequence);
        sequence.Append(effectPanel.transform.DOScale(1, 0.2f));

        GetRandomEffect();
        //设置刷新按钮可交互性
        SetUpdateButtonActive();

        nextProcessState = state;
    }
    public void ShowDiceDetailPanel(Sequence sequence)
    {
        AudioManager.Instance.PlaySfx("window_appear");
        diceDetailPanel.SetActive(true);

        // 获取 RectTransform 组件
        RectTransform detailPanelRectTransform = diceDetailPanel.GetComponent<RectTransform>();
        RectTransform rightUIRectTransform = rightUI.GetComponent<RectTransform>();
        // 初始位置（使用 anchoredPosition）
        detailPanelRectTransform.anchoredPosition = new Vector2(detailPanelExitX, detailPanelRectTransform.anchoredPosition.y);
        // 移动到目标位置（X 轴）
        sequence.Append(detailPanelRectTransform.DOAnchorPosX(detailPanelEnterX, 0.3f));
        sequence.Join(rightUIRectTransform.DOAnchorPosX(rightUIExitX, 0.3f));
        //Vector3 pos = diceDetailPanel.transform.position;
        //pos.x = detailPanelExitX;
        //diceDetailPanel.transform.position = pos;
        //sequence.Append(diceDetailPanel.transform.DOMoveX(detailPanelEnterX, 0.3f));
    }
    public void ExitDiceDetailPanel(Sequence sequence)
    {
        // 获取 RectTransform 组件
        RectTransform detailPanelRectTransform = diceDetailPanel.GetComponent<RectTransform>();
        RectTransform rightUIRectTransform = rightUI.GetComponent<RectTransform>();
        // 移动到目标位置（X 轴）
        sequence.Append(detailPanelRectTransform.DOAnchorPosX(detailPanelExitX, 0.3f));
        sequence.Join(rightUIRectTransform.DOAnchorPosX(rightUIEnterX, 0.3f));
        //sequence.Append(diceDetailPanel.transform.DOMoveX(detailPanelExitX, 0.3f));
        sequence.AppendCallback(() =>
        {
            diceDetailPanel.SetActive(false);
            detailPanelRectTransform.anchoredPosition = new Vector2(detailPanelEnterX, detailPanelRectTransform.anchoredPosition.y);

            //Vector3 pos = diceDetailPanel.transform.position;
            //pos.x = detailPanelEnterX;
            //diceDetailPanel.transform.position = pos;
        });
    }
    public void UpdateEffect()
    {
        AudioManager.Instance.PlaySfx("update");

        int spendMoney = updateTimes + 1;
        //先看钱够不够
        if (!processManager.isEnoughCoins(spendMoney))
        {
            return;
        }
        processManager.ChangeCoinsNumber(-spendMoney);
        updateTimes++;

        SetUpdateButtonActive();

        GetRandomEffect();

    }
    //设置刷新按钮的可交互性和显示新的花费
    public void SetUpdateButtonActive()
    {
        //下次刷新需要花费的钱
        int spendMoney = updateTimes + 1;
        string moneyStr = spendMoney.ToString();
        string moneytext = "<sprite=10>";
        foreach (char c in moneyStr)
        {
            moneytext = moneytext + "<sprite=" + c + ">";
        }
        updateMoneyText.text = moneytext;
        //设置刷新按钮可交互性
        if (!processManager.isEnoughCoins(spendMoney))
        {
            updateButton.interactable = false;
        }

    }
    void GetRandomEffect()
    {
        List<int> temp = new List<int>();
        for (int i = 0; i < System.Enum.GetValues(typeof(DiceEffect)).Length; i++)
        {
            temp.Add(i);
        }

        for (int i = 0; i < 3; i++)
        {
            //从2开始，前两个是无效果
            int effectIndex = temp[Random.Range(2, temp.Count)];
            if (effectIndex < firstUpgradeIndex)
                effectParent.GetChild(i).GetComponent<Image>().sprite = effectSprite[effectIndex - 2];
            else
                effectParent.GetChild(i).GetComponent<Image>().sprite = effectSprite[firstUpgradeIndex - 2];//所有升级效果共享一个图标

            DiceEffect effect = (DiceEffect)effectIndex;
            //设置效果卡片属性
            randomEffectTypeList[i].effect = effect;
            if (changePointIndexList.Contains(effectIndex))
            {
                randomEffectTypeList[i].effectType = DiceEffectType.ChangePoint;
                if (effect != DiceEffect.ChangePoint4)
                    randomEffectTypeList[i].cost = 7;
                else
                    randomEffectTypeList[i].cost = 10;
            }
            else if (coexistIndexList.Contains(effectIndex))
            {
                randomEffectTypeList[i].effectType = DiceEffectType.Coexist;
                if (effect != DiceEffect.Coexist4)
                    randomEffectTypeList[i].cost = 9;
                else
                    randomEffectTypeList[i].cost = 12;
            }
            else if (upgradeIndexList.Contains(effectIndex))
            {
                randomEffectTypeList[i].effectType = DiceEffectType.Upgrade;
                randomEffectTypeList[i].cost = 10;
            }
            randomEffectTypeList[i].description = effectDescription[effect];

            temp.Remove(effectIndex);

        }
    }
    public void closePanel()
    {
        AudioManager.Instance.PlaySfx("click");
        var sequence = DOTween.Sequence();
        sequence.Append(effectPanel.transform.DOScale(0, 0.2f));
        ExitDiceDetailPanel(sequence);
        sequence.OnComplete(() =>
        {
            effectPanel.SetActive(false);
            processManager.changeState(nextProcessState, ProcessState.GenerateMap);

        });
    }
}
