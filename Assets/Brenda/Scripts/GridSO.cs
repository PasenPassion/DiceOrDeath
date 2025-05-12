using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New GridSO", menuName = "Grid System/GridSO", order = 0)]
public class GridSO : ScriptableObject
{
    public GridType gridType;//格子类型
    public string Name;
    public bool isActivated = false;//格子是否激活
    public int level = 1;//格子等级
    public float probability = 0.15f;//格子触发概率
    public int touchCount = 0;//一关内格子被触碰次数
    public int N = 2;//单次构筑内点了几次升级
    public string CurrentEffect;
    public int Cost;
    public int IntType;//类型的整数值（从1开始）
    public float a;
    public int b;
    public float c;
    public float d;
    public float GridScore;
    public string EffectTemplate;
    public Sprite sprite;
    //更新基础分值
    public float ComputeGridScore(int level)
    {
        return a * level + b ;
    }
    //更新详情描述
    public float ComputePow(int level)
    {
        return c * level + d;
    }
    public void ResetValue(bool isActivated, int level, float probability, int touchCount, int N, string CurrentEffect, int Cost, float GridScore)
    {
        this.isActivated = isActivated;
        this.level = level;
        this.probability = probability;
        this.touchCount = touchCount;
        this.N = N;
        this.CurrentEffect = CurrentEffect;
        this.Cost = Cost;
        this.GridScore= GridScore;
    }
}
