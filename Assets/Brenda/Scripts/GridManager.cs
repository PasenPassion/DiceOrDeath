using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public ProcessManager processManager;
    public static List<GridSO> AllGrids = new List<GridSO>();
    public static Dictionary<GridType, GridSO> AllActiveGrids = new();
    public static Dictionary<GridType, GameObject> NeedCreateObj = new Dictionary<GridType, GameObject>();
    public static bool isXinShou = true;   //是否是新手流程管理器
    public static bool isXinShouFirstTime = true;   //是否是新手流程第一关
    void Start()
    {
       processManager = ProcessManager.Instance;
        if (processManager.isNewGame)
        {
            AllGrids.Add(Resources.Load("GridSO/XuTai") as GridSO);
            AllGrids.Add(Resources.Load("GridSO/HolyMother") as GridSO);
            AllGrids.Add(Resources.Load("GridSO/QiQi") as GridSO);
            AllGrids.Add(Resources.Load("GridSO/XueMeng") as GridSO);
            AllGrids.Add(Resources.Load("GridSO/TaiYi") as GridSO);
            AllGrids.Add(Resources.Load("GridSO/LingShu") as GridSO);
            AllGrids.Add(Resources.Load("GridSO/YiShu") as GridSO);
            AllGrids.Add(Resources.Load("GridSO/YongDao") as GridSO);
            AllGrids.Add(Resources.Load("GridSO/ChuJia") as GridSO);
            AllGrids.Add(Resources.Load("GridSO/TaiQi") as GridSO);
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
                AllGrids[0].ResetValue(true, 1, 0.15f, 0, 2, "无", 8, 10, Debuff.None);
                AllGrids[3].ResetValue(false, 1, 0.15f, 0, 2, "", 10, 25, Debuff.None);
                AllActiveGrids.Add(GridType.XuTai, AllGrids[0]);
            }
            else
            {
                AllGrids[0].ResetValue(true, 1, 0.7f, 0, 2, "无", 8, 10, Debuff.None);
                AllGrids[3].ResetValue(true, 1, 0.3f, 0, 2, "与偶数胎素嵌合时 畸变指数*1.75【1.5+0.25*等级】", 8, 25, Debuff.None);
                AllActiveGrids.Add(GridType.XuTai, AllGrids[0]);
                AllActiveGrids.Add(GridType.XueMeng, AllGrids[3]);
            }
        }
        /*foreach (GridSO gridso in AllGrids) { gridso.N = 2;
            if (gridso.name == "TaiQi")
            {
                gridso.Cost = 5 * gridso.N + 5;
            }
            else
            {
                gridso.Cost = 2 * gridso.N + 4;
            }
        }*/
        foreach (var so in AllActiveGrids)
        {
            so.Value.touchCount = 0;
        }
    }
    
    public void ResetGridsValue()
    {
        AllGrids[0].ResetValue(true, 1, 0.15f, 0, 2, "", 10, 10, Debuff.None);
        AllGrids[1].ResetValue(false, 1, 0.15f, 0, 2, "", 10, 25, Debuff.None);
        AllGrids[2].ResetValue(false, 1, 0.15f, 0, 2, "", 10, 25, Debuff.None);
        AllGrids[4].ResetValue(false, 1, 0.15f, 0, 2, "", 10, 25, Debuff.None);
        AllGrids[5].ResetValue(false, 1, 0.15f, 0, 2, "", 10, 25, Debuff.None);
        AllGrids[6].ResetValue(false, 1, 0.15f, 0, 2, "", 15, 15, Debuff.None);
        AllGrids[7].ResetValue(false, 1, 0.15f, 0, 2, "", 10, 7.5f, Debuff.None);
        AllGrids[8].ResetValue(false, 1, 0.15f, 0, 2, "", 10, 7.5f, Debuff.None);
        AllGrids[9].ResetValue(false, 1, 0.15f, 0, 2, "", 10, 100, Debuff.None);

        AllActiveGrids.Clear();
        NeedCreateObj.Clear();
    }
}
