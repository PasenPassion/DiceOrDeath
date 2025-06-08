using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GridEffectCS : MonoBehaviour
{
    ProcessManager processManager;
    ProcessState nextProcessState;
    public List<TextMeshProUGUI> CurrentScoreText;
    public List<TextMeshProUGUI> AfterScoreText;
    List<GridSO> TempGrids = new List<GridSO>();
    [Header("地块图片")]
    public List<Image> GridImageList = new List<Image>();
    [Header("地块效果名")]
    public List<TextMeshProUGUI> GridEffectTextList = new List<TextMeshProUGUI>();
    [Header("地块名")]
    public List<TextMeshProUGUI> GridNameTextList = new List<TextMeshProUGUI>();
    [Header("地块等级")]
    public List<TextMeshProUGUI> GridLevelTextList = new List<TextMeshProUGUI>();
    [Header("地块激活强化金币Text")]
    public List<TextMeshProUGUI> GridMoneyCostTextList = new List<TextMeshProUGUI>();
    List<GridSO> BuyGridList = new List<GridSO>();
    [Header("刷新金币Text")]
    public TextMeshProUGUI ShuaXinMoneyCostText;
    bool isFirst;
    int ShuaXinCount = 0;
    float OtherTotal = 0;
    static string[] languageArray = { "购买", "强化" };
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

    public void init()
    {
        ShuaXinCount = 0;
        isFirst = true;
        BuyGridList.Clear();
        if (processManager.isNewGame)
        {
            switch (LanguageChange.currentLanguage)
            {
                case Language.Chinese:
                    languageArray[0] = "购买";
                    languageArray[1] = "强化";
                    break;
                case Language.English:
                    languageArray[0] = "Buy";
                    languageArray[1] = "Upgrade";
                    break;
            }
        }
        foreach (GridSO gridso in GridManager.AllGrids.Values)
        {
            gridso.N = 2;
        }
    }
    public void Display()
    {
        if (GridManager.isXinShou && isFirst)
        {
            TempGrids.Add(GridManager.AllGrids[GridType.XuTai]);
            TempGrids.Add(GridManager.AllGrids[GridType.QiQi]);
            while (TempGrids.Count < 3)
            {
                int a = Random.Range(0, GridManager.AllGrids.Count);
                var kvp = GridManager.AllGrids.ElementAt(a);
                var key = kvp.Key;
                var value = kvp.Value;

                if (TempGrids.Contains(value)) continue;

                // 已在 TempGrids 中包含 TaiYi 或 LingShu，且尝试添加互斥项，则跳过
                if ((key == GridType.TaiYi && TempGrids.Any(g => g.gridType == GridType.LingShu)) ||
                    (key == GridType.LingShu && TempGrids.Any(g => g.gridType == GridType.TaiYi)))
                {
                    continue;
                }

                // 已经激活了 TaiYi，则不能再添加 LingShu
                if (key == GridType.LingShu && GridManager.AllActiveGrids.ContainsKey(GridType.TaiYi))
                {
                    continue;
                }

                // 已经激活了 LingShu，则不能再添加 TaiYi
                if (key == GridType.TaiYi && GridManager.AllActiveGrids.ContainsKey(GridType.LingShu))
                {
                    continue;
                }

                TempGrids.Add(value);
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
            while (TempGrids.Count < 3)
            {
                int a = Random.Range(0, GridManager.AllGrids.Count);
                var kvp = GridManager.AllGrids.ElementAt(a);
                var key = kvp.Key;
                var value = kvp.Value;

                if (TempGrids.Contains(value)) continue;

                // 已在 TempGrids 中包含 TaiYi 或 LingShu，且尝试添加互斥项，则跳过
                if ((key == GridType.TaiYi && TempGrids.Any(g => g.gridType == GridType.LingShu)) ||
                    (key == GridType.LingShu && TempGrids.Any(g => g.gridType == GridType.TaiYi)))
                {
                    continue;
                }

                // 已经激活了 TaiYi，则不能再添加 LingShu
                if (key == GridType.LingShu && GridManager.AllActiveGrids.ContainsKey(GridType.TaiYi))
                {
                    continue;
                }

                // 已经激活了 LingShu，则不能再添加 TaiYi
                if (key == GridType.TaiYi && GridManager.AllActiveGrids.ContainsKey(GridType.LingShu))
                {
                    continue;
                }

                TempGrids.Add(value);
            }
            isFirst = false;
        }
        // 第四步：UI 更新等逻辑保持不变
        for (int i = 0; i < GridImageList.Count; i++)
        {
            Show(GridImageList[i], GridNameTextList[i], GridLevelTextList[i], GridMoneyCostTextList[i], CurrentScoreText[i], AfterScoreText[i], GridEffectTextList[i], TempGrids[i]);
        }
        ShuaXinCount++;
        spendMoneyAndUpdateText(ShuaXinMoneyCostText, ShuaXinCount + 1, true);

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
            TempGrids[ButtonID].ComputeCost();
            TempGrids[ButtonID].isActivated = true;
        }
        else if (TempGrids[ButtonID].isActivated)
        {
            if (!processManager.isEnoughCoins(TempGrids[ButtonID].Cost))
            {
                return;
            }
            processManager.ChangeCoinsNumber(-TempGrids[ButtonID].Cost);
            AudioManager.Instance.PlaySfx("upgrade");
            TempGrids[ButtonID].N++;
            TempGrids[ButtonID].ComputeCost();
            TempGrids[ButtonID].level++;
            TempGrids[ButtonID].Compute(TempGrids[ButtonID].level);
        }
        Show(GridImageList[ButtonID], GridNameTextList[ButtonID], GridLevelTextList[ButtonID], GridMoneyCostTextList[ButtonID], CurrentScoreText[ButtonID], AfterScoreText[ButtonID], GridEffectTextList[ButtonID], TempGrids[ButtonID]);
    }
    void Show(Image gridImg, TextMeshProUGUI name, TextMeshProUGUI level, TextMeshProUGUI cost, TextMeshProUGUI currentScore, TextMeshProUGUI nextScore, TextMeshProUGUI gridDiscription, GridSO grid)
    {
        gridImg.sprite = grid.sprite;
        name.text = grid.Name;
        level.text = "Lv." + grid.level.ToString();

        if (!grid.isActivated)
        {
            cost.text = languageArray[0] + " <sprite=10>" + grid.Cost;
            currentScore.text = "0";
            nextScore.text = grid.GridScore.ToString();
        }
        if (grid.isActivated)
        {
            if (languageArray[1] == "Upgrade")
                cost.fontSize = 8;
            else
                cost.fontSize = 10;
            cost.text = languageArray[1] + " <sprite=10>" + grid.Cost;
            currentScore.text = grid.GridScore.ToString();
            nextScore.text = grid.nextScore.ToString();
        }
        if (GridManager.havePowGrids.Contains(grid.gridType))
        {
            gridDiscription.text = string.Format(grid.EffectTemplate, grid.EffectNum);
        }
        if (!GridManager.havePowGrids.Contains(grid.gridType))
        {
            gridDiscription.text = grid.EffectTemplate;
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

        // 定义：ZuiYe 类型地块不参与概率计算
        bool hasZuiYe = GridManager.AllActiveGrids.ContainsKey(GridType.ZuiYe);

        if (GridManager.isXinShou)
        {
            foreach (var grids in GridManager.AllActiveGrids)
            {
                if (grids.Key != GridType.XuTai && grids.Key != GridType.QiQi && grids.Key != GridType.ZuiYe)
                {
                    OtherTotal += grids.Value.probability;
                }
            }

            if (OtherTotal <= 1f)
            {
                // 总概率没超限，对虚台和血盟概率压缩
                List<GridSO> prevTotalProb = new List<GridSO>() {
                GridManager.AllActiveGrids[GridType.XuTai],
                GridManager.AllActiveGrids[GridType.QiQi]
            };
                ComputeGaiLv(OtherTotal, prevTotalProb);
            }
            else
            {
                float exceed = OtherTotal - 1f;
                var previousGrids = GridManager.AllActiveGrids
                    .Where(pair => !BuyGridList.Contains(pair.Value) && pair.Key != GridType.ZuiYe)
                    .Select(pair => pair.Value)
                    .ToList();

                ComputeGaiLv(exceed, previousGrids);
            }
        }
        else
        {
            foreach (var grids in GridManager.AllActiveGrids)
            {
                if (grids.Key != GridType.XuTai && grids.Key != GridType.ZuiYe)
                {
                    OtherTotal += grids.Value.probability;
                }
            }

            if (OtherTotal <= 1f)
            {
                GridManager.AllActiveGrids[GridType.XuTai].probability = 1 - OtherTotal;
            }
            else
            {
                float exceed = OtherTotal - 1f;

                var previousGrids = GridManager.AllActiveGrids
                    .Where(pair => !BuyGridList.Contains(pair.Value) && pair.Key != GridType.ZuiYe)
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
