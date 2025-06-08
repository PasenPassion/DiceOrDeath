using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public ProcessManager processManager;
    public static Dictionary<GridType, GridSO> AllGrids = new Dictionary<GridType, GridSO>();
    public static Dictionary<GridType, GridSO> AllActiveGrids = new();
    public static GameObject prefab;
    public static bool isXinShou;   //是否是新手流程管理器
    public static bool isXinShouFirstTime;   //是否是新手流程第一关
    public static List<GridType> havePowGrids = new()
    {
        GridType.HolyMother,
        GridType.QiQi,
        GridType.TaiYi,
        GridType.LingShu,
        GridType.YiShu,
        GridType.YongDao,
        GridType.TaiQi,
        GridType.ShenDian,
        GridType.GongJi,
        GridType.WeiZhen,
        GridType.ZuiYe
    };
    void Start()
    {
        processManager = ProcessManager.Instance;
        if (processManager.isNewGame)
        {
            AllGrids.Clear();
            AllActiveGrids.Clear();
            AllGrids.Add(GridType.XuTai, Resources.Load("GridSO/XuTai") as GridSO);
            AllGrids.Add(GridType.HolyMother, Resources.Load("GridSO/HolyMother") as GridSO);
            AllGrids.Add(GridType.QiQi, Resources.Load("GridSO/QiQi") as GridSO);
            AllGrids.Add(GridType.TaiYi, Resources.Load("GridSO/TaiYi") as GridSO);
            AllGrids.Add(GridType.LingShu, Resources.Load("GridSO/LingShu") as GridSO);
            AllGrids.Add(GridType.YiShu, Resources.Load("GridSO/YiShu") as GridSO);
            AllGrids.Add(GridType.YongDao, Resources.Load("GridSO/YongDao") as GridSO);
            AllGrids.Add(GridType.ChuJia, Resources.Load("GridSO/ChuJia") as GridSO);
            AllGrids.Add(GridType.TaiQi, Resources.Load("GridSO/TaiQi") as GridSO);
           //AllGrids.Add(GridType.ShenDian, Resources.Load("GridSO/ShenDian") as GridSO);
            //AllGrids.Add(GridType.GongJi, Resources.Load("GridSO/GongJi") as GridSO);
            //AllGrids.Add(GridType.WeiZhen, Resources.Load("GridSO/WeiZhen") as GridSO);
            //AllGrids.Add(GridType.ZuiYe, Resources.Load("GridSO/ZuiYe") as GridSO);
            AllGrids[GridType.XuTai].Compute(1);
            AllGrids[GridType.HolyMother].Compute(1);
            AllGrids[GridType.QiQi].Compute(1);
            AllGrids[GridType.TaiYi].Compute(1);
            AllGrids[GridType.LingShu].Compute(1);
            AllGrids[GridType.YiShu].Compute(1);
            AllGrids[GridType.YongDao].Compute(1);
            AllGrids[GridType.ChuJia].Compute(1);
            AllGrids[GridType.TaiQi].Compute(1);
           // AllGrids[GridType.ShenDian].Compute(1);
            //AllGrids[GridType.GongJi].Compute(1);
            //AllGrids[GridType.WeiZhen].Compute(1);
            //AllGrids[GridType.ZuiYe].Compute(1);
            AllGrids[GridType.HolyMother].ResetValue(LanguageChange.GridNameStr[1], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[1]);
            AllGrids[GridType.TaiYi].ResetValue(LanguageChange.GridNameStr[3], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[3]);
            AllGrids[GridType.LingShu].ResetValue(LanguageChange.GridNameStr[4], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[4]);
            AllGrids[GridType.YiShu].ResetValue(LanguageChange.GridNameStr[5], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[5]);
            AllGrids[GridType.YongDao].ResetValue(LanguageChange.GridNameStr[6], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[6]);
            AllGrids[GridType.ChuJia].ResetValue(LanguageChange.GridNameStr[7], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[7]);
            AllGrids[GridType.TaiQi].ResetValue(LanguageChange.GridNameStr[8], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[8]);
            //AllGrids[GridType.ShenDian].ResetValue(LanguageChange.GridNameStr[9], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[9]);
            //AllGrids[GridType.GongJi].ResetValue(LanguageChange.GridNameStr[10], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[10]);
           // AllGrids[GridType.WeiZhen].ResetValue(LanguageChange.GridNameStr[11], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[11]);
            //AllGrids[GridType.ZuiYe].ResetValue(LanguageChange.GridNameStr[12], false, 1, 0f, 0, 2, LanguageChange.GridDiscriptionStr[12]);
            if (!isXinShou)
            {
                AllGrids[GridType.XuTai].ResetValue(LanguageChange.GridNameStr[0], true, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[0]);
                AllGrids[GridType.QiQi].ResetValue(LanguageChange.GridNameStr[2], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[2]);
                AllGrids[GridType.XuTai].ComputeCost();
                AllActiveGrids.Add(GridType.XuTai, AllGrids[GridType.XuTai]);
            }
            else
            {
                AllGrids[GridType.XuTai].ResetValue(LanguageChange.GridNameStr[0],true, 1, 0.79f, 0, 2, LanguageChange.GridDiscriptionStr[0]);
                AllGrids[GridType.QiQi].ResetValue(LanguageChange.GridNameStr[2], true, 1, 0.21f, 0, 2, LanguageChange.GridDiscriptionStr[2]);
                AllGrids[GridType.XuTai].ComputeCost();
                AllGrids[GridType.QiQi].ComputeCost();
                AllActiveGrids.Add(GridType.XuTai, AllGrids[GridType.XuTai]);
                AllActiveGrids.Add(GridType.QiQi, AllGrids[GridType.QiQi]);
            }
            prefab = Resources.Load("Prefabs/UI/GridPanel") as GameObject;
        }
        foreach (var so in AllActiveGrids)
        {
            so.Value.touchCount = 0;
        }
    }

    public void ResetGridsValue()
    {
        AllGrids[GridType.XuTai].ResetValue("",true, 1, 0.15f, 0, 2, "");
        AllGrids[GridType.HolyMother].ResetValue("", false, 1, 0.15f, 0, 2, "");
        AllGrids[GridType.QiQi].ResetValue("", false, 1, 0.15f, 0, 2, "");
        AllGrids[GridType.TaiYi].ResetValue("", false, 1, 0.15f, 0, 2, "");
        AllGrids[GridType.LingShu].ResetValue("", false, 1, 0.15f, 0, 2, "");
        AllGrids[GridType.YiShu].ResetValue("", false, 1, 0.15f, 0, 2, "");
        AllGrids[GridType.YongDao].ResetValue("", false, 1, 0.15f, 0, 2, "");
        AllGrids[GridType.ChuJia].ResetValue("", false, 1, 0.15f, 0, 2, "");
        AllGrids[GridType.TaiQi].ResetValue("", false, 1, 0.15f, 0, 2, "");
        //AllGrids[GridType.ShenDian].ResetValue("", false, 1, 0.15f, 0, 2, "");
        //AllGrids[GridType.GongJi].ResetValue("", false, 1, 0.15f, 0, 2, "");
        //AllGrids[GridType.WeiZhen].ResetValue("", false, 1, 0.15f, 0, 2, "");
        //AllGrids[GridType.ZuiYe].ResetValue("", false, 1, 0f, 0, 2, "");
    }
}
