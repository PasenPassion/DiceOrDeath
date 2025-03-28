using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GridType
{
    None,
    Blue,
    Yellow
}
/// <summary>
/// 格子基类
/// </summary>
public class GridBase
{
    public static GridType gridType;//格子类型
    public static List<GridEffectType> effectTypes;//静态变量，跨场景保留效果
    public void AddEffect(GridEffectType effectType)
    {
        effectTypes.Add(effectType);
    }
    
}
public class BlueGrid : GridBase
{
    
}
public class YellowGrid : GridBase
{

}
