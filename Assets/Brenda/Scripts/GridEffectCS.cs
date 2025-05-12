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
    bool isFirst;
    int ShuaXinCount = 0;
    float OtherTotal = 0;
    List<GridType> havePowGrids = new()
    {
        GridType.HolyMother,
        GridType.QiQi,
        GridType.XueMeng,
        GridType.TaiYi,
        GridType.LingShu,
        GridType.YiShu,
        GridType.YongDao,
        GridType.TaiQi
    };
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

        // 构造候选列表
        List<GridSO> candidates = new List<GridSO>(GridManager.AllGrids.Values);

        GridSO qiqi = GridManager.AllGrids.ContainsKey(GridType.QiQi) ? GridManager.AllGrids[GridType.QiQi] : null;
        GridSO xueMeng = GridManager.AllGrids.ContainsKey(GridType.XueMeng) ? GridManager.AllGrids[GridType.XueMeng] : null;
        GridSO taiYi = GridManager.AllGrids.ContainsKey(GridType.TaiYi) ? GridManager.AllGrids[GridType.TaiYi] : null;
        GridSO lingShu = GridManager.AllGrids.ContainsKey(GridType.LingShu) ? GridManager.AllGrids[GridType.LingShu] : null;

        if (qiqi != null && xueMeng != null)
        {
            if (!qiqi.isActivated && !xueMeng.isActivated) { }
            else if (qiqi.isActivated) candidates.Remove(xueMeng);
            else if (xueMeng.isActivated) candidates.Remove(qiqi);
        }

        if (taiYi != null && lingShu != null)
        {
            if (!taiYi.isActivated && !lingShu.isActivated) { }
            else if (taiYi.isActivated) candidates.Remove(lingShu);
            else if (lingShu.isActivated) candidates.Remove(taiYi);
        }

        // 随机组合
        int tryCount = 100;
        while (tryCount-- > 0)
        {
            List<GridSO> pick = candidates.OrderBy(x => Random.value).Take(3).ToList();
            if (IsValidCombo(pick, qiqi, xueMeng, taiYi, lingShu))
            {
                TempGrids = new List<GridSO>(pick);
                break;
            }
        }
    }

    public void init()
    {
        ShuaXinCount = 0;
        isFirst = true;
        BuyGridList.Clear();
        foreach (GridSO gridso in GridManager.AllGrids.Values)
        {
            gridso.N = 1;
            if (gridso.isActivated)
            {
                if (gridso.gridType.Equals(GridType.TaiQi))
                {
                    gridso.Cost = 3;
                }
                else
                {
                    gridso.Cost = gridso.N + 4;
                }
            }
            else
            {
                gridso.Cost = 10;
            }
        }
    }
    public void Display()
    {
        if (GridManager.isXinShou && isFirst)
        {
            TempGrids.Add(GridManager.AllGrids[GridType.XuTai]);
            TempGrids.Add(GridManager.AllGrids[GridType.XueMeng]);
            while (TempGrids.Count < 3)
            {
                int a = Random.Range(0, GridManager.AllGrids.Count);
                if (!TempGrids.Contains(GridManager.AllGrids.ElementAt(a).Value) && !GridManager.AllGrids.ElementAt(a).Key.Equals(GridType.QiQi))
                {
                    TempGrids.Add(GridManager.AllGrids.ElementAt(a).Value);
                }
            }
            isFirst = false;
        }
        else
        {
            if (!isFirst)
            {
                if (!processManager.isEnoughCoins(ShuaXinCount + 1)) return;
                processManager.ChangeCoinsNumber(-(ShuaXinCount + 1));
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
            if (TempGrids[i].gridType.Equals(GridType.XueMeng) || TempGrids[i].gridType.Equals(GridType.QiQi) || TempGrids[i].gridType.Equals(GridType.TaiYi) || TempGrids[i].gridType.Equals(GridType.LingShu))
            {
                TempGrids[i].CurrentEffect = string.Format(TempGrids[i].EffectTemplate, TempGrids[i].ComputePow(TempGrids[i].level));
            }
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
            if (TempGrids[i].isActivated)
                CurrentScoreText[i].text = TempGrids[i].ComputeGridScore(TempGrids[i].level).ToString();
            else
                CurrentScoreText[i].text = "0";
            float nextScore = TempGrids[i].ComputeGridScore(TempGrids[i].level + 1);
            if (!TempGrids[i].isActivated)
                nextScore = TempGrids[i].ComputeGridScore(1);
            AfterScoreText[i].text = nextScore.ToString();
        }
        ShuaXinCount++;
        spendMoneyAndUpdateText(ShuaXinMoneyCostText, ShuaXinCount + 1, true);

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

        if (!TempGrids[ButtonID].isActivated && GridManager.AllActiveGrids.Count < 5)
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
                TempGrids[ButtonID].Cost = 3;
            }
            else
            {
                TempGrids[ButtonID].Cost = TempGrids[ButtonID].N + 4;
            }
            ButtonImageList[ButtonID].sprite = QiangHuaImg;
            spendMoneyAndUpdateText(GridMoneyCostTextList[ButtonID], TempGrids[ButtonID].Cost, true);
            spendMoneyAndUpdateText(GridLevelTextList[ButtonID], TempGrids[ButtonID].level, false);
            TempGrids[ButtonID].GridScore = TempGrids[ButtonID].ComputeGridScore(1);
            float nextScore = TempGrids[ButtonID].ComputeGridScore(2);
            CurrentScoreText[ButtonID].text = TempGrids[ButtonID].GridScore.ToString();
            AfterScoreText[ButtonID].text = nextScore.ToString();
            TempGrids[ButtonID].isActivated = true;
        }
        else if (TempGrids[ButtonID].isActivated)
        {
            if (TempGrids[ButtonID].gridType.Equals(GridType.TaiQi))
            {
                if (!processManager.isEnoughCoins(TempGrids[ButtonID].Cost))
                {
                    return;
                }
                processManager.ChangeCoinsNumber(-TempGrids[ButtonID].Cost);
                AudioManager.Instance.PlaySfx("upgrade");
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
                TempGrids[ButtonID].Cost = TempGrids[ButtonID].N + 4;

            }
            TempGrids[ButtonID].level++;
            if (havePowGrids.Contains(TempGrids[ButtonID].gridType))
            {
                TempGrids[ButtonID].CurrentEffect = string.Format(TempGrids[ButtonID].EffectTemplate, TempGrids[ButtonID].ComputePow(TempGrids[ButtonID].level));
            }
            GridEffectTextList[ButtonID].text = TempGrids[ButtonID].CurrentEffect;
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
        isFirst = false;
        processManager.changeState(nextProcessState, ProcessState.None);
    }
}
