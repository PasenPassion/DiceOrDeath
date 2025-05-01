using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GridEffectCS : MonoBehaviour  //应该没有什么需要调用的，setaactive为true后不用管这个脚本
{
    public ProcessManager processManager;
    ProcessState nextProcessState;
    public List<TextMeshProUGUI> CurrentScoreText;
    public List<TextMeshProUGUI> AfterScoreText;
    List<GridSO> TempGrids = new List<GridSO>();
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

    void Start()
    {
        processManager = ProcessManager.Instance;
    }

    public void IdentifyNextProcess(ProcessState state)
    {
        nextProcessState = state;
        init();
        Display();
    }
    void Create()
    {
        AudioManager.Instance.PlaySfx("update");
        // 第一步：构造一个候选列表
        List<GridSO> candidates = new List<GridSO>(GridManager.AllGrids);

        GridSO qiqi = GridManager.AllGrids.FirstOrDefault(g => g.gridType.ToString() == "QiQi");
        GridSO xueMeng = GridManager.AllGrids.FirstOrDefault(g => g.gridType.ToString() == "XueMeng");
        GridSO taiYi = GridManager.AllGrids.FirstOrDefault(g => g.gridType.ToString() == "TaiYi");
        GridSO lingShu = GridManager.AllGrids.FirstOrDefault(g => g.gridType.ToString() == "LingShu");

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
    public void init()
    {
        foreach (GridSO gridso in GridManager.AllGrids)
        {
            gridso.N = 2;
            if (gridso.isActivated)
            {
                if (gridso.name == "TaiQi")
                {
                    gridso.Cost = 5 * gridso.N + 5;
                }
                else
                {
                    gridso.Cost = 2 * gridso.N + 4;
                }
            }
        }
    }
    public void Display()
    {
        if (GridManager.isXinShou && GridManager.isXinShouFirstTime)
        {

            TempGrids.Add(GridManager.AllGrids[0]);
            TempGrids.Add(GridManager.AllGrids[3]);
            while (TempGrids.Count < 3)
            {
                int a = Random.Range(0, GridManager.AllGrids.Count);
                if (!TempGrids.Contains(GridManager.AllGrids[a]) && a != 2)
                {
                    TempGrids.Add(GridManager.AllGrids[a]);
                }
            }
            isFirst = false;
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
            isFirst = false;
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
            GridLevelTextList[i].text = TempGrids[i].level.ToString();
            CurrentScoreText[i].text = TempGrids[i].GridScore.ToString();
            float nextScore = TempGrids[i].ComputeGridScore(TempGrids[i].level + 1);
            AfterScoreText[i].text = nextScore.ToString();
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
        if (GridManager.AllActiveGrids.Count >= 5)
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
            GridManager.AllActiveGrids.Add(TempGrids[ButtonID].gridType, TempGrids[ButtonID]);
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
                ++TempGrids[ButtonID].N;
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
                ++TempGrids[ButtonID].N;
                TempGrids[ButtonID].Cost = 2 * TempGrids[ButtonID].N + 4;

            }
            TempGrids[ButtonID].level++;
            TempGrids[ButtonID].GridScore = TempGrids[ButtonID].ComputeGridScore(TempGrids[ButtonID].level);
            float nextScore = TempGrids[ButtonID].ComputeGridScore(TempGrids[ButtonID].level + 1);
            spendMoneyAndUpdateText(GridLevelTextList[ButtonID], TempGrids[ButtonID].level, false);
            CurrentScoreText[ButtonID].text = TempGrids[ButtonID].GridScore.ToString();
            AfterScoreText[ButtonID].text = nextScore.ToString();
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

        if (GridManager.isXinShou)
        {
            foreach (var grids in GridManager.AllActiveGrids)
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
            GridManager.AllActiveGrids[GridType.XuTai],
            GridManager.AllActiveGrids[GridType.XueMeng]
            };
                ComputeGaiLv(OtherTotal, prevTotalProb);
            }
            else
            {
                float exceed = OtherTotal - 1f;
                var previousGrids = GridManager.AllActiveGrids
                    .Where(pair => !BuyGridList.Contains(pair.Value))
                    .Select(pair => pair.Value)
                    .ToList();

                ComputeGaiLv(exceed, previousGrids);
            }
        }

        else
        {
            foreach (var grids in GridManager.AllActiveGrids)
            {
                if (grids.Key != GridType.XuTai)
                {
                    OtherTotal += grids.Value.probability;
                }
            }
            if (OtherTotal <= 1f)
            { GridManager.AllActiveGrids[GridType.XuTai].probability = 1 - OtherTotal; }
            else
            {
                float exceed = OtherTotal - 1f;

                var previousGrids = GridManager.AllActiveGrids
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
}
