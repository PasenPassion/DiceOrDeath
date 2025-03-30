using Daisy.DiceSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectCalculation : MonoBehaviour
{
    ProcessManager processManager;
    bool have_NextMultiply3_Effect = false;
    float Multiply_Value = 0;

    //从地图类获取格子类型
    Dictionary<Vector2Int, GridType> grids;


    void Start()
    {
        processManager = FindObjectOfType<ProcessManager>();
    }
    /// <summary>
    /// 计算效果
    /// </summary>
    /// <param name="dice">骰子面</param>
    /// <param name="coordinate">坐标</param>
    public float CalculateEffect(DiceBase dice, Vector2Int coordinate)
    {
        float result = 0;
        float diceScore = 0, gridScore = 0;

        diceScore = CalculateDiceScore(dice);

        //通过坐标获取格子类型
        GridType gridType = GridType.Native;
        if (grids.ContainsKey(coordinate))
        {
            gridType = grids[coordinate];

        }
        gridScore = CalculateGridScore(gridType);

        //先列出特殊情况
        if (gridType == GridType.Mechanism_3)
        {
            result = gridScore;
            return result;
        }
        //最后再算得分
        result = diceScore * gridScore;
        return result;
    }

    float CalculateDiceScore(DiceBase dice)
    {
        float result = 0;
        var addMode = dice.AddMode;
        var points = dice.Points;
        switch (addMode)
        {
            case PointAddMode.Coexist:

                break;
            case PointAddMode.None:

                break;
            default:
                break;
        }
        return result;

    }
    float CalculateGridScore(GridType gridType)
    {
        float result = 0;

        //TODO:调用格子不同效果的计算方法
        switch (gridType)
        {
            case GridType.Native:
                result = 1;
                break;

            default:
                break;
        }
        return result;
    }

}
