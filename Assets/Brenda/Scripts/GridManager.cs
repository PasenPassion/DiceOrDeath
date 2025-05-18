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
            if (!isXinShou)
            {
                AllGrids[GridType.XuTai].ResetValue(true, 1, 0.15f, 0, 2, "没有特殊效果哦！", 6, 5);
                AllActiveGrids.Add(GridType.XuTai, AllGrids[GridType.XuTai]);
            }
            else
            {
                AllGrids[GridType.XuTai].ResetValue(true, 1, 0.79f, 0, 2, "没有特殊效果哦！", 6, 5);
                AllGrids[GridType.QiQi].ResetValue(true, 1, 0.21f, 0, 2, "与奇数点数接触时 骰子点数*1.8【1.5+0.3*等级】", 10, 10);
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
        AllGrids[GridType.XuTai].ResetValue(true, 1, 0.15f, 0, 2, "没有特殊效果哦！", 6, 5);
        AllGrids[GridType.HolyMother].ResetValue(false, 1, 0.15f, 0, 2, "得分时骰子点数*1.5【1.25+0.25*等级】", 10, 10);
        AllGrids[GridType.QiQi].ResetValue(false, 1, 0.15f, 0, 2, "与奇数点数接触时 骰子点数*1.8【1.5+0.3*等级】", 10, 10);
        AllGrids[GridType.TaiYi].ResetValue(false, 1, 0.15f, 0, 2, "与点数1接触时 骰子点数*4【3.6+0.4*等级】", 10, 10);
        AllGrids[GridType.LingShu].ResetValue(false, 1, 0.15f, 0, 2, "与点数2接触时 骰子点数*2【1.65+0.35*等级】", 10, 10);
        AllGrids[GridType.YiShu].ResetValue(false, 1, 0.15f, 0, 2, "与骰子接触时获得1金币 上限为3【2+等级】", 10, 5);
        AllGrids[GridType.YongDao].ResetValue(false, 1, 0.15f, 0, 2, "本周中骰子每向右移动一次 地块分数+5【5*等级】", 10, 0f);
        AllGrids[GridType.ChuJia].ResetValue(false, 1, 0.15f, 0, 2, "本周中每与骰子接触一次 地块分数*1.35", 10, 5f);
        AllGrids[GridType.TaiQi].ResetValue(false, 1, 0.15f, 0, 2, "与骰子接触时直接得15分【15*等级】\r\n强化价格为4固定不变", 10, 25f);
    }
}
