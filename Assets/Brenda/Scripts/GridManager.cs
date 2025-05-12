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
            AllGrids.Add(GridType.XueMeng, Resources.Load("GridSO/XueMeng") as GridSO);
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
            NeedCreateObj.Add(GridType.XueMeng, Resources.Load<GameObject>("Prefabs/UI/XueMeng"));
            NeedCreateObj.Add(GridType.TaiYi, Resources.Load<GameObject>("Prefabs/UI/TaiYi"));
            NeedCreateObj.Add(GridType.LingShu, Resources.Load<GameObject>("Prefabs/UI/LingShu"));
            NeedCreateObj.Add(GridType.YiShu, Resources.Load<GameObject>("Prefabs/UI/YiShu"));
            NeedCreateObj.Add(GridType.YongDao, Resources.Load<GameObject>("Prefabs/UI/YongDao"));
            NeedCreateObj.Add(GridType.ChuJia, Resources.Load<GameObject>("Prefabs/UI/ChuJia"));
            NeedCreateObj.Add(GridType.TaiQi, Resources.Load<GameObject>("Prefabs/UI/TaiQi"));
            if (!isXinShou)
            {
                AllGrids[GridType.XuTai].ResetValue(true, 1, 0.15f, 0, 2, "没有特殊效果哦！", 8, 10);
                AllActiveGrids.Add(GridType.XuTai, AllGrids[GridType.XuTai]);
            }
            else
            {
                AllGrids[GridType.XuTai].ResetValue(true, 1, 0.7f, 0, 2, "没有特殊效果哦！", 8, 10);
                AllGrids[GridType.XueMeng].ResetValue(true, 1, 0.3f, 0, 2, "与偶数胎素嵌合时 畸变指数*1.75", 8, 25);
                AllActiveGrids.Add(GridType.XuTai, AllGrids[GridType.XuTai]);
                AllActiveGrids.Add(GridType.XueMeng, AllGrids[GridType.XueMeng]);
            }
        }
        foreach (var so in AllActiveGrids)
        {
            so.Value.touchCount = 0;
        }
    }

    public void ResetGridsValue()
    {
        AllGrids[GridType.XuTai].ResetValue(true, 1, 0.15f, 0, 2, "没有特殊效果哦！", 8, 10);
        AllGrids[GridType.HolyMother].ResetValue(false, 1, 0.15f, 0, 2, "畸变指数额外*胎素", 10, 0);
        AllGrids[GridType.QiQi].ResetValue(false, 1, 0.15f, 0, 2, "与奇数胎素嵌合时 畸变指数*3.5", 10, 0);
        AllGrids[GridType.XueMeng].ResetValue(false, 1, 0.15f, 0, 2, "与偶数胎素嵌合时 畸变指数*1.75", 10, 0);
        AllGrids[GridType.TaiYi].ResetValue(false, 1, 0.15f, 0, 2, "与胎素1嵌合时 畸变指数*5", 10, 0);
        AllGrids[GridType.LingShu].ResetValue(false, 1, 0.15f, 0, 2, "与胎素2嵌合时 畸变指数*2.75", 10, 0);
        AllGrids[GridType.YiShu].ResetValue(false, 1, 0.15f, 0, 2, "与胎素嵌合时获得2金币（上限20）", 15, 0);
        AllGrids[GridType.YongDao].ResetValue(false, 1, 0.15f, 0, 2, "本周中每向右移动两次 畸变指数*2", 10, 0f);
        AllGrids[GridType.ChuJia].ResetValue(false, 1, 0.15f, 0, 2, "本周中每嵌合一次 畸变指数*1.35", 10, 0f);
        AllGrids[GridType.TaiQi].ResetValue(false, 1, 0.15f, 0, 2, "不与胎素嵌合 直接得分", 10, 0);
    }
}
