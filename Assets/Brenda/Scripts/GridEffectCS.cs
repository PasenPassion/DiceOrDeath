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
    public GameObject NextPanel;
    public class Grids
    {
        public string Name { get; set; }
        public List<string> Effect { get; set; }
        public int N { get; set; } = 0;
        public string CurrentEffect { get; set; }
        public bool IsBuy { get; set; }
        public int Cost { get; set; }
        public Grids(string Name, List<string> Effect, int Cost, bool IsBuy)
        {
            this.Name = Name;
            this.Effect = Effect;
            this.CurrentEffect = Effect[0];
            this.Cost = 0;
            this.IsBuy = IsBuy;
        }

    }
    int XianShiNumber = 3;
    //Dictionary<string,string> EffectDiscription=new Dictionary<string, string>();
    List<Grids> TempGrids = new List<Grids>();
    List<Grids> AllGrids = new List<Grids>();
    public List<Grids> BuyGrids = new List<Grids>();
    List<Image> XianShiImageList = new List<Image>();
    List<Image> ButtonList = new List<Image>();
    List<TextMeshProUGUI> XianShiTextList = new List<TextMeshProUGUI>();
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
    Image GridImage1;
    Image GridImage2;
    Image GridImage3;
    Image BuyImg;
    Image QiangHuaImg;
    TextMeshProUGUI GridText1;
    TextMeshProUGUI GridText2;
    TextMeshProUGUI GridText3;
    TextMeshProUGUI GridEffectText1;
    TextMeshProUGUI GridEffectText2;
    TextMeshProUGUI GridEffectText3;
    public TextMeshProUGUI updateMoneyText;
    public TextMeshProUGUI buy1Text;
    public TextMeshProUGUI buy2Text;
    public TextMeshProUGUI buy3Text;
    Image button1Image;
    Image button2Image;
    Image button3Image;
    int ShuaXinCount = -1;
    int ShuaXinCost;
    float total = 0;
    void Start()
    {
        processManager = FindObjectOfType<ProcessManager>();

        NativeGrids = new("Native", NativeGridsEffect, 0, true);
        HolyMotherGrids = new("HolyMother", HolyMotherGridsEffect, 10, false);
        PartialGrids = new("Partial", PartialGridsEffect, 10, false);
        DevotedGrids = new("Devoted", DevotedGridsEffect, 10, false);
        CoinGrids = new("Coin", CoinGridsEffect, 15, false);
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
        GridImage1 = transform.Find("GridPanel1/GridImage").gameObject.GetComponent<Image>();
        GridImage2 = transform.Find("GridPanel2/GridImage").gameObject.GetComponent<Image>();
        GridImage3 = transform.Find("GridPanel3/GridImage").gameObject.GetComponent<Image>();
        button1Image = transform.Find("GridPanel1/Button/_BuyImg").gameObject.GetComponent<Image>();
        button2Image = transform.Find("GridPanel2/Button/_BuyImg").gameObject.GetComponent<Image>();
        button3Image = transform.Find("GridPanel3/Button/_BuyImg").gameObject.GetComponent<Image>();
        BuyImg = Resources.Load<Image>("Arts/Buy");
        QiangHuaImg = Resources.Load<Image>("Arts/Qianghua");
        GridText1 = transform.Find("GridPanel1/GridTypeText").gameObject.GetComponent<TextMeshProUGUI>();
        GridText2 = transform.Find("GridPanel2/GridTypeText").gameObject.GetComponent<TextMeshProUGUI>();
        GridText3 = transform.Find("GridPanel3/GridTypeText").gameObject.GetComponent<TextMeshProUGUI>();
        XianShiImageList.Add(GridImage1);
        XianShiImageList.Add(GridImage2);
        XianShiImageList.Add(GridImage3);
        XianShiTextList.Add(GridText1);
        XianShiTextList.Add(GridText2);
        XianShiTextList.Add(GridText3);
        ButtonList.Add(button1Image);
        ButtonList.Add(button2Image);
        ButtonList.Add(button3Image);
        GridBase.NativeGrid = new GridBase(GridType.Native, true, GridEffectType.None, 1);
        GridManager.AllActiveGrids.Add(GridType.Native, GridBase.NativeGrid);
        Create();
    }
    public void IdentifyNextProcess(ProcessState state)
    {
        nextProcessState = state;
    }
    public void Create()
    {
        TempGrids.Clear();
        while (TempGrids.Count < XianShiNumber)
        {
            int a = Random.Range(0, AllGrids.Count);
            if (!TempGrids.Contains(AllGrids[a]))
            {
                TempGrids.Add(AllGrids[a]);
            }
        }
        for (int i = 0; i < XianShiNumber; i++)
        {
            XianShiImageList[i].sprite = Resources.Load<Sprite>("Arts/" + TempGrids[i].Name);

            int spendMoney = TempGrids[i].Cost;
            TextMeshProUGUI showText = i == 0 ? buy1Text : i == 1 ? buy2Text : buy3Text;
            spendMoneyAndUpdateText(showText, spendMoney);

            if (!TempGrids[i].IsBuy)
            {
                int a = Random.Range(0, TempGrids[i].Effect.Count);
                TempGrids[i].CurrentEffect = TempGrids[i].Effect[a];
                ButtonList[i] = BuyImg;
            }
            else
            {
                ButtonList[i] = QiangHuaImg;
            }
            XianShiTextList[i].text = TempGrids[i].CurrentEffect;
        }
        ShuaXinCount++;
        ShuaXinCost = 3 * ShuaXinCount + 1;
        spendMoneyAndUpdateText(updateMoneyText, ShuaXinCost);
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
        ButtonList[ButtonID] = QiangHuaImg;
        if (!TempGrids[ButtonID].IsBuy)
        {
            GridType gridType = Change(TempGrids[ButtonID].Name);
            GridBase gridBase = new GridBase(gridType, true, EffectChange(TempGrids[ButtonID].CurrentEffect), 0.15f);
            total += 0.15f;
            GridManager.AllActiveGrids.Add(gridType, gridBase);
            int spendMoney = TempGrids[ButtonID].Cost;
            //Âò²»Æð
            if (!processManager.isEnoughCoins(spendMoney))
            {
                return;
            }
            processManager.ChangeCoinsNumber(-spendMoney);
            TextMeshProUGUI showText = ButtonID == 0 ? buy1Text : ButtonID == 1 ? buy2Text : buy3Text;
            spendMoneyAndUpdateText(showText, spendMoney);
        }
        else
        {
            TextMeshProUGUI showText;
            int spendMoney;
            if (TempGrids[ButtonID].Name == "Mechanism_3")
            {
                spendMoney = 5 * TempGrids[1].N + 5;
                if (!processManager.isEnoughCoins(spendMoney))
                {
                    return;
                }
                processManager.ChangeCoinsNumber(-spendMoney);
                showText = ButtonID == 0 ? buy1Text : ButtonID == 1 ? buy2Text : buy3Text;
                spendMoneyAndUpdateText(showText, spendMoney);
            }
            else
            {
                spendMoney = 2 * TempGrids[0].N + 4;
                if (!processManager.isEnoughCoins(spendMoney))
                {
                    return;
                }
                processManager.ChangeCoinsNumber(-spendMoney);
                showText = ButtonID == 0 ? buy1Text : ButtonID == 1 ? buy2Text : buy3Text;
                spendMoneyAndUpdateText(showText, spendMoney);
            }
        }
        TempGrids[ButtonID].N++;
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
