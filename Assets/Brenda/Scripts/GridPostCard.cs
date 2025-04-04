using UnityEngine;

public class GridPostCard : MonoBehaviour
{
    public Vector2Int gridPosition;
    public int gridType;
    public void Setup(Vector2Int position, int type)
    {
        gridPosition = position;
        gridType = type;
        Debug.Log($"GridPostCard Initialized at {gridPosition} with Type {gridType}");
    }

    /// <summary>
    /// 判断目标坐标是否有地块
    /// </summary>
    public bool HasTileAt(Vector2Int targetPosition)
    {
        if (GridMapGenerator.Instance == null)
        {
            Debug.LogWarning("GridMapGenerator instance not found!");
            return false;
        }

        return GridMapGenerator.Instance.HasTileAtPosition(targetPosition);
    }
}
