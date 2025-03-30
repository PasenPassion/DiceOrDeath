using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GridType
{
    Native,//原生
    HolyMother,//圣母
    Partial,//偏心
    Devoted,//专一
    Coin,//金币
    Mechanism_1,//机制1
    Mechanism_2,//机制2
    Mechanism_3,//机制3
}
/// <summary>
/// 格子基类
/// </summary>
public class GridBase
{
    public GridType gridType { get; set; }//格子类型
    public bool isActivated { get; set; } = false;//格子是否激活
    public GridEffectType effectType { get; set; }//效果，只有一种
    public int level { get; set; } = 1;//格子等级
    public float probability { get; set; } = 0.1f;//格子触发概率
    public int touchCount { get; set; } = 0;//一关内格子被触碰次数
    public static GridBase NativeGrid;
    //构造函数，初始化实例，在格子被激活后调用
    public GridBase(GridType gridType, bool isActivated, GridEffectType effectType, float probability)
    {
        this.gridType = gridType;
        this.isActivated = isActivated;
        this.effectType = effectType;
        this.level = 1;//默认等级为1
        this.probability = probability;
        this.touchCount = 0;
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
