using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EffectCalculation : MonoBehaviour
{
    ProcessManager processManager;
    DiceManager diceManager;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI dateText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI CS_coinsText;
    public Image settleImage;
    public TextMeshProUGUI addScoreText;
    public TextMeshProUGUI addCoinsText;

    Color addScoreTextColor;
    Color addCoinsTextColor;

    [Tooltip("是否有下一面得分翻倍加成效果")]
    bool have_NextMultiply_Effect = false;
    float NextMultiply_Value = 0;
    bool isNextSide = false;
    [Tooltip("是否有得分翻倍加成效果")]
    bool have_Multiply_Effect = false;
    float Multiply_Value = 0;

    [Tooltip("是否有格子底分加成效果")]
    bool have_AddGridValue = false;
    float Add_Grid_Value = 0;

    //TODO:从地图类获取坐标与格子类型的对应关系
    Dictionary<Vector2Int, GridType> grids;

    List<int> weekdays = new() { 1, 2, 3, 4, 5 };
    List<int> restDays = new() { 6, 7 };
    public void SetGrids(Dictionary<Vector2Int, GridType> grids)
    {
        this.grids = grids;
    }

    void Start()
    {
        processManager = ProcessManager.Instance;
        //gridManager = FindObjectOfType<GridManager>();
        diceManager = FindObjectOfType<DiceManager>();

        addScoreTextColor = addScoreText.color;
    }
    /// <summary>
    /// 计算最终效果
    /// </summary>
    /// <param name="dice">骰子面</param>
    /// <param name="coordinate">坐标</param>
    public void CalculateFinalEffect(DiceBase dice, Vector2Int coordinate)
    {
        float result = 0;

        have_AddGridValue = false;
        if (have_NextMultiply_Effect)
            isNextSide = true;

        var addMode = dice.AddMode;
        var points = dice.Points;
        switch (addMode)
        {
            //合并点数时需要分开算
            case PointAddMode.Coexist:
                foreach (var point in points)
                {
                    result = Mathf.Max(result, CalculateSingleDicePointEffect(dice, point, coordinate));
                }
                break;
            case PointAddMode.None:
                result = CalculateSingleDicePointEffect(dice, points[0], coordinate);
                break;
            default:
                break;
        }

        //总分叠加效果
        if (have_NextMultiply_Effect && isNextSide)
        {
            result *= NextMultiply_Value;
            have_NextMultiply_Effect = false;
            isNextSide = false;
        }
        if (have_Multiply_Effect)
        {
            result *= Multiply_Value;
            have_Multiply_Effect = false;
        }
        result = CalculateDateDebuff(result);
        //分数显示
        processManager.currentScore += result;
        addScoreOrCoins(result, true);
    }
    public void addScoreOrCoins(float num, bool isScore)
    {
        TextMeshProUGUI addText;
        TextMeshProUGUI totalText;
        Color addColor;
        if (isScore)
        {
            addText = addScoreText;
            totalText = scoreText;
            addColor = addScoreTextColor;
        }
        else
        {
            addText = addCoinsText;
            totalText = coinsText;
            addColor = addCoinsTextColor;
        }

        addText.gameObject.SetActive(true);
        addText.color = addScoreTextColor;
        addText.text = "+" + num.ToString("f0");

        var sequence = DOTween.Sequence();
        sequence.Append(addText.transform.DOScale(1.1f, 0.2f));
        sequence.AppendCallback(() =>
        {
            if (isScore)
                totalText.text = "Score: " + processManager.currentScore.ToString("f0") + "/" + processManager.levelTargetScore;
            else
                totalText.text = "Coins: " + processManager.coins.ToString("f0");
        });
        Color color = addColor;
        color.a = 0;
        sequence.Append(totalText.transform.DOScale(1.05f, 0.2f))
            .Join(addText.transform.DOScale(1f, 0.2f))
            .Join(addText.DOColor(color, 0.3f));
        sequence.Append(totalText.transform.DOScale(1f, 0.2f));
        sequence.OnComplete(() =>
        {
            addText.gameObject.SetActive(false);
        });
    }

    /// <summary>
    /// 计算单个骰子点数的效果
    /// </summary>
    float CalculateSingleDicePointEffect(DiceBase dice, int point, Vector2Int coordinate)
    {
        float result = 0;
        float diceScore = 0, gridScore = 0;

        //先算骰子分数(有的可能对格子分数有影响)
        diceScore = CalculateDiceScore(dice, point);

        //通过坐标获取格子类型
        GridType gridType = GridType.XuTai;
        if (grids.ContainsKey(coordinate))
        {
            gridType = grids[coordinate];
        }
        //算格子分数
        gridScore = CalculateGridScore(gridType, point);

        //先列出特殊情况
        if (gridType == GridType.TaiQi)
        {
            result = gridScore;
            return result;
        }

        //最后算得分
        result = diceScore * gridScore;

        return result;
    }

    float CalculateDiceScore(DiceBase dice, int point)
    {
        float result = point;

        var seal = dice.Seal;
        var material = dice.Material;
        switch (seal)
        {
            case Seal.CoinAdd2:
                {
                    processManager.ChangeCoinsNumber(2);
                }
                break;
            case Seal.NextMultiply3:
                {
                    NextMultiply_Value = 3;
                    have_NextMultiply_Effect = true;
                }
                break;
            default:
                break;
        }
        switch (material)
        {
            case DiceMaterial.ScoreMultiply2:
                {
                    have_Multiply_Effect = true;
                    Multiply_Value = 2;
                }
                break;
            case DiceMaterial.PointAdd2:
                {
                    result += 2f;
                }
                break;
            case DiceMaterial.GridAdd40:
                {
                    Add_Grid_Value = 40;
                    have_AddGridValue = true;
                }
                break;
            default:
                break;
        }
        return result;

    }
    float CalculateGridScore(GridType gridType, int point)
    {
        float result = 0;
        var grid = GridEffectCS.AllActiveGrids[gridType];

        int level = grid.level;
        //var effect = grid.effectType;
        grid.touchCount++;
        int touchCount = grid.touchCount;

        switch (gridType)
        {
            case GridType.XuTai:
                result = XuTai(level);
                break;
            case GridType.HolyMother:
                result = HolyMother(level, point);
                break;
            case GridType.QiQi:
                result = QiQi(level, point);
                break;
            case GridType.XueMeng:
                result = XueMeng(level, point);
                break;
            case GridType.TaiYi:
                result = TaiYi(level, point);
                break;
            case GridType.LingShu:
                result = LingShu(level, point);
                break;
            case GridType.YiShu:
                result = YiShu(level);
                break;
            case GridType.YongDao:
                result = YongDao(level);
                break;
            case GridType.ChuJia:
                result = ChuJia(level, touchCount);
                break;
            case GridType.TaiQi:
                result = TaiQi(level);
                break;
            default:
                break;
        }
        return result;
    }
    #region 各种格子效果
    float XuTai(int level)
    {
        return level * 5 + 5;
    }
    float HolyMother(int level, int point)
    {
        return (level * 5 + 20) * (1 + point*0.75f) + (have_AddGridValue ? Add_Grid_Value : 0);
    }
    float QiQi(int level, int point)
    {
        if (point % 2 == 1)
        {
            return (level * 5 + 20 + (have_AddGridValue ? Add_Grid_Value : 0)) * (1.5f + 0.25f * level);
        }
        return level * 5 + 20 + (have_AddGridValue ? Add_Grid_Value : 0);
    }
    float XueMeng(int level, int point)
    {
        if (point % 2 == 0)
        {
            return (level * 5 + 20 + (have_AddGridValue ? Add_Grid_Value : 0)) * (1.5f + 0.25f * level);
        }
        return level * 5 + 20 + (have_AddGridValue ? Add_Grid_Value : 0);
    }
    float TaiYi(int level, int point)
    {
        if (point == 1)
        {
            return (level * 5 + 20 + (have_AddGridValue ? Add_Grid_Value : 0)) * (2 + 0.5f * level);
        }
        return level * 5 + 20 + (have_AddGridValue ? Add_Grid_Value : 0);
    }
    float LingShu(int level, int point)
    {
        if (point == 2)
        {
            return (level * 5 + 20 + (have_AddGridValue ? Add_Grid_Value : 0)) * (2.5f + 0.25f * level);
        }
        return level * 5 + 20 + (have_AddGridValue ? Add_Grid_Value : 0);
    }
    float YiShu(int level)
    {
        processManager.ChangeCoinsNumber(2);
        return level * 5 + 10 + (have_AddGridValue ? Add_Grid_Value : 0);
    }
    float YongDao(int level)
    {
        int steps = diceManager.currentRightMoveSteps;
        return ((level * 0.5f + 5) * steps + (have_AddGridValue ? Add_Grid_Value : 0)) + (level * 0.5f + 5) * steps;
    }
    float ChuJia(int level, int touchCount)
    {
        return (5 * level + (have_AddGridValue ? Add_Grid_Value : 0)) * touchCount * 2;
    }
    float TaiQi(int level)
    {
        return 100 * level + (have_AddGridValue ? Add_Grid_Value : 0);
    }
    #endregion
    float CalculateDateDebuff(float result)
    {
        if (processManager.currentDateDebuff != Debuff.None)
        {
            int date = processManager.currentDate;
            var debuff = processManager.currentDateDebuff;
            switch (debuff)
            {
                case Debuff.None:
                    break;
                case Debuff.ChiLun:
                    if (weekdays.Contains(date))
                    {
                        result *= 0.75f;
                    }
                    break;
                case Debuff.AnXi:
                    if (restDays.Contains(date))
                    {
                        result *= 0.4f;
                    }
                    break;
                case Debuff.DuShenJiJia:
                    if (date % 2 == 1)
                    {
                        result *= 0.7f;
                    }
                    break;
                case Debuff.HuiYueLianJia:
                    if (date % 2 == 0)
                    {
                        result *= 0.6f;
                    }
                    break;
            }
        }
        return result;
    }
}
