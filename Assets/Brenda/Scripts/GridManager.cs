using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public ProcessManager processManager;
    public static Dictionary<GridType, GridSO> AllGrids = new Dictionary<GridType, GridSO>();
    public static Dictionary<GridType, GridSO> AllActiveGrids = new();
    public static Dictionary<GridType, GameObject> NeedCreateObj = new Dictionary<GridType, GameObject>();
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
        GridType.TaiQi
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
            NeedCreateObj.Clear();
            NeedCreateObj.Add(GridType.XuTai, Resources.Load<GameObject>("Prefabs/UI/XuTai"));
            NeedCreateObj.Add(GridType.HolyMother, Resources.Load<GameObject>("Prefabs/UI/HolyMother"));
            NeedCreateObj.Add(GridType.QiQi, Resources.Load<GameObject>("Prefabs/UI/QiQi"));
            NeedCreateObj.Add(GridType.TaiYi, Resources.Load<GameObject>("Prefabs/UI/TaiYi"));
            NeedCreateObj.Add(GridType.LingShu, Resources.Load<GameObject>("Prefabs/UI/LingShu"));
            NeedCreateObj.Add(GridType.YiShu, Resources.Load<GameObject>("Prefabs/UI/YiShu"));
            NeedCreateObj.Add(GridType.YongDao, Resources.Load<GameObject>("Prefabs/UI/YongDao"));
            NeedCreateObj.Add(GridType.ChuJia, Resources.Load<GameObject>("Prefabs/UI/ChuJia"));
            NeedCreateObj.Add(GridType.TaiQi, Resources.Load<GameObject>("Prefabs/UI/TaiQi"));
            AllGrids[GridType.XuTai].Compute(1);
            AllGrids[GridType.HolyMother].Compute(1);
            AllGrids[GridType.QiQi].Compute(1);
            AllGrids[GridType.TaiYi].Compute(1);
            AllGrids[GridType.LingShu].Compute(1);
            AllGrids[GridType.YiShu].Compute(1);
            AllGrids[GridType.YongDao].Compute(1);
            AllGrids[GridType.ChuJia].Compute(1);
            AllGrids[GridType.TaiQi].Compute(1);
            if (!isXinShou)
            {
                AllGrids[GridType.XuTai].ResetValue(LanguageChange.GridNameStr[0], true, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[0], 6);
                AllGrids[GridType.HolyMother].ResetValue(LanguageChange.GridNameStr[1], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[1], 10);
                AllGrids[GridType.QiQi].ResetValue(LanguageChange.GridNameStr[2], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[2], 10);
                AllGrids[GridType.TaiYi].ResetValue(LanguageChange.GridNameStr[3], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[3], 10);
                AllGrids[GridType.LingShu].ResetValue(LanguageChange.GridNameStr[4], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[4], 10);
                AllGrids[GridType.YiShu].ResetValue(LanguageChange.GridNameStr[5], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[5], 10);
                AllGrids[GridType.YongDao].ResetValue(LanguageChange.GridNameStr[6], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[6], 10);
                AllGrids[GridType.ChuJia].ResetValue(LanguageChange.GridNameStr[7], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[7], 10);
                AllGrids[GridType.TaiQi].ResetValue(LanguageChange.GridNameStr[8], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[8], 10);
                AllActiveGrids.Add(GridType.XuTai, AllGrids[GridType.XuTai]);
            }
            else
            {
                AllGrids[GridType.XuTai].ResetValue(LanguageChange.GridNameStr[0],true, 1, 0.79f, 0, 2, LanguageChange.GridDiscriptionStr[0], 6);
                AllGrids[GridType.HolyMother].ResetValue(LanguageChange.GridNameStr[1], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[1], 10);
                AllGrids[GridType.QiQi].ResetValue(LanguageChange.GridNameStr[2], true, 1, 0.21f, 0, 2, LanguageChange.GridDiscriptionStr[2], 10);
                AllGrids[GridType.TaiYi].ResetValue(LanguageChange.GridNameStr[3], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[3], 10);
                AllGrids[GridType.LingShu].ResetValue(LanguageChange.GridNameStr[4], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[4], 10);
                AllGrids[GridType.YiShu].ResetValue(LanguageChange.GridNameStr[5], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[5], 10);
                AllGrids[GridType.YongDao].ResetValue(LanguageChange.GridNameStr[6], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[6], 10);
                AllGrids[GridType.ChuJia].ResetValue(LanguageChange.GridNameStr[7], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[7], 10);
                AllGrids[GridType.TaiQi].ResetValue(LanguageChange.GridNameStr[8], false, 1, 0.15f, 0, 2, LanguageChange.GridDiscriptionStr[8], 10);
                AllActiveGrids.Add(GridType.XuTai, AllGrids[GridType.XuTai]);
                AllActiveGrids.Add(GridType.QiQi, AllGrids[GridType.QiQi]);
            }
        }
        foreach (var so in AllActiveGrids)
        {
            so.Value.touchCount = 0;
        }
    }

    public void ResetGridsValue()
    {
        AllGrids[GridType.XuTai].ResetValue("",true, 1, 0.15f, 0, 2, "", 6);
        AllGrids[GridType.HolyMother].ResetValue("", false, 1, 0.15f, 0, 2, "", 10);
        AllGrids[GridType.QiQi].ResetValue("", false, 1, 0.15f, 0, 2, "", 10);
        AllGrids[GridType.TaiYi].ResetValue("", false, 1, 0.15f, 0, 2, "", 10);
        AllGrids[GridType.LingShu].ResetValue("", false, 1, 0.15f, 0, 2, "", 10);
        AllGrids[GridType.YiShu].ResetValue("", false, 1, 0.15f, 0, 2, "", 10);
        AllGrids[GridType.YongDao].ResetValue("", false, 1, 0.15f, 0, 2, "", 10);
        AllGrids[GridType.ChuJia].ResetValue("", false, 1, 0.15f, 0, 2, "", 10);
        AllGrids[GridType.TaiQi].ResetValue("", false, 1, 0.15f, 0, 2, "", 10);
    }
}
