using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GridEffectCS : MonoBehaviour
{
    public GameObject NextPanel;
    public class Grids
    {
        public string Name { get; set; }
        public List<string> Effect { get; set; }
        public int N { get; set; } = 0;
        public string CurrentEffect {  get; set; }
        public bool IsBuy { get; set; }
        public int Cost { get; set; }
        public Grids(string Name, List<string> Effect,int Cost,bool IsBuy)
        {
            this.Name = Name;
            this.Effect = Effect;
            this.Cost = 0;
            
        }
        
    }
    int XianShiNumber = 3;
    //Dictionary<string,string> EffectDiscription=new Dictionary<string, string>();
    List<Grids> TempGrids = new List<Grids>();
    List<Grids> AllGrids = new List<Grids>();
    public List<Grids> BuyGrids = new List<Grids>();
    List<Image> XianShiImageList = new List<Image>();
    List<TextMeshProUGUI> XianShiTextList = new List<TextMeshProUGUI>();
    List<TextMeshProUGUI> ButtonList = new List<TextMeshProUGUI>();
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
    TextMeshProUGUI GridText1;
    TextMeshProUGUI GridText2;
    TextMeshProUGUI GridText3;
    TextMeshProUGUI GridEffectText1;
    TextMeshProUGUI GridEffectText2;
    TextMeshProUGUI GridEffectText3;
    TextMeshProUGUI ButtonText1;
    TextMeshProUGUI ButtonText2;
    TextMeshProUGUI ButtonText3;
    int ShuaXinCount=-1;
    int ShuaXinCost;
    bool isStart=true;      //TODO：给流程管理器的isStart，代表第一次初始构筑
    float total=0;
    void Start()
    {
        NativeGrids = new("Native", NativeGridsEffect,0,true);
        HolyMotherGrids = new("HolyMother", HolyMotherGridsEffect,10,false);
        PartialGrids = new("Partial", PartialGridsEffect, 10,false);
        DevotedGrids = new("Devoted", DevotedGridsEffect, 10, false);
        CoinGrids = new("Coin", CoinGridsEffect,15  , true);
        Mechanism_1Grids = new("Mechanism_1", Mechanism_1GridsEffect, 10    , false);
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
        GridImage1 = transform.Find("Grid1/Grid1Image").gameObject.GetComponent<Image>();
        GridImage2 = transform.Find("Grid2/Grid2Image").gameObject.GetComponent<Image>();
        GridImage3 = transform.Find("Grid3/Grid3Image").gameObject.GetComponent<Image>();
        GridText1 = transform.Find("Grid1/Grid1Text").gameObject.GetComponent<TextMeshProUGUI>();
        GridText2 = transform.Find("Grid2/Grid2Text").gameObject.GetComponent<TextMeshProUGUI>();
        GridText3 = transform.Find("Grid3/Grid3Text").gameObject.GetComponent<TextMeshProUGUI>();
        ButtonText1 = transform.Find("Button1/Button1Text").gameObject.GetComponent<TextMeshProUGUI>();
        ButtonText2 = transform.Find("Button2/Button2Text").gameObject.GetComponent<TextMeshProUGUI>();
        ButtonText3 = transform.Find("Button3/Button3Text").gameObject.GetComponent<TextMeshProUGUI>();
        XianShiImageList.Add(GridImage1);
        XianShiImageList.Add(GridImage2);
        XianShiImageList.Add(GridImage3);
        XianShiTextList.Add(GridText1);
        XianShiTextList.Add(GridText2);
        XianShiTextList.Add(GridText3);
        ButtonList.Add(ButtonText1);
        ButtonList.Add(ButtonText2);
        ButtonList.Add(ButtonText3);
        Create();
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
            XianShiImageList[i].sprite = Resources.Load<Sprite>("Arts/"+TempGrids[i].Name);
            
            if (!TempGrids[i].IsBuy)
            {
                int a = Random.Range(0, TempGrids[i].Effect.Count);
                TempGrids[i].CurrentEffect = TempGrids[i].Effect[a];
                ButtonList[i].text = "Buy";
            }
            else
            {
                ButtonList[i].text = "Qianghua";
            }
            XianShiTextList[i].text = TempGrids[i].CurrentEffect;
        }
        ShuaXinCount++;     
        ShuaXinCost = 3 * ShuaXinCount + 1;   //TODO:刷新调用金币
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
    GridEffectType EffectChange(string EffectTypeName) {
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
    public void Buy1()
    {
       
        GridEffectType effectType = EffectChange(TempGrids[0].CurrentEffect);
        GridType gridType = Change(TempGrids[0].Name);
        float multiplier = 0.15f * (TempGrids[0].N+1);
        total += multiplier;
        ButtonList[0].text = "Qianghua";
       
        GridBase gridBase = new GridBase(gridType, true, effectType, multiplier);

        if (!TempGrids[0].IsBuy)
        {
            GridManager.AllActiveGrids.Add(gridType, gridBase);
            GridManager.AllActiveGrids[gridType].effectType = effectType;
            //TODO:第一次购买花费 TempGrids[0].Cost
        }
        else
        {
            if (TempGrids[0].Name == "Mechanism_3")
            {
                //TODO:强化花费 5*TempGrids[1].N+5
            }
            //TODO:强化花费 2*TempGrids[0].N+4
        }
        TempGrids[0].N++;
        TempGrids[0].IsBuy = true;
    }
    public void Buy2()
    {
        
        GridEffectType effectType = EffectChange(TempGrids[1].CurrentEffect);
        GridType gridType = Change(TempGrids[1].Name);
        float multiplier = 0.15f * (TempGrids[1].N+1);
        ButtonList[1].text = "Qianghua";
        total += multiplier;
        GridBase gridBase = new GridBase(gridType, true, effectType, multiplier);

        if (!TempGrids[1].IsBuy)
        {
            GridManager.AllActiveGrids.Add(gridType, gridBase);
            GridManager.AllActiveGrids[gridType].effectType = effectType;
            //TODO:第一次购买花费 TempGrids[1].Cost
        }
        else
        {
            if(TempGrids[1].Name== "Mechanism_3")
            {
                //TODO:强化花费 5*TempGrids[1].N+5
            }
            //TODO:强化花费 2*TempGrids[1].N+4
        }
        TempGrids[1].N++;
        TempGrids[1].IsBuy = true;
    }

    public void Buy3()
    {
        
        GridEffectType effectType = EffectChange(TempGrids[2].CurrentEffect);
        GridType gridType = Change(TempGrids[2].Name);
        float multiplier = 0.15f * (TempGrids[2].N+1);
        GridBase gridBase = new GridBase(gridType, true, effectType, multiplier);
        ButtonList[2].text = "Qianghua";
        total += multiplier;
        if (!TempGrids[2].IsBuy)
        {
            GridManager.AllActiveGrids.Add(gridType, gridBase);
            GridManager.AllActiveGrids[gridType].effectType = effectType;
            //TODO:第一次购买花费 TempGrids[2].Cost
        }
        else
        {
            if (TempGrids[2].Name == "Mechanism_3")
            {
                //TODO:强化花费 5*TempGrids[1].N+5
            }
            //TODO:强化花费 2*TempGrids[2].N+4
        }
        TempGrids[2].N++;
        TempGrids[2].IsBuy = true;
    }
    public void NextState()
    {
        if (1 - total > 0)
        {
            GridBase.NativeGrid = new GridBase(GridType.Native, true, GridEffectType.None, 1 - total);
            GridManager.AllActiveGrids.Add(GridType.Native, GridBase.NativeGrid);
            GridManager.AllActiveGrids[GridType.Native].effectType = GridEffectType.None;
        }
        else
        {
            GridBase.NativeGrid = new GridBase(GridType.Native, false, GridEffectType.None, 1 - total);
        }
        this.gameObject.SetActive(false);
        NextPanel.SetActive(true);
    }
    void Update()
    {
        
    }
}
