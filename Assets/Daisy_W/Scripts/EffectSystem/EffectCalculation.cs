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

    [Tooltip("�Ƿ�����һ��÷ַ����ӳ�Ч��")]
    bool have_NextMultiply_Effect = false;
    float NextMultiply_Value = 0;
    bool isNextSide = false;
    [Tooltip("�Ƿ��е÷ַ����ӳ�Ч��")]
    bool have_Multiply_Effect = false;
    float Multiply_Value = 0;

    [Tooltip("�Ƿ��и��ӵ׷ּӳ�Ч��")]
    bool have_AddGridValue = false;
    float Add_Grid_Value = 0;

    int max_GridAddCoins = 5;
    int current_GridAddCoins = 0;
    int max_DiceAddCoins = 5;
    int current_DiceAddCoins = 0;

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
    /// ��������Ч��
    /// </summary>
    /// <param name="dice">������</param>
    /// <param name="coordinate">����</param>
    public Vector3 CalculateFinalEffect(DiceBase dice, Vector2Int coordinate)
    {
        Vector3 scoreVec = Vector3.zero;//xΪ������yΪ���ӷ�����zΪ�ܷ�
        float result = 0;

        have_AddGridValue = false;
        if (have_NextMultiply_Effect)
            isNextSide = true;

        var addMode = dice.AddMode;
        var points = dice.Points;


        Vector3 tempVec;
        switch (addMode)
        {
            //�ϲ�����ʱ��Ҫ�ֿ���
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

        //�ֵܷ���Ч��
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
    /// �ƶ�����Ҫ�ӵ�Ч������ʵ�ʼӷ���ǰִ��
    /// </summary>
    /// <param name="dice"></param>
    /// <param name="coordinate"></param>
    public void EffectAfterMoveComplete(DiceBase dice, Vector2Int coordinate)
    {
        //ӡ�¼ӽ��
        var seal = dice.Seal;
        if (seal == Seal.CoinAdd2 && current_DiceAddCoins < max_DiceAddCoins)
        {
            current_DiceAddCoins += 1;
            processManager.ChangeCoinsNumber(1);
        }
        //ӡ����һ��ӷ�
        else if (seal == Seal.NextMultiply3)
        {
            NextMultiply_Value = 3;
            have_NextMultiply_Effect = true;
        }

        //��ҵؿ�ӽ��
        GridType gridType = GridType.XuTai;
        if (grids.ContainsKey(coordinate))
        {
            gridType = grids[coordinate];
        }
        if (gridType == GridType.YiShu && current_GridAddCoins < max_GridAddCoins)
        {
            current_GridAddCoins += 1;
            processManager.ChangeCoinsNumber(1);
        }

        //���¼��ؿ�Ч�����ܷ�
        var grid = gridMapGenerator.tileInstances[coordinate];
        Debuff gridDebuff = grid.debuff;
        if (gridDebuff == Debuff.FuDuJi && processManager.currentGridDiceDebuff == Debuff.FuDuJi)
        {
            processManager.currentScore *= 0.9f;
        }

        // ������һ���ּܷӷ�Ч��buff
        if (have_NextMultiply_Effect && isNextSide)
        {
            isNextSide = false;
            have_NextMultiply_Effect = false;
        }
    }
    /// <summary>
    /// ���㵥�����ӵ�����Ч��
    /// ����ֵ���ؿ�������������ʣ��ܷ֣�
    /// </summary>
    Vector3 CalculateSingleDicePointEffect(DiceBase dice, int point, Vector2Int coordinate)
    {
        float result = 0;
        int diceScore = 0;
        Vector3 gridScore;

        //�������ӷ���(�еĿ��ܶԸ��ӷ�����Ӱ��)
        diceScore = CalculateDiceScore(dice, point);

        //ͨ�������ȡ��������
        GridType gridType = GridType.XuTai;
        if (grids.ContainsKey(coordinate))
        {
            gridType = grids[coordinate];
        }
        //����ӷ���
        gridScore = CalculateGridScore(gridType, point);
        //result = gridScore.z;
        ////���г��������
        //if (gridType == GridType.TaiQi)
        //{
        //    result = gridScore;
        //    return new Vector3(1, gridScore, result);
        //}

        //���������*���ӵ÷�
        result = diceScore * gridScore.z;

        //��������debuffЧ��
        result = CalculateDateDebuff(result);
        //����ؿ�����debuffЧ��
        var grid = gridMapGenerator.tileInstances[coordinate];
        Debuff gridDebuff = grid.debuff;
        result = CalculateGridDiceDebuff(point, gridDebuff, result);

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
                {
                    have_Multiply_Effect = true;
                    Multiply_Value = 2;
                }
                break;
            case DiceMaterial.PointAdd2:
                {
                    result += 2;
                }
                break;
            case DiceMaterial.GridAdd40:
                {
                    Add_Grid_Value = 50;
                    have_AddGridValue = true;
                }
                break;
            default:
                break;
        }
        return result;

    }
    Vector3 CalculateGridScore(GridType gridType, int point)
    {
        Vector3 result = Vector3.zero;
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
    #region ���ָ���Ч��
    Vector3 XuTai(int level)
    {
        float baseScore = level * 5 + 10 + (have_AddGridValue ? Add_Grid_Value : 0);
        float power = 1;
        float totalScore = baseScore * power;
        return new Vector3(baseScore, power, totalScore);
    }
    Vector3 HolyMother(int level, int point)
    {
        float baseScore = level * 5 + 25 + (have_AddGridValue ? Add_Grid_Value : 0);
        float power = point * (level * 0.1f + 0.6f);
        float totalScore = baseScore * power;
        return new Vector3(baseScore, power, totalScore);
    }
    Vector3 QiQi(int level, int point)
    {
        float baseScore = level * 5 + 25 + (have_AddGridValue ? Add_Grid_Value : 0);
        float power;
        if (point % 2 == 1)
            power = 1.65f + 0.35f * level;
        else
            power = 1;
        float totalScore = baseScore * power;
        return new Vector3(baseScore, power, totalScore);
    }
    Vector3 XueMeng(int level, int point)
    {
        float baseScore = level * 5 + 25 + (have_AddGridValue ? Add_Grid_Value : 0);
        float power;
        if (point % 2 == 0)
            power = 1.65f + 0.35f * level;
        else
            power = 1;
        float totalScore = baseScore * power;
        return new Vector3(baseScore, power, totalScore);
    }
    Vector3 TaiYi(int level, int point)
    {
        float baseScore = level * 5 + 25 + (have_AddGridValue ? Add_Grid_Value : 0);
        float power;
        if (point == 1)
            power = 1.5f + 0.5f * level;
        else
            power = 1;
        float totalScore = baseScore * power;
        return new Vector3(baseScore, power, totalScore);
    }
    Vector3 LingShu(int level, int point)
    {
        float baseScore = level * 5 + 25 + (have_AddGridValue ? Add_Grid_Value : 0);
        float power;
        if (point == 2)
            power = 1.5f + 0.5f * level;
        else
            power = 1;
        float totalScore = baseScore * power;
        return new Vector3(baseScore, power, totalScore);
    }
    Vector3 YiShu(int level)
    {
        max_GridAddCoins = level + 4;

        float baseScore = level * 5 + 10 + (have_AddGridValue ? Add_Grid_Value : 0);
        float power = 1;
        float totalScore = baseScore * power;
        return new Vector3(baseScore, power, totalScore);
    }
    Vector3 YongDao(int level)
    {

        int steps = diceManager.currentRightMoveSteps;
        if (diceManager.preDir == Vector2.right)
            steps++;
        float baseScore = steps * (30 + level * 10) + (have_AddGridValue ? Add_Grid_Value : 0);

        float power = 1;
        float totalScore = baseScore * power;
        return new Vector3(baseScore, power, totalScore);
    }
    Vector3 ChuJia(int level, int touchCount)
    {
        float baseScore = level * 5f + 10 + (have_AddGridValue ? Add_Grid_Value : 0);
        float power = Mathf.Pow(1.5f, touchCount);
        float totalScore = baseScore * power;
        return new Vector3(baseScore, power, totalScore);
    }
    Vector3 TaiQi(int level)
    {
        float baseScore = level * 30 + (have_AddGridValue ? Add_Grid_Value : 0);
        float power = 1;
        float totalScore = baseScore * power;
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
