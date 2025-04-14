using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GridEffectCS : MonoBehaviour
{
    public ProcessManager processManager;
    ProcessState nextProcessState;
    //Dictionary<string,string> EffectDiscription=new Dictionary<string, string>();
    List<GridBase> TempGrids = new List<GridBase>();
    public static List<GridBase> AllGrids = new List<GridBase>();
    [Header("地块图片")]
    public List<Image> GridImageList = new List<Image>();
    [Header("按钮的切换图片（初始为购买")]
    public List<Image> ButtonImageList = new List<Image>();
    [Header("地块效果名")]
    public List<TextMeshProUGUI> GridEffectTextList = new List<TextMeshProUGUI>();
    [Header("地块名")]
    public List<TextMeshProUGUI> GridNameTextList = new List<TextMeshProUGUI>();
    [Header("地块等级")]
    public List<TextMeshProUGUI> GridLevelTextList = new List<TextMeshProUGUI>();
    [Header("地块激活强化金币Text")]
    public List<TextMeshProUGUI> GridMoneyCostTextList = new List<TextMeshProUGUI>();
    List<string> NativeGridsEffect = new List<string>() { "NativeGridsEffect" };
    List<string> HolyMotherGridsEffect = new List<string>() { "HolyMotherGridsEffect" };
    List<string> PartialGridsEffect = new List<string>() { "PartialOddAdd", "PartialEvenAdd" };
    List<string> DevotedGridsEffect = new List<string>() { "Devoted_1Add", "Devoted_2Add" };
    List<string> CoinGridsEffect = new List<string>() { "CoinGridsEffect" };
    List<string> Mechanism_1GridsEffect = new List<string>() { "Mechanism_1GridsEffect" };
    List<string> Mechanism_2GridsEffect = new List<string>() { "Mechanism_2GridsEffect" };
    List<string> Mechanism_3GridsEffect = new List<string>() { "Mechanism_3GridsEffect" };
    List<GridBase> BuyGridList = new List<GridBase>();
    [Header("购买图片")]
    public Sprite BuyImg;
    [Header("强化图片")]
    public Sprite QiangHuaImg;
    [Header("刷新金币Text")]
    public TextMeshProUGUI ShuaXinMoneyCostText;
    bool isFirst = true;
    int ShuaXinCount = 0;
    float OtherTotal = 0;
    void Start()
    {
        processManager = ProcessManager.Instance;
        if (processManager.isNewGame)
        {
            GridBase.NativeGrid = new(GridType.Native, "普通", true, GridEffectType.None, 0f, NativeGridsEffect, 6, 1);
            GridBase.HolyMotherGrid = new(GridType.HolyMother, "圣母", false, GridEffectType.None, 0.15f, HolyMotherGridsEffect, 10, 2);
            GridBase.PartialGrid = new(GridType.Partial, "偏心", false, GridEffectType.None, 0.15f, PartialGridsEffect, 10, 3);
            GridBase.DevotedGrid = new(GridType.Devoted, "专注", false, GridEffectType.None, 0.15f, DevotedGridsEffect, 10, 4);
            GridBase.CoinGrid = new(GridType.Coin, "金币", false, GridEffectType.None, 0.15f, CoinGridsEffect, 15, 5);
            GridBase.Mechanism1Grid = new(GridType.Mechanism_1, "机制1", false, GridEffectType.None, 0.15f, Mechanism_1GridsEffect, 10, 6);
            GridBase.Mechanism2Grid = new(GridType.Mechanism_2, "机制2", false, GridEffectType.None, 0.15f, Mechanism_2GridsEffect, 10, 7);
            GridBase.Mechanism3Grid = new(GridType.Mechanism_3, "机制3", false, GridEffectType.None, 0.15f, Mechanism_3GridsEffect, 10, 8);
            AllGrids.Add(GridBase.NativeGrid);
            AllGrids.Add(GridBase.HolyMotherGrid);
            AllGrids.Add(GridBase.PartialGrid);
            AllGrids.Add(GridBase.DevotedGrid);
            AllGrids.Add(GridBase.CoinGrid);
            AllGrids.Add(GridBase.Mechanism1Grid);
            AllGrids.Add(GridBase.Mechanism2Grid);
            AllGrids.Add(GridBase.Mechanism3Grid);
            if (!GridManager.AllActiveGrids.ContainsKey(GridType.Native))
                GridManager.AllActiveGrids.Add(GridType.Native, GridBase.NativeGrid);

        }

        Create();
        isFirst = false;
    }
    public void IdentifyNextProcess(ProcessState state)
    {
        nextProcessState = state;
    }
    public void Create()
    {
        if (!isFirst)
        {
            if (!processManager.isEnoughCoins(2 * ShuaXinCount + 4))
            {
                return;
            }
            processManager.ChangeCoinsNumber(-(2 * ShuaXinCount + 4));
        }
        TempGrids.Clear();
        while (TempGrids.Count < GridImageList.Count)
        {
            int a = Random.Range(0, AllGrids.Count);
            if (!TempGrids.Contains(AllGrids[a]))
            {
                TempGrids.Add(AllGrids[a]);
            }
        }
        for (int i = 0; i < GridImageList.Count; i++)
        {
            GridImageList[i].sprite = Resources.Load<Sprite>("Arts/" + TempGrids[i].gridType.ToString());
            spendMoneyAndUpdateText(GridMoneyCostTextList[i], TempGrids[i].Cost, true);
            if (!TempGrids[i].isActivated)
            {
                int a = Random.Range(0, TempGrids[i].Effect.Count);
                TempGrids[i].CurrentEffect = TempGrids[i].Effect[a];
                ButtonImageList[i].sprite = BuyImg;
            }
            else
            {
                ButtonImageList[i].sprite = QiangHuaImg;
            }
            GridEffectTextList[i].text = TempGrids[i].CurrentEffect;
            GridNameTextList[i].text = TempGrids[i].Name;
            spendMoneyAndUpdateText(GridLevelTextList[i], TempGrids[i].level, false);
        }
        ShuaXinCount++;
        spendMoneyAndUpdateText(ShuaXinMoneyCostText, 2 * ShuaXinCount + 4, true);
    }

    void Buy(int ButtonID)
    {
        if (GridManager.AllActiveGrids.Count >= 5)
        {
            return;
        }
        if (!TempGrids[ButtonID].isActivated)
        {
            if (!processManager.isEnoughCoins(TempGrids[ButtonID].Cost))
            {
                return;
            }
            processManager.ChangeCoinsNumber(-TempGrids[ButtonID].Cost);
            OtherTotal += 0.15f;
            if (TempGrids[ButtonID].gridType == GridType.Devoted || TempGrids[ButtonID].gridType == GridType.Partial)
            {
                TempGrids[ButtonID].effectType = Change(TempGrids[ButtonID].CurrentEffect);
            }
            BuyGridList.Add(TempGrids[ButtonID]);
            GridManager.AllActiveGrids.Add(TempGrids[ButtonID].gridType, TempGrids[ButtonID]);
            TempGrids[ButtonID].N++;
            if (TempGrids[ButtonID].gridType.ToString() == "Mechanism_3")
            {
                TempGrids[ButtonID].Cost = 5 * TempGrids[ButtonID].N + 5;
            }
            else
            {
                TempGrids[ButtonID].Cost = 2 * TempGrids[ButtonID].N + 4;
            }
            ButtonImageList[ButtonID].sprite = QiangHuaImg;
            spendMoneyAndUpdateText(GridMoneyCostTextList[ButtonID], TempGrids[ButtonID].Cost, true);
            TempGrids[ButtonID].isActivated = true;
        }
        else
        {
            if (TempGrids[ButtonID].gridType.ToString() == "Mechanism_3")
            {
                if (!processManager.isEnoughCoins(TempGrids[ButtonID].Cost))
                {
                    return;
                }
                processManager.ChangeCoinsNumber(-TempGrids[ButtonID].Cost);
                TempGrids[ButtonID].Cost = 5 * TempGrids[ButtonID].N + 5;
            }
            else
            {
                if (!processManager.isEnoughCoins(TempGrids[ButtonID].Cost))
                {
                    return;
                }
                processManager.ChangeCoinsNumber(-TempGrids[ButtonID].Cost);
                TempGrids[ButtonID].Cost = 2 * TempGrids[ButtonID].N + 4;

            }
            TempGrids[ButtonID].level++;
            spendMoneyAndUpdateText(GridLevelTextList[ButtonID], TempGrids[ButtonID].level, false);
            //Debug.Log("name: " + TempGrids[ButtonID].gridType.ToString() + "n: " + TempGrids[ButtonID].N + "level: " + TempGrids[ButtonID].level);
            TempGrids[ButtonID].N++;
            spendMoneyAndUpdateText(GridMoneyCostTextList[ButtonID], TempGrids[ButtonID].Cost, true);
        }
    }
    GridEffectType Change(string effectName)
    {
        switch (effectName)
        {
            case "PartialOddAdd":
                GridEffectType effectType1 = GridEffectType.PartialOddAdd;
                return effectType1;
            case "PartialEvenAdd":
                GridEffectType effectType2 = GridEffectType.PartialEvenAdd;
                return effectType2;
            case "Devoted_1Add":
                GridEffectType effectType3 = GridEffectType.Devoted_1Add;
                return effectType3;
            case "Devoted_2Add":
                GridEffectType effectType4 = GridEffectType.Devoted_2Add;
                return effectType4;
            default:
                return GridEffectType.None;
        }
    }
    void spendMoneyAndUpdateText(TextMeshProUGUI text, int cost, bool isMoney)
    {
        string moneyStr = cost.ToString();
        string moneytext = "";
        if (isMoney)
        {
            moneytext = "<sprite=10>";
        }
        foreach (char c in moneyStr)
        {
            moneytext = moneytext + "<sprite=" + c + ">";
        }
        text.text = moneytext;
    }
    public void Buy1()
    {
        Buy(0);
    }
    public void Buy2()
    {
        Buy(1);
    }

    public void Buy3()
    {
        Buy(2);
    }
    void Check()
    {
        OtherTotal = 0;
        foreach (var grids in GridManager.AllActiveGrids)
        {
            if (grids.Key != GridType.Native)
            {
                OtherTotal += grids.Value.probability;
            }
        }
        if (OtherTotal <= 1)
        {
            GridBase.NativeGrid.probability = 1 - OtherTotal;
        }
        else
        {
            float exceed = OtherTotal - 1;
            GridBase.NativeGrid.probability = 0;

            var previousGrids = GridManager.AllActiveGrids
                .Where(pair => !BuyGridList.Contains(pair.Value))
                .ToList();

            // 求出这些地块原始概率的总和
            float prevTotalProb = previousGrids.Sum(pair => pair.Value.probability);

            // 按比重分摊超出的部分
            foreach (var pair in previousGrids)
            {
                float originalProb = pair.Value.probability;
                float reduction = exceed * (originalProb / prevTotalProb);
                pair.Value.probability = Mathf.Max(0f, originalProb - reduction);
            }
        }
        // 新添加的地块保持原概率
        foreach (var pair in GridManager.AllActiveGrids)
        {
            //if (BuyGridList.Contains(pair.Value)) continue;
            Debug.Log($"Grid: {pair.Key}, Final Probability: {pair.Value.probability}");
        }

    }

    public void NextState()
    {
        Check();
        AudioManager.Instance.PlaySfx("click");
        gameObject.SetActive(false);
        processManager.changeState(nextProcessState, ProcessState.None);
    }
}
