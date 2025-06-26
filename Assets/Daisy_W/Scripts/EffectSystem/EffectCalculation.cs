using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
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
    float NextMultiply_Value = 2;
    bool isNextSide = false;
    [Tooltip("是否有得分翻倍加成效果")]
    bool have_Multiply_Effect = false;
    float Multiply_Value = 1.5f;

    [Tooltip("是否有格子底分加成效果")]
    bool have_AddGridValue = false;
    float Add_Grid_Value = 0;
    bool haveAddLevel = false;
    int Add_Level_Value = 5;

    int max_GridAddCoins = 5;
    int single_GridAddCoins = 1;
    int current_GridAddCoins = 0;

    int max_DiceAddCoins = 5;
    int single_DiceAddCoins = 1;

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
        Add_Grid_Value = 0;
        haveAddLevel = false;
        if (have_NextMultiply_Effect)
            isNextSide = true;

        var addMode = dice.AddMode;
        var points = dice.Points;


        Vector3 tempVec;
        switch (addMode)
        {
            //合并点数时需要分开算
            case PointAddMode.Coexist:
                foreach (var point in points)
                {
                    tempVec = CalculateSingleDicePointEffect(dice, point, coordinate);
                    float tempScore = tempVec.z;
                    if (result <= tempScore)
                    {
                        scoreVec.x = tempVec.x;
                        scoreVec.y = tempVec.y;
                        result = tempScore;
                    }
                }
                break;
            case PointAddMode.None:
                {
                    tempVec = CalculateSingleDicePointEffect(dice, points[0], coordinate);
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
        }
        if (have_Multiply_Effect)
        {
            result *= Multiply_Value;
            have_Multiply_Effect = false;
        }

        scoreVec.z = result;
        return scoreVec;
    }
    /// <summary>
    /// 移动后需要加的效果，在实际加分数前执行
    /// </summary>
    /// <param name="dice"></param>
    /// <param name="coordinate"></param>
    public void EffectAfterMoveComplete(DiceBase dice, Vector2Int coordinate)
    {
        // 先重置下一面总分加分效果buff，如果本面也有该效果会在后面赋值
        if (have_NextMultiply_Effect && isNextSide)
        {
            isNextSide = false;
            have_NextMultiply_Effect = false;
        }

        var material = dice.Material;
        var seal = dice.Seal;
        GridType gridType = GridType.XuTai;
        if (grids.ContainsKey(coordinate))
        {
            gridType = grids[coordinate];
        }
        var gridData = GridManager.AllGrids[gridType];

        //材质效果
        if (material == DiceMaterial.TouchEndMultiply && diceManager.RemainingMoveSteps == 0)
        {
            processManager.currentScore *= 1.5f;
        }
        //印章效果
        if (seal == Seal.CoinAdd2 && dice.AddCoinNum < max_DiceAddCoins)
        {
            dice.AddCoinNum += single_DiceAddCoins;
            processManager.ChangeCoinsNumber(single_DiceAddCoins);
        }
        else if (seal == Seal.NextMultiply3)
        {
            have_NextMultiply_Effect = true;
        }
        else if (seal == Seal.GridScoreAddPermanently)
        {
            gridData.b += 2;
            gridData.Compute(gridData.level);
        }
        else if (seal == Seal.GradeAddPermanently)
        {
            int ran = Random.Range(0, 5);
            if (ran == 0)
            {
                gridData.level++;
                gridData.Compute(gridData.level);
            }
        }
        else if (seal == Seal.Bounce)
        {
            diceManager.TriggerBounce();
        }

        //地块效果
        if (gridType == GridType.YiShu && current_GridAddCoins < max_GridAddCoins)
        {
            current_GridAddCoins += single_GridAddCoins;
            processManager.ChangeCoinsNumber(single_GridAddCoins);
        }
        else if (gridType == GridType.ShenDian)
        {
            //在随机滚动期间又滚到了这个格子，从新格子开始再自由移动三格，得分效果不会累积
            diceManager.isAutoMove = true;
            diceManager.remainingAutoMoveSteps = diceManager.maxAutoMoveSteps;
        }

        //肤渎祭地块效果扣总分
        var gridInstance = gridMapGenerator.tileInstances[coordinate];
        Debuff gridDebuff = gridInstance.debuff;
        if (gridDebuff == Debuff.FuDuJi && processManager.currentGridDiceDebuff == Debuff.FuDuJi)
        {
            processManager.currentScore *= 0.92f;
        }

    }
    /// <summary>
    /// 计算单个骰子点数的效果
    /// 返回值（地块基础分数，倍率，总分）
    /// </summary>
    Vector3 CalculateSingleDicePointEffect(DiceBase dice, int point, Vector2Int coordinate)
    {
        float result = 0;
        float diceScore = 0;
        Vector3 gridScore;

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
        if (gridType == GridType.ZuiYe && gridScore.y == 0)
        {
            //罪业第三次得分不算debuff效果直接return
            result = gridScore.z;
            return new Vector3(gridScore.z, 1, result);
        }
        else if (gridType == GridType.TaiQi)
        {
            //胎启要算debuff效果
            result = gridScore.z;
        }
        else
        {
            //正常情况骰子点数*倍率
            diceScore *= gridScore.y;
            result = diceScore * gridScore.z;
        }

        //计算debuff效果
        result = CalculateDateDebuff(result);
        var grid = gridMapGenerator.tileInstances[coordinate];
        Debuff gridDebuff = grid.debuff;
        result = CalculateGridDiceDebuff(point, gridDebuff, result);

        //特殊情况
        if (gridType == GridType.TaiQi)
        {
            return new Vector3(gridScore.z, 1, result);
        }
        return new Vector3(gridScore.z, diceScore, result);
    }

    int CalculateDiceScore(DiceBase dice, int point)
    {
        int result = point;

        var seal = dice.Seal;
        var material = dice.Material;

        switch (material)
        {
            case DiceMaterial.ScoreMultiply2:
                have_Multiply_Effect = true;
                break;
            case DiceMaterial.PointAdd2:
                result += 2;
                break;
            case DiceMaterial.GridAdd40:
                have_AddGridValue = true;
                Add_Grid_Value = 30;
                break;
            case DiceMaterial.GradeAdd:
                haveAddLevel = true;
                break;
            default:
                break;
        }
        switch (seal)
        {
            case Seal.GridScoreAddPermanently:
                have_AddGridValue = true;
                Add_Grid_Value += 2;
                break;
        }
        return result;

    }
    Vector3 CalculateGridScore(GridType gridType, int point)
    {
        Vector3 result = Vector3.zero;
        var grid = GridManager.AllActiveGrids[gridType];

        //int level = grid.level;
        //var effect = grid.effectType;
        int touchCount = grid.touchCount + 1;//预备步时算分数，需要多算一次踩的次数
        float gridScore;
        float effectNum;
        int gridTypeNum = gridMapGenerator.typeCount - 1;
        if (haveAddLevel)
        {
            var numVec = grid.TempCompute(Add_Level_Value);
            gridScore = numVec.x;
            effectNum = numVec.y;
        }
        else
        {
            gridScore = grid.GridScore;
            effectNum = grid.EffectNum;
        }
        switch (gridType)
        {
            case GridType.XuTai:
                result = XuTai(gridScore);
                break;
            case GridType.HolyMother:
                result = HolyMother(gridScore, effectNum, point);
                break;
            case GridType.QiQi:
                result = QiQi(gridScore, effectNum, point);
                break;
            //case GridType.XueMeng:
            //    result = XueMeng(gridScore,effectNum, point);
            //    break;
            case GridType.TaiYi:
                result = TaiYi(gridScore, effectNum, point);
                break;
            case GridType.LingShu:
                result = LingShu(gridScore, effectNum, point);
                break;
            case GridType.YiShu:
                result = YiShu(gridScore, effectNum);
                break;
            case GridType.YongDao:
                result = YongDao(gridScore, effectNum);
                break;
            case GridType.ChuJia:
                result = ChuJia(gridScore, effectNum, touchCount);
                break;
            case GridType.TaiQi:
                result = TaiQi(gridScore);
                break;
            case GridType.ShenDian:
                result = ShenDian(gridScore);
                break;
            case GridType.GongJi:
                result = GongJi(gridScore, effectNum, gridTypeNum);
                break;
            case GridType.ZuiYe:
                result = ZuiYe(gridScore, effectNum, touchCount);
                break;
            default:
                break;
        }
        return result;
    }
    #region 各种格子效果
    Vector3 XuTai(float gridScore)
    {
        float baseScore = gridScore + (have_AddGridValue ? Add_Grid_Value : 0);
        float power = 1;
        float totalScore = baseScore;
        return new Vector3(baseScore, power, totalScore);
    }
    Vector3 HolyMother(float gridScore, float Power, int point)
    {
        float baseScore = gridScore + (have_AddGridValue ? Add_Grid_Value : 0);
        float power = Power;
        float totalScore = baseScore;
        return new Vector3(baseScore, power, totalScore);
    }
    Vector3 QiQi(float gridScore, float Power, int point)
    {
        float baseScore = gridScore + (have_AddGridValue ? Add_Grid_Value : 0);
        float power;
        if (point % 2 == 1)
            power = Power;
        else
            power = 1;
        float totalScore = baseScore;
        return new Vector3(baseScore, power, totalScore);
    }
    //Vector3 XueMeng(int level, int point)
    //{
    //    float baseScore = level * 5 + 20 + (have_AddGridValue ? Add_Grid_Value : 0);
    //    float power;
    //    if (point % 2 == 0)
    //        power = 1.5f + 0.25f * level;
    //    else
    //        power = 1;
    //    float totalScore = baseScore * power;
    //    return new Vector3(baseScore, power, totalScore);
    //}
    Vector3 TaiYi(float gridScore, float Power, int point)
    {
        float baseScore = gridScore + (have_AddGridValue ? Add_Grid_Value : 0);
        float power;
        if (point == 1)
            power = Power;
        else
            power = 1;
        float totalScore = baseScore;
        return new Vector3(baseScore, power, totalScore);
    }
    Vector3 LingShu(float gridScore, float Power, int point)
    {
        float baseScore = gridScore + (have_AddGridValue ? Add_Grid_Value : 0);
        float power;
        if (point == 2)
            power = Power;
        else
            power = 1;
        float totalScore = baseScore;
        return new Vector3(baseScore, power, totalScore);
    }
    Vector3 YiShu(float gridScore, float maxAddCoins)
    {
        max_GridAddCoins = (int)maxAddCoins;
        float baseScore = gridScore + (have_AddGridValue ? Add_Grid_Value : 0);
        float power = 1;
        float totalScore = baseScore;
        return new Vector3(baseScore, power, totalScore);
    }
    Vector3 YongDao(float gridScore, float addScore)
    {
        float baseScore = gridScore + (have_AddGridValue ? Add_Grid_Value : 0);

        int steps = diceManager.currentRightMoveSteps;
        if (diceManager.preDir == Vector2.right)
            steps++;
        baseScore += steps * addScore;

        float power = 1;
        float totalScore = baseScore;
        return new Vector3(baseScore, power, totalScore);
    }
    Vector3 ChuJia(float gridScore, float effectNum, int touchCount)
    {
        float baseScore = gridScore * Mathf.Pow(effectNum, touchCount) + (have_AddGridValue ? Add_Grid_Value : 0);
        float power = 1;
        float totalScore = baseScore;
        return new Vector3(baseScore, power, totalScore);
    }
    Vector3 TaiQi(float gridScore)
    {
        float baseScore = gridScore + (have_AddGridValue ? Add_Grid_Value : 0);
        float power = 1;
        float totalScore = baseScore;
        return new Vector3(baseScore, power, totalScore);
    }
    Vector3 ShenDian(float gridScore)
    {
        float baseScore = gridScore + (have_AddGridValue ? Add_Grid_Value : 0);
        float power = 1;
        float totalScore = baseScore;
        return new Vector3(baseScore, power, totalScore);
    }
    Vector3 GongJi(float gridScore, float effectNum, int gridTypeNum)
    {
        float baseScore = gridScore * Mathf.Pow(effectNum, gridTypeNum) + (have_AddGridValue ? Add_Grid_Value : 0);
        float power = 1;
        float totalScore = baseScore;
        return new Vector3(baseScore, power, totalScore);
    }
    Vector3 ZuiYe(float gridScore, float percent, int touchCount)
    {
        float baseScore = gridScore + (have_AddGridValue ? Add_Grid_Value : 0);
        float power = 1;
        float totalScore;
        if (touchCount % 3 == 0)
        {
            totalScore = processManager.levelTargetScore * percent * 0.01f + baseScore;
            power = 0;
        }
        else
            totalScore = baseScore;
        return new Vector3(baseScore, power, totalScore);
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
                        result *= 0.8f;
                    }
                    break;
                case Debuff.AnXi:
                    if (restDays.Contains(date))
                    {
                        result *= 0.5f;
                    }
                    break;
                case Debuff.DuShenJiJia:
                    if (date % 2 == 1)
                    {
                        result *= 0.75f;
                    }
                    break;
                case Debuff.HuiYueLianJia:
                    if (date % 2 == 0)
                    {
                        result *= 0.65f;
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
                        result *= 0.8f;
                    }
                    break;
                case Debuff.ShuangShengKuiNongZhou:
                    if (point % 2 == 0)
                    {
                        result *= 0.8f;
                    }
                    break;
                case Debuff.JinShu:
                    if (point == 3)
                    {
                        result *= 0.6f;
                    }
                    break;
                case Debuff.YeGongYan:
                    if (gridDebuff == Debuff.YeGongYan)
                    {
                        result *= 0.44f;
                    }
                    break;
                default:
                    break;
            }
        }
        return result;
    }
}
