using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GridMapGenerator : MonoBehaviour
{
    ProcessManager processManager;
    ProcessState nextState;

    private int xSteps, ySteps;
    int targetSteps = 21; // 总步数
    private int[,] grid; // 地图网格
    private bool isFirstTime = true;
    private float gridSpacing = 1.0f;
    private Dictionary<int, GameObject> IntToObj = new Dictionary<int, GameObject>();
    private Dictionary<int, int> NeedCreate = new Dictionary<int, int>();
    private List<Vector2Int> rectSizes = new List<Vector2Int> {
        new Vector2Int(3,3), new Vector2Int(3,4),new Vector2Int(2,4),new Vector2Int(2,3)
    };
    List<Vector2Int> occupiedPositions = new List<Vector2Int>();
    public static GridMapGenerator Instance;

    void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        processManager = FindObjectOfType<ProcessManager>();
    }
    public void StartGenerate(ProcessState nextState)
    {
        LoadPrefabs();
        GenerateMap();
        PrintGrid();
        InitializeMapData();
        ReplaceOnesWithGridTypes();
        PrintGrid();
        ShuffleGridTypes();
        PrintGrid();
        InstantiateGridObjects();
    }
    void LoadPrefabs()
    {
        IntToObj.Add(1, Resources.Load<GameObject>("Prefabs/Grids/Native"));
        IntToObj.Add(2, Resources.Load<GameObject>("Prefabs/Grids/HolyMother"));
        IntToObj.Add(3, Resources.Load<GameObject>("Prefabs/Grids/Partial"));
        IntToObj.Add(4, Resources.Load<GameObject>("Prefabs/Grids/Devoted"));
        IntToObj.Add(5, Resources.Load<GameObject>("Prefabs/Grids/Coin"));
        IntToObj.Add(6, Resources.Load<GameObject>("Prefabs/Grids/Mechanism_1"));
        IntToObj.Add(7, Resources.Load<GameObject>("Prefabs/Grids/Mechanism_2"));
        IntToObj.Add(8, Resources.Load<GameObject>("Prefabs/Grids/Mechanism_3"));
    }
    void GenerateMap()
    {
        ySteps = UnityEngine.Random.Range(10, 12);
        xSteps = targetSteps - ySteps;
        grid = new int[ySteps + 1, xSteps + 1]; // 确保不会越界

        Vector2Int finalStartPos = new Vector2Int(0, 0);
        Vector2Int startPos = new Vector2Int(0, 0);
        Vector2Int endPos = startPos;
        if (isFirstTime)
        {
            Vector2Int rectSize = new Vector2Int(2, 2);
            endPos = new Vector2Int(xSteps, ySteps);
            finalStartPos = new Vector2Int(xSteps - rectSize.x + 1, ySteps - rectSize.y + 1);
            FillRectangle(finalStartPos, endPos);
            isFirstTime = false;
        }

        endPos = startPos;
        while (endPos.x < finalStartPos.x && endPos.y < finalStartPos.y)
        {
            Vector2Int rectSize = rectSizes[UnityEngine.Random.Range(0, rectSizes.Count)];

            // **防止越界**
            endPos = new Vector2Int(startPos.y + rectSize.y - 1, startPos.x + rectSize.x - 1);
            endPos.y = Mathf.Min(endPos.y, ySteps);
            endPos.x = Mathf.Min(endPos.x, xSteps);
            FillRectangle(startPos, endPos);

            // **更新下一块矩形的起点**
            startPos = FindNextPosition(startPos, endPos);
        }
        if (endPos.x >= finalStartPos.x && endPos.y < finalStartPos.y)
        {
            startPos = endPos;
            if (endPos.x < xSteps)
            {
                endPos.x += 1;
            }
            else
            {
                endPos.x = xSteps;
            }
            endPos.y = finalStartPos.y;
            FillRectangle(startPos, endPos);
        }
        else if (endPos.x < finalStartPos.x && endPos.y >= finalStartPos.y)
        {
            startPos = endPos;
            if (endPos.y < ySteps)
            {
                endPos.y += 1;
            }
            else
            {
                endPos.y = ySteps;
            }
            endPos.x = finalStartPos.x;
            FillRectangle(startPos, endPos);
        }

    }

    Vector2Int FindNextPosition(Vector2Int startPos, Vector2Int endPos)
    {
        int newX = UnityEngine.Random.Range(startPos.x + 1, endPos.x + 1);
        int newY = UnityEngine.Random.Range(startPos.y + 1, endPos.y + 1);
        return new Vector2Int(newX, newY);
    }

    // **填充矩形**
    void FillRectangle(Vector2Int start, Vector2Int endPos)
    {
        for (int i = start.x; i <= endPos.x; i++)
        {
            for (int j = start.y; j <= endPos.y; j++)
            {
                grid[j, i] = 1; // 确保按照[y, x]的顺序填充
            }
        }

    }
    void InitializeMapData()
    {
        for (int i = 0; i < grid.GetLength(0); i++)
        {
            for (int j = 0; j < grid.GetLength(1); j++)
            {
                if (grid[i, j] != 0)
                    occupiedPositions.Add(new Vector2Int(i, j));
            }
        }
        Debug.Log("path: " + occupiedPositions.Count);
        foreach (var kvp in GridManager.AllActiveGrids)
        {
            NeedCreate.Add(GetNeedCreateID(kvp.Key), (int)(kvp.Value.probability * occupiedPositions.Count));

        }
        foreach (var kvp in NeedCreate)
        {
            Debug.Log($"GridID: {kvp.Key}, Count: {kvp.Value}");
        }
    }
    void ReplaceOnesWithGridTypes()
    {
        int Num = 0;
        for (int i = 0; i < NeedCreate.Count; i++)
        {
            for (int j = 0; j < NeedCreate.ElementAt(i).Value; j++)
            {
                grid[occupiedPositions[Num].x, occupiedPositions[Num].y] = NeedCreate.ElementAt(i).Key;
                Num++;
            }
        }
    }

    void ShuffleGridTypes()
    {

        for (int i = occupiedPositions.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            Vector2Int pos1 = occupiedPositions[i];
            Vector2Int pos2 = occupiedPositions[j];

            int temp = grid[pos1.x, pos1.y];
            grid[pos1.x, pos1.y] = grid[pos2.x, pos2.y];
            grid[pos2.x, pos2.y] = temp;
        }
    }
    void InstantiateGridObjects()
    {
        for (int i = 0; i < grid.GetLength(0); i++)
        {
            for (int j = 0; j < grid.GetLength(1); j++)
            {
                if (grid[i, j] == 0) continue;

                Vector3 position = new Vector3(j * gridSpacing, 0, -i * gridSpacing);
                if (IntToObj.ContainsKey(grid[i, j]))
                {
                    GameObject gridObject = Instantiate(IntToObj[grid[i, j]], position, Quaternion.identity, this.transform);

                    GridPostCard postCard = gridObject.GetComponent<GridPostCard>();
                    if (postCard != null)
                    {
                        postCard.Setup(new Vector2Int(j, i), grid[i, j]);
                    }
                    else
                    {
                        Debug.LogWarning($"GridPostCard script missing on {gridObject.name}");
                    }
                }
            }
        }
    }
    public bool HasTileAtPosition(Vector2Int pos)
    {
        if (grid == null) return false;

        int height = grid.GetLength(0);
        int width = grid.GetLength(1);

        if (pos.x < 0 || pos.x >= width || pos.y < 0 || pos.y >= height)
            return false;

        return grid[pos.y, pos.x] != 0; // 注意：grid[y, x] 存储顺序
    }
    int GetNeedCreateID(GridType type)
    {
        switch (type)
        {
            case GridType.Native:
                return 1;
            case GridType.HolyMother:
                return 2;
            case GridType.Partial:
                return 3;
            case GridType.Devoted:
                return 4;
            case GridType.Coin:
                return 5;
            case GridType.Mechanism_1:
                return 6;
            case GridType.Mechanism_2:
                return 7;
            case GridType.Mechanism_3:
                return 8;
            default: return 0;
        }
    }
    void PrintGrid()
    {
        string output = "";
        for (int i = 0; i <= ySteps; i++)
        {
            for (int j = 0; j <= xSteps; j++)
            {
                output += grid[i, j] + " ";
            }
            output += "\n";
        }
        Debug.Log(output);
    }
    //TODO: 地块生成完成后调用该函数，改变游戏状态
    void OnGenerateComplete()
    {
        processManager.changeState(nextState, ProcessState.None);
    }
}
