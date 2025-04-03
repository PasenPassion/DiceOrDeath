using UnityEngine;

public class GridPostCard : MonoBehaviour
{
    private Vector2Int gridPosition;
    private int gridType;

    public void Setup(Vector2Int position, int type)
    {
        gridPosition = position;
        gridType = type;

        Debug.Log($"GridPostCard Initialized at {gridPosition} with Type {gridType}");
    }
}
