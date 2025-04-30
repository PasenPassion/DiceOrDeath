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
    public static Dictionary<GridType, GridSO> AllActiveGrids = new();
    public List<TextMeshProUGUI> CurrentScoreText;
    public List<TextMeshProUGUI> AfterScoreText;
    List<GridSO> TempGrids = new List<GridSO>();
    public static List<GridSO> AllGrids = new List<GridSO>();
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

    List<GridSO> BuyGridList = new List<GridSO>();
    [Header("购买图片")]
    public Sprite BuyImg;
    [Header("强化图片")]
    public Sprite QiangHuaImg;
    [Header("刷新金币Text")]
    public TextMeshProUGUI ShuaXinMoneyCostText;
    bool isFirst = true;
    int ShuaXinCount = 0;
    float OtherTotal = 0;
    [SerializeField] bool isXinShou = true;   //是否是新手流程管理器

    public static bool isXinShouFirstTime = false;   //新手流程管理器中是否是第一次，类似于isNewGame

    void Start()
    {
        if (!isXinShouFirstTime)//除新手教程第一关以外，其余情况都在start里加载
            StartLoad();
    }
    public void StartLoad()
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
            if (isXinShou)
            {
                AllGrids[0].ResetValue(true, 1, 0.7f, 0, 2, "无", 8, 10, Debuff.None);
                AllGrids[3].ResetValue(true, 1, 0.3f, 0, 2, "与偶数胎素嵌合时 畸变指数*1.75【1.5+0.25*等级】", 10, 25, Debuff.None);
                AllActiveGrids.Add(GridType.XuTai, AllGrids[0]);
                AllActiveGrids.Add(GridType.XueMeng, AllGrids[3]);
            }
            else
            {
                AllGrids[0].ResetValue(true, 1, 0.15f, 0, 2, "无", 8, 10, Debuff.None);
                AllGrids[3].ResetValue(false, 1, 0.15f, 0, 2, "", 10, 25, Debuff.None);
                AllActiveGrids.Add(GridType.XuTai, AllGrids[0]);
            }
        }
        foreach (GridSO gridso in AllGrids) { gridso.N = 2; }
        foreach (var so in AllActiveGrids)
        {
            so.Value.touchCount = 0;
        }
        Display();
        isFirst = false;
    }
    public void IdentifyNextProcess(ProcessState state)
    {
        nextProcessState = state;
    }
    void Create()
    {
        AudioManager.Instance.PlaySfx("update");
        // 第一步：构造一个候选列表
        List<GridSO> candidates = new List<GridSO>(AllGrids);

        GridSO qiqi = AllGrids.FirstOrDefault(g => g.gridType.ToString() == "QiQi");
        GridSO xueMeng = AllGrids.FirstOrDefault(g => g.gridType.ToString() == "XueMeng");
        GridSO taiYi = AllGrids.FirstOrDefault(g => g.gridType.ToString() == "TaiYi");
        GridSO lingShu = AllGrids.FirstOrDefault(g => g.gridType.ToString() == "LingShu");

        // 第二步：根据规则排除不合法项
        if (!qiqi.isActivated && !xueMeng.isActivated)
        {
            // 两个都没激活，可以保留一个
            // 什么都不做，稍后判断组合
        }
        else if (qiqi.isActivated)
        {
            candidates.Remove(xueMeng);
        }
        else if (xueMeng.isActivated)
        {
            candidates.Remove(qiqi);
        }

        if (!taiYi.isActivated && !lingShu.isActivated)
        {
            // 两个都没激活，可以保留一个
        }
        else if (taiYi.isActivated)
        {
            candidates.Remove(lingShu);
        }
        else if (lingShu.isActivated)
        {
            candidates.Remove(taiYi);
        }

        // 第三步：不断尝试随机组合三个不重复的 GridSO
        int tryCount = 100;
        while (tryCount-- > 0)
        {
            List<GridSO> pick = candidates.OrderBy(x => Random.value).Take(3).ToList();
            if (IsValidCombo(pick, qiqi, xueMeng, taiYi, lingShu))
            {
                TempGrids = TempGrids.Concat(pick).ToList<GridSO>();
                break;
            }
        }
    }
    public void Display()
    {
        if (isXinShouFirstTime)
        {

            TempGrids.Add(AllGrids[0]);
            TempGrids.Add(AllGrids[3]);
            while (TempGrids.Count < 3)
            {
                int a = Random.Range(0, AllGrids.Count);
                if (!TempGrids.Contains(AllGrids[a]) && !TempGrids.Contains(AllGrids[2]))
                {
                    TempGrids.Add(AllGrids[a]);
                }
            }
            isXinShouFirstTime = false;
        }
        else
        {
            if (!isFirst)
            {
                if (!processManager.isEnoughCoins(2 * ShuaXinCount + 4)) return;
                processManager.ChangeCoinsNumber(-(2 * ShuaXinCount + 4));
            }
            TempGrids.Clear();
            Create();
        }
        // 第四步：UI 更新等逻辑保持不变
        for (int i = 0; i < GridImageList.Count; i++)
        {
            GridImageList[i].sprite = TempGrids[i].sprite;
            spendMoneyAndUpdateText(GridMoneyCostTextList[i], TempGrids[i].Cost, true);
            int a = Random.Range(0, TempGrids[i].Effect.Count);
            TempGrids[i].CurrentEffect = TempGrids[i].Effect[a];
            if (!TempGrids[i].isActivated)
            {
                ButtonImageList[i].sprite = BuyImg;
            }
            else
            {
                ButtonImageList[i].sprite = QiangHuaImg;
            }
            GridEffectTextList[i].text = TempGrids[i].CurrentEffect;
            GridNameTextList[i].text = TempGrids[i].Name;
            spendMoneyAndUpdateText(GridLevelTextList[i], TempGrids[i].level, false);
            spendMoneyAndUpdateText(CurrentScoreText[i], TempGrids[i].GridScore, false);
            float nextScore = TempGrids[i].ComputeGridScore(TempGrids[i].level + 1);
            spendMoneyAndUpdateText(AfterScoreText[i], nextScore, false);
        }
        ShuaXinCount++;
        spendMoneyAndUpdateText(ShuaXinMoneyCostText, 2 * ShuaXinCount + 4, true);

    }
    bool IsValidCombo(List<GridSO> list, GridSO qiqi, GridSO xueMeng, GridSO taiYi, GridSO lingShu)
    {
        // 判断 QiQi 和 XueMeng 同时存在
        if (list.Contains(qiqi) && list.Contains(xueMeng) && !qiqi.isActivated && !xueMeng.isActivated)
            return false;

        // 判断 TaiYi 和 LingShu 同时存在
        if (list.Contains(taiYi) && list.Contains(lingShu) && !taiYi.isActivated && !lingShu.isActivated)
            return false;
        return list.Select(g => g.gridType).Distinct().Count() == list.Count;
    }

    public void Buy(int ButtonID)
    {
        if (AllActiveGrids.Count >= 5)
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
            AudioManager.Instance.PlaySfx("inspire");
            OtherTotal += 0.15f;

            BuyGridList.Add(TempGrids[ButtonID]);
            AllActiveGrids.Add(TempGrids[ButtonID].gridType, TempGrids[ButtonID]);
            if (TempGrids[ButtonID].name == "TaiQi")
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
            if (TempGrids[ButtonID].name == "TaiQi")
            {
                if (!processManager.isEnoughCoins(TempGrids[ButtonID].Cost))
                {
                    return;
                }
                processManager.ChangeCoinsNumber(-TempGrids[ButtonID].Cost);
                AudioManager.Instance.PlaySfx("upgrade");
                TempGrids[ButtonID].N++;
                TempGrids[ButtonID].Cost = 5 * TempGrids[ButtonID].N + 5;
            }
            else
            {
                if (!processManager.isEnoughCoins(TempGrids[ButtonID].Cost))
                {
                    return;
                }
                processManager.ChangeCoinsNumber(-TempGrids[ButtonID].Cost);
                AudioManager.Instance.PlaySfx("upgrade");
                TempGrids[ButtonID].N++;
                TempGrids[ButtonID].Cost = 2 * TempGrids[ButtonID].N + 4;

            }
            TempGrids[ButtonID].level++;
            TempGrids[ButtonID].GridScore = TempGrids[ButtonID].ComputeGridScore(TempGrids[ButtonID].level);
            float nextScore = TempGrids[ButtonID].ComputeGridScore(TempGrids[ButtonID].level + 1);
            spendMoneyAndUpdateText(GridLevelTextList[ButtonID], TempGrids[ButtonID].level, false);
            spendMoneyAndUpdateText(CurrentScoreText[ButtonID], TempGrids[ButtonID].GridScore, false);
            spendMoneyAndUpdateText(AfterScoreText[ButtonID], nextScore, false);
            spendMoneyAndUpdateText(GridMoneyCostTextList[ButtonID], TempGrids[ButtonID].Cost, true);
        }
    }
    void spendMoneyAndUpdateText(TextMeshProUGUI text, float cost, bool isMoney)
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
    void ComputeGaiLv(float exceed, List<GridSO> prevTotalProb)
    {
        foreach (var grid in prevTotalProb)
        {
            float originalProb = grid.probability;
            float reduction = exceed * originalProb;
            grid.probability = Mathf.Max(0f, originalProb - reduction);
        }
    }

    void Check()
    {
        OtherTotal = 0f;

        if (isXinShou)
        {
            foreach (var grids in AllActiveGrids)
            {
                if (grids.Key != GridType.XuTai && grids.Key != GridType.XueMeng)
                {
                    OtherTotal += grids.Value.probability;
                }
            }
            if (OtherTotal <= 1f)
            {
                // 总概率没超限，对虚台和血盟概率压缩
                List<GridSO> prevTotalProb = new List<GridSO>() {
            AllActiveGrids[GridType.XuTai],
            AllActiveGrids[GridType.XueMeng]
        };
                ComputeGaiLv(OtherTotal, prevTotalProb);
            }
            else
            {
                float exceed = OtherTotal - 1f;
                var previousGrids = AllActiveGrids
                    .Where(pair => !BuyGridList.Contains(pair.Value))
                    .Select(pair => pair.Value)
                    .ToList();

                ComputeGaiLv(exceed, previousGrids);
            }
        }

        else
        {
            foreach (var grids in AllActiveGrids)
            {
                if (grids.Key != GridType.XuTai)
                {
                    OtherTotal += grids.Value.probability;
                }
            }
            if (OtherTotal <= 1f)
            { AllActiveGrids[GridType.XuTai].probability = 1 - OtherTotal; }
            else
            {
                float exceed = OtherTotal - 1f;

                var previousGrids = AllActiveGrids
                    .Where(pair => !BuyGridList.Contains(pair.Value))
                    .Select(pair => pair.Value)
                    .ToList();

                ComputeGaiLv(exceed, previousGrids);
            }
        }
    }

    public void NextState()
    {
        Check();
        AudioManager.Instance.PlaySfx("click");
        gameObject.SetActive(false);
        processManager.changeState(nextProcessState, ProcessState.None);
    }

    public void ResetGridsValue()
    {
        if (isXinShou)
        {
            AllGrids[0].ResetValue(true, 1, 0.7f, 0, 2, "", 8, 10, Debuff.None);
            AllGrids[3].ResetValue(true, 1, 0.3f, 0, 2, "", 10, 25, Debuff.None);
        }
        else
        {
            AllGrids[0].ResetValue(true, 1, 0.15f, 0, 2, "", 8, 10, Debuff.None);
            AllGrids[3].ResetValue(false, 1, 0.15f, 0, 2, "", 10, 25, Debuff.None);
        }
        AllGrids[1].ResetValue(false, 1, 0.15f, 0, 2, "", 10, 25, Debuff.None);
        AllGrids[2].ResetValue(false, 1, 0.15f, 0, 2, "", 10, 25, Debuff.None);
        AllGrids[4].ResetValue(false, 1, 0.15f, 0, 2, "", 10, 25, Debuff.None);
        AllGrids[5].ResetValue(false, 1, 0.15f, 0, 2, "", 10, 25, Debuff.None);
        AllGrids[6].ResetValue(false, 1, 0.15f, 0, 2, "", 15, 15, Debuff.None);
        AllGrids[7].ResetValue(false, 1, 0.15f, 0, 2, "", 10, 7.5f, Debuff.None);
        AllGrids[8].ResetValue(false, 1, 0.15f, 0, 2, "", 10, 7.5f, Debuff.None);
        AllGrids[9].ResetValue(false, 1, 0.15f, 0, 2, "", 10, 100, Debuff.None);
    }
}
