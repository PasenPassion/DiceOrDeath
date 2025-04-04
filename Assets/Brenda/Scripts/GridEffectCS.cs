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
    public class Grids
    {
        public string Name { get; set; }
        public List<string> Effect { get; set; }
        public int N { get; set; } = 2;
        public string CurrentEffect { get; set; }
        public bool IsBuy { get; set; }
        public int Cost { get; set; }
        public Grids(string Name, List<string> Effect,int Cost, bool IsBuy)
        {
            this.Name = Name;
            this.Effect = Effect;
            this.CurrentEffect = Effect[0];
            this.Cost = Cost;
            this.IsBuy = IsBuy;
        }
    }
    int XianShiNumber = 3;
    //Dictionary<string,string> EffectDiscription=new Dictionary<string, string>();
    List<Grids> TempGrids = new List<Grids>();
    List<Grids> AllGrids = new List<Grids>();
    public List<Grids> BuyGrids = new List<Grids>();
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
    Grids NativeGrids;
    Grids HolyMotherGrids;
    Grids PartialGrids;
    Grids DevotedGrids;
    Grids CoinGrids;
    Grids Mechanism_1Grids;
    Grids Mechanism_2Grids;
    Grids Mechanism_3Grids;
    [Header("购买图片")]
    public Sprite BuyImg;
    [Header("强化图片")]
    public Sprite QiangHuaImg;
    [Header("刷新金币Text")]
    public TextMeshProUGUI ShuaXinMoneyCostText;
    bool isFirst=true;
    int ShuaXinCount = 0;
    float total = 0;
    void Start()
    {
        processManager = FindObjectOfType<ProcessManager>();

        NativeGrids = new("Native", NativeGridsEffect, 6, true);
        HolyMotherGrids = new("HolyMother", HolyMotherGridsEffect, 10, false);
        PartialGrids = new("Partial", PartialGridsEffect, 10, false);
        DevotedGrids = new("Devoted", DevotedGridsEffect, 10, false);
        CoinGrids = new("Coin", CoinGridsEffect,15, false);
        Mechanism_1Grids = new("Mechanism_1", Mechanism_1GridsEffect, 10, false);
        Mechanism_2Grids = new("Mechanism_2", Mechanism_2GridsEffect, 10, false);
        Mechanism_3Grids = new("Mechanism_3", Mechanism_3GridsEffect, 10, false);
        AllGrids.Add(NativeGrids);
        AllGrids.Add(HolyMotherGrids);
        AllGrids.Add(PartialGrids);
        AllGrids.Add(DevotedGrids);
        AllGrids.Add(CoinGrids);
        AllGrids.Add(Mechanism_1Grids);
        AllGrids.Add(Mechanism_2Grids);
        AllGrids.Add(Mechanism_3Grids);
       
        GridBase.NativeGrid = new GridBase(GridType.Native, true, GridEffectType.None, 1);
        GridManager.AllActiveGrids.Add(GridType.Native, GridBase.NativeGrid);
        Create();
        isFirst=false;
    }
    public void IdentifyNextProcess(ProcessState state)
    {
        nextProcessState = state;
    }
    public void Create()
    {
        if (!isFirst) {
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
            GridImageList[i].sprite = Resources.Load<Sprite>("Arts/" + TempGrids[i].Name);
            spendMoneyAndUpdateText(GridMoneyCostTextList[i], TempGrids[i].Cost);
            if (!TempGrids[i].IsBuy)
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
        Debug.Log("shuaxin: " + 2 * ShuaXinCount + 4);
    }
    GridType Change(string GridTypeName)
    {
        GridType gridType = new GridType();
        switch (GridTypeName)
        {
            case "Native":
                gridType = GridType.Native;
                return gridType;
            case "HolyMother":
                gridType = GridType.HolyMother;
                return gridType;
            case "Partial":
                gridType = GridType.Partial;
                return gridType;
            case "Devoted":
                gridType = GridType.Devoted;
                return gridType;
            case "Coin":
                gridType = GridType.Coin;
                return gridType;
            case "Mechanism_1":
                gridType = GridType.Mechanism_1;
                return gridType;
            case "Mechanism_2":
                gridType = GridType.Mechanism_2;
                return gridType;
            case "Mechanism_3":
                gridType = GridType.Mechanism_3;
                return gridType;
        }
        return gridType;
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
        if (!TempGrids[ButtonID].IsBuy)
        {
            if (!processManager.isEnoughCoins(TempGrids[ButtonID].Cost))
            {
                return;
            }
            processManager.ChangeCoinsNumber(-TempGrids[ButtonID].Cost);
            GridType gridType = Change(TempGrids[ButtonID].Name);
            GridBase gridBase = new GridBase(gridType, true, EffectChange(TempGrids[ButtonID].CurrentEffect), 0.15f);
            total += 0.15f;
            GridManager.AllActiveGrids.Add(gridType, gridBase);
            TempGrids[ButtonID].N++;
            if (TempGrids[ButtonID].Name == "Mechanism_3")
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
            TempGrids[ButtonID].N++;
            if (TempGrids[ButtonID].Name == "Mechanism_3")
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
            Debug.Log("name: " + TempGrids[ButtonID].Name + "n: " + TempGrids[ButtonID].N + "cost: " + TempGrids[ButtonID].Cost);
            spendMoneyAndUpdateText(GridMoneyCostTextList[ButtonID], TempGrids[ButtonID].Cost);
        }
        ButtonImageList[ButtonID].sprite = QiangHuaImg;
        TempGrids[ButtonID].IsBuy = true;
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
    public void NextState()
    {
        GridBase.NativeGrid.probability = Mathf.Max(1 - total, 0);
        AudioManager.Instance.PlaySfx("click");
        gameObject.SetActive(false);
        processManager.changeState(nextProcessState, ProcessState.GenerateMap);
    }
}
