using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 格子管理器
/// </summary>
public class GridManager : MonoBehaviour
{
    public Dictionary<GridType, GridBase> AllGrids = new();
    public void AddEffect(GridType gridType, GridEffectType effect)
    {
        AllGrids[gridType].AddEffect(effect);
    }
}
