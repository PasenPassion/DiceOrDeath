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
    public int Cost=10;
    public int IntType;//类型的整数值（从1开始）
    public float a;  //计算分数的level系数
    public int b;    //计算分数
    public float c;   //计算效果的level系数
    public float d;   //计算效果
    public float GridScore;
    public float nextScore;
    public float EffectNum;
    public string EffectTemplate;
    public Sprite sprite;
    public Vector2 TempCompute(int tmp)
    {
        float tmpGridScore = a * (level+tmp) + b;
        float tmpEffectNum = c * (level + tmp) + d;
        Vector2 tmpTempCompute = new Vector2(tmpGridScore, tmpEffectNum);
        return tmpTempCompute;
    }
    public void Compute(int level)
    {
        GridScore= a * level + b ;
        EffectNum = c * level + d;
        nextScore = a * (level + 1) + b;
    }
    public void ComputeCost()
    {
        if (!this.isActivated)
        {
            if (this.gridType.Equals(GridType.XuTai))
            {
                this.Cost = 0;
            }
            else
            {
                this.Cost = 10;
            }
        }
        else
        {
            if (this.gridType.Equals(GridType.TaiQi))
            {
                this.Cost = 4;
            }
            else
            {
                this.Cost = this.N + 4;
            }
        }
    }
    public void ResetValue(string Name,bool isActivated, int level, float probability, int touchCount, int N, string EffectTemplate)
    {
        this.Name = Name;
        this.isActivated = isActivated;
        this.level = level;
        this.probability = probability;
        this.touchCount = touchCount;
        this.N = N;
        this.EffectTemplate = EffectTemplate;
        this.Cost = 10;
    }
}
