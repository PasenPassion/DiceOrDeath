using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// 格子管理器
/// </summary>
public class GridManager : MonoBehaviour
{
    public static Dictionary<GridType, GridBase> AllActiveGrids = new();
    public void Start()
    {
        //新关卡开启时重置格子的触摸次数
        foreach (var grid in AllActiveGrids)
        {
            grid.Value.touchCount = 0;
        }
        //初始化需要被激活的格子，使其变成静态实例（在格子被激活时调用）
        //GridBase.NativeGrid = new GridBase(GridType.Native, false, GridEffectType.None, 0.8f);
        //添加到字典中
        //AllActiveGrids.Add(GridType.Native, GridBase.NativeGrid);
    }
    public void AddEffect(GridType gridType, GridEffectType effect)
    {
        AllActiveGrids[gridType].effectType = effect;
    }
}
