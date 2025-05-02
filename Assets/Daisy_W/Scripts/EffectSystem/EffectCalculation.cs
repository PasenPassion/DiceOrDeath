using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
enum GridDebuffType
{
    None,
    FuDuJi,
    YeGongYan
}
public class EffectCalculation : MonoBehaviour
{
    ProcessManager processManager;
    DiceManager diceManager;
    public GridMapGenerator gridMapGenerator;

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
        gridMapGenerator = FindObjectOfType<GridMapGenerator>();
    }
    /// <summary>
    /// 计算最终效果
    /// </summary>
    /// <param name="dice">骰子面</param>
    /// <param name="coordinate">坐标</param>
    public Vector3 CalculateFinalEffect(DiceBase dice, Vector2Int coordinate)
    {
        Vector3 scoreVec = Vector3.zero;//x为点数，y为格子分数，z为总分
        float result = 0;

        have_AddGridValue = false;
        if (have_NextMultiply_Effect)
            isNextSide = true;

        var addMode = dice.AddMode;
        var points = dice.Points;
        //通过坐标获取格子类型
        GridType gridType = GridType.XuTai;
        if (grids.ContainsKey(coordinate))
        {
            gridType = grids[coordinate];
        }

        int realPoint = points[0];
        Vector3 tempVec = new Vector3();
        switch (addMode)
        {
            //合并点数时需要分开算
            case PointAddMode.Coexist:
                foreach (var point in points)
                {
                    tempVec = CalculateSingleDicePointEffect(dice, point, gridType);
                    float tempScore = tempVec.z;
                    if (result <= tempScore)
                    {
                        realPoint = (int)tempVec.x;
                        scoreVec.x = tempVec.x;
                        scoreVec.y = tempVec.y;
                        result = tempScore;
                    }
                }
                break;
            case PointAddMode.None:
                {
                    realPoint = points[0];
                    tempVec = CalculateSingleDicePointEffect(dice, points[0], gridType);
                    scoreVec.x = tempVec.x;
                    scoreVec.y = tempVec.y;
                    result = tempVec.z;
                }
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
        //计算日期debuff效果
        result = CalculateDateDebuff(result);
        //计算地块骰子debuff效果
        var grid = gridMapGenerator.tileInstances[coordinate];
        Debuff gridDebuff = grid.debuff;
        result = CalculateGridDiceDebuff(realPoint, gridDebuff, result);


        scoreVec.z = result;
        return scoreVec;
    }


    /// <summary>
    /// 计算单个骰子点数的效果
    /// 返回值（点数，格子分数，总分）
    /// </summary>
    Vector3 CalculateSingleDicePointEffect(DiceBase dice, int point, GridType gridType)
    {
        float result = 0;
        float diceScore = 0, gridScore = 0;

        //先算骰子分数(有的可能对格子分数有影响)
        diceScore = CalculateDiceScore(dice, point);


        //算格子分数
        gridScore = CalculateGridScore(gridType, point);

        //先列出特殊情况
        if (gridType == GridType.TaiQi)
        {
            result = gridScore;
            return new Vector3(1, gridScore, result);
        }

        //最后算得分
        result = diceScore * gridScore;

        return new Vector3(point, gridScore, result);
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
        var grid = GridManager.AllActiveGrids[gridType];

        int level = grid.level;
        //var effect = grid.effectType;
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
                result = ChuJia(level, touchCount + 1);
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
        return (level * 5 + 20) * (1 + point * 0.75f) + (have_AddGridValue ? Add_Grid_Value : 0);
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
        if (diceManager.preDir == Vector2.right)
            steps++;
        return (level * 2.5f + 5 + (have_AddGridValue ? Add_Grid_Value : 0)) * Mathf.Pow(1.75f, steps);
    }
    float ChuJia(int level, int touchCount)
    {
        return (level * 2.5f + 5 + (have_AddGridValue ? Add_Grid_Value : 0)) * Mathf.Pow(1.25f, touchCount);
    }
    float TaiQi(int level)
    {
        return level * 100 + (have_AddGridValue ? Add_Grid_Value : 0);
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
    float CalculateGridDiceDebuff(int point, Debuff gridDebuff, float result)
    {
        if (processManager.currentGridDiceDebuff != Debuff.None)
        {
            switch (processManager.currentGridDiceDebuff)
            {
                case Debuff.GuShenShiTaiLv:
                    if (point % 2 == 1)
                    {
                        result *= 0.75f;
                    }
                    break;
                case Debuff.ShuangShengKuiNongZhou:
                    if (point % 2 == 0)
                    {
                        result *= 0.75f;
                    }
                    break;
                case Debuff.JinShu:
                    if (point == 4)
                    {
                        result *= 0.5f;
                    }
                    break;
                case Debuff.FuDuJi:
                    if (gridDebuff == Debuff.FuDuJi)
                    {
                        result *= 0.9f;
                    }
                    break;
                case Debuff.YeGongYan:
                    if (gridDebuff == Debuff.YeGongYan)
                    {
                        result *= 0.5f;
                    }
                    break;
                default:
                    break;
            }
        }
        return result;
    }
}
