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

    int XianShiNumber = 3;
    //Dictionary<string,string> EffectDiscription=new Dictionary<string, string>();
    List<GridBase> TempGrids = new List<GridBase>();
    public static List<GridBase> AllGrids = new List<GridBase>();
    [Header("地块图片")]
    public List<Image> GridImageList = new List<Image>();
    [Header("按钮的切换图片（初始为购买")]
    public List<Image> ButtonImageList = new List<Image>();
    [Header("地块效果名")]
    public List<TextMeshProUGUI> GridTypeTextList = new List<TextMeshProUGUI>();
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
        if (processManager.currentLevel == 1)
        {
            GridBase.NativeGrid = new(GridType.Native, true, GridEffectType.None, 0f, NativeGridsEffect, 6, 1);
            GridBase.HolyMotherGrid = new(GridType.HolyMother, false, GridEffectType.None, 0.15f, HolyMotherGridsEffect, 10, 2);
            GridBase.PartialGrid = new(GridType.Partial, false, GridEffectType.None, 0.15f, PartialGridsEffect, 10, 3);
            GridBase.DevotedGrid = new(GridType.Devoted, false, GridEffectType.None, 0.15f, DevotedGridsEffect, 10, 4);
            GridBase.CoinGrid = new(GridType.Coin, false, GridEffectType.None, 0.15f, CoinGridsEffect, 15, 5);
            GridBase.Mechanism1Grid = new(GridType.Mechanism_1, false, GridEffectType.None, 0.15f, Mechanism_1GridsEffect, 10, 6);
            GridBase.Mechanism2Grid = new(GridType.Mechanism_2, false, GridEffectType.None, 0.15f, Mechanism_2GridsEffect, 10, 7);
            GridBase.Mechanism3Grid = new(GridType.Mechanism_3, false, GridEffectType.None, 0.15f, Mechanism_3GridsEffect, 10, 8);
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
        while (TempGrids.Count < XianShiNumber)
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
            spendMoneyAndUpdateText(GridMoneyCostTextList[i], TempGrids[i].Cost);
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
            GridTypeTextList[i].text = TempGrids[i].CurrentEffect;
        }
        ShuaXinCount++;
        spendMoneyAndUpdateText(ShuaXinMoneyCostText, 2 * ShuaXinCount + 4);
    }

    GridEffectType EffectChange(string EffectTypeName)
    {
        GridEffectType gridEffectType = new GridEffectType();
        switch (EffectTypeName)
        {

            case "PartialOddAdd":
                gridEffectType = GridEffectType.PartialOddAdd;
                return gridEffectType;
            case "PartialEvenAdd":
                gridEffectType = GridEffectType.PartialEvenAdd;
                return gridEffectType;
            case "Devoted_1Add":
                gridEffectType = GridEffectType.Devoted_1Add;
                return gridEffectType;
            case "Devoted_2Add":
                gridEffectType = GridEffectType.Devoted_2Add;
                return gridEffectType;
            default:
                gridEffectType = GridEffectType.None;
                return gridEffectType;
        }
    }
    void Buy(int ButtonID)
    {
        if (!TempGrids[ButtonID].isActivated)
        {
            if (!processManager.isEnoughCoins(TempGrids[ButtonID].Cost))
            {
                return;
            }
            processManager.ChangeCoinsNumber(-TempGrids[ButtonID].Cost);
            OtherTotal += 0.15f;
            BuyGridList.Add(TempGrids[ButtonID]);
            GridManager.AllActiveGrids.Add(TempGrids[ButtonID].gridType, TempGrids[ButtonID]);
            if (TempGrids[ButtonID].gridType.ToString() == "Mechanism_3")
            {
                TempGrids[ButtonID].Cost = 5 * TempGrids[ButtonID].N + 5;
            }
            else
            {
                TempGrids[ButtonID].Cost = 2 * TempGrids[ButtonID].N + 4;
            }
            spendMoneyAndUpdateText(GridMoneyCostTextList[ButtonID], TempGrids[ButtonID].Cost);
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
            Debug.Log("name: " + TempGrids[ButtonID].gridType.ToString() + "n: " + TempGrids[ButtonID].N + "cost: " + TempGrids[ButtonID].Cost);
            spendMoneyAndUpdateText(GridMoneyCostTextList[ButtonID], TempGrids[ButtonID].Cost);
        }
        TempGrids[ButtonID].N++;
        ButtonImageList[ButtonID].sprite = QiangHuaImg;
        TempGrids[ButtonID].isActivated = true;
    }
    void spendMoneyAndUpdateText(TextMeshProUGUI text, int cost)
    {
        string moneyStr = cost.ToString();
        string moneytext = "<sprite=10>";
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
        foreach (var grids in GridManager.AllActiveGrids)
        {
            OtherTotal += grids.Value.probability;
        }
        if (OtherTotal <= 1)
        {
            GridBase.NativeGrid.probability = 1 - OtherTotal;
        }
        else
        {
            GridManager.AllActiveGrids.Remove(GridType.Native);
            float assign = (OtherTotal - 1) / GridManager.AllActiveGrids.Count;
            foreach (var grids in GridManager.AllActiveGrids)
            {
                grids.Value.probability = assign;
            }
            GridManager.AllActiveGrids.Add(GridType.Native, GridBase.NativeGrid);
            GridBase.NativeGrid.probability = 0;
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
