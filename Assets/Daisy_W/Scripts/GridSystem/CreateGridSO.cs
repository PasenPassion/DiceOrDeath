using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New GridSO", menuName = "Grid System/GridSO", order = 0)]
public class CreateGridSO : ScriptableObject
{
    public GridType gridType;//格子类型
    public string Name;
    public bool isActivated = false;//格子是否激活
    public int level = 1;//格子等级
    public float probability = 0.15f;//格子触发概率
    public int touchCount = 0;//一关内格子被触碰次数
    public List<string> Effect;
    public int N = 2;//单次构筑内点了几次升级
    public string CurrentEffect;
    public int Cost;
    public int IntType;//类型的整数值（从1开始）
}
