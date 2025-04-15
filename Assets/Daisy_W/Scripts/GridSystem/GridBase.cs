using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GridType
{
    XuTai,//原生
    HolyMother,//圣母
    QiQi,//偏心
    XueMeng,
    TaiYi,//专一
    LingShu,
    YiShu,//金币
    YongDao,//机制1
    ChuJia,//机制2
    TaiQi,//机制3
}
//TODO:没用了的效果类型，删掉
public enum GridEffectType
{
    None,//无效果或只有一种效果
    PartialOddAdd,//偏心奇数格子加分
    PartialEvenAdd,//偏心偶数格子加分
    Devoted_1Add,//专一点数为1加分
    Devoted_2Add//专一点数为2加分
}
/// <summary>
/// 格子基类
/// </summary>
public class GridBase
{
    public GridType gridType { get; set; }//格子类型
    public string Name { get; set; }
    public bool isActivated { get; set; } = false;//格子是否激活
    //TODO:没用的属性，可删
    public GridEffectType effectType { get; set; }//效果，只有一种
    public int level { get; set; } = 1;//格子等级
    public float probability { get; set; } = 0.1f;//格子触发概率
    public int touchCount { get; set; } = 0;//一关内格子被触碰次数
    public List<string> Effect { get; set; }
    public int N { get; set; } = 2;
    public string CurrentEffect { get; set; }
    public int Cost { get; set; }
   public int IntType { get; set; }
    public static GridBase NativeGrid;
    public static GridBase HolyMotherGrid;
    public static GridBase PartialGrid;
    public static GridBase DevotedGrid;
    public static GridBase CoinGrid;
    public static GridBase Mechanism1Grid;
    public static GridBase Mechanism2Grid;
    public static GridBase Mechanism3Grid;
    /// <summary>
    /// 构造函数，初始化实例，在格子被激活后调用
    /// </summary>
    /// <param name="gridType">格子类型</param>
    /// <param name="isActivated">是否激活</param>
    /// <param name="effectType">效果类型，只有一种效果就用None</param>
    /// <param name="probability">刷出概率</param>
    public GridBase(GridType gridType, string Name,bool isActivated, GridEffectType effectType, float probability, List<string> Effect, int Cost, int intType)
    {
        this.gridType = gridType;
        this.Name = Name;
        this.isActivated = isActivated;
        this.effectType = effectType;
        this.level = 1;//默认等级为1
        this.probability = probability;
        this.touchCount = 0;
        this.Effect = Effect;
        this.CurrentEffect = Effect[0];
        this.Cost = Cost;
        this.IntType = intType;
    }

}
//public class BlueGrid : GridBase
//{

//}
//public class BlueGrid : GridBase
//{
//    public override GridType gridType { get; set; } = GridType.Blue;
//    public override List<GridEffectType> effectTypes { get; set; } = new List<GridEffectType>(){GridEffectType.BlueGridEffect};
//}
//public class YellowGrid : GridBase
//{

//}
