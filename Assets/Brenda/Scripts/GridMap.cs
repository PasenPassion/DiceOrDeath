using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GridMap : MonoBehaviour
{
    public ProcessManager processManager;
    public ProcessState nextState;
    public GridMapGenerator gridMapGenerator;
    public int[,] grid; // 地图网格，先行再列
    public List<Vector2Int> occupiedPositions = new List<Vector2Int>();
    private int xSteps, ySteps;
    int targetSteps = 21; // 总步数
    private bool isFirstTime = true;
    private Dictionary<int, int> NeedCreate = new Dictionary<int, int>();
    private List<Vector2Int> rectSizes = new List<Vector2Int> {
        new Vector2Int(3,3), new Vector2Int(3,4),new Vector2Int(2,4),new Vector2Int(2,3)
    };
    bool isFirst=true;
    public void Start()
    {
        processManager = ProcessManager.Instance;
        NeedCreate.Clear();
        if (!processManager.isNewGame)
        {
            processManager.changeState(ProcessState.GenerateMap, ProcessState.GameStart);
        }
    }
    public void StartGenerate(ProcessState nextState)  //在需要生成地图时调用这个函数，执行生成地图的逻辑
    {
        this.nextState = nextState;
        if (GridManager.isXinShou&&isFirst) { XinShouGenerator();isFirst = false; }
        else
        {
            GenerateMap();
            InitializeMapData();
            ReplaceOnesWithGridTypes();
            ShuffleGridTypes();
        }
        PrintGrid();
        gridMapGenerator.InstantiateGridObjects();
    }
    public void XinShouGenerator()
    {
        grid = new int[13, 10]
        {
            { 1,1,0,0,0,0,0,0,0,0},
            { 1,1,4,0,0,0,0,0,0,0},
            { 0,4,4,1,0,0,0,0,0,0},
            { 0,0,1,1,1,0,0,0,0,0},
            { 0,0,1,4,4,0,0,0,0,0},
            { 0,0,4,1,1,1,0,0,0,0},
            { 0,0,0,1,1,4,0,0,0,0},
            { 0,0,0,0,4,1,0,0,0,0},
            { 0,0,0,0,0,1,4,0,0,0},
            { 0,0,0,0,0,1,1,4,0,0},
            { 0,0,0,0,0,0,1,1,1,0},
            { 0,0,0,0,0,0,0,1,4,0},
            { 0,0,0,0,0,0,0,0,4,1},
        };
        for (int i = 0; i < grid.GetLength(0); i++)
        {
            for (int j = 0; j < grid.GetLength(1); j++)
            {
                if (grid[i, j] != 0)
                    occupiedPositions.Add(new Vector2Int(i, j));
            }
        }
    }
    void GenerateMap()
    {
        ySteps = UnityEngine.Random.Range(11, 14);
        xSteps = targetSteps - ySteps;
        grid = new int[ySteps + 1, xSteps + 1];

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
            endPos = new Vector2Int(startPos.x + rectSize.x - 1, startPos.y + rectSize.y - 1);
            endPos.y = Mathf.Min(endPos.y, finalStartPos.y);
            endPos.x = Mathf.Min(endPos.x, finalStartPos.x);
            FillRectangle(startPos, endPos);
            startPos = FindNextPosition(startPos, endPos);
        }

        if (endPos.x >= finalStartPos.x && endPos.y < finalStartPos.y)
        {
            startPos = endPos;
            //endPos.x = Mathf.Min(endPos.x + 1, xSteps);
            //endPos.x = finalStartPos.x;
            endPos.y = finalStartPos.y;
            FillRectangle(startPos, endPos);
        }
        else if (endPos.x < finalStartPos.x && endPos.y >= finalStartPos.y)
        {
            startPos = endPos;
            //endPos.y = Mathf.Min(endPos.y + 1, ySteps);
            endPos.x = finalStartPos.x;
            //endPos.y = finalStartPos.y;
            FillRectangle(startPos, endPos);
        }
    }

    Vector2Int FindNextPosition(Vector2Int startPos, Vector2Int endPos)
    {
        int newX = UnityEngine.Random.Range(startPos.x + 1, endPos.x + 1);
        int newY = UnityEngine.Random.Range(startPos.y + 1, endPos.y + 1);
        return new Vector2Int(newX, newY);
    }

    void FillRectangle(Vector2Int start, Vector2Int endPos)
    {
        for (int i = start.x; i <= endPos.x; i++)
        {
            for (int j = start.y; j <= endPos.y; j++)
            {
                grid[j, i] = 1;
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
        int Total = 0;
        foreach (var kvp in GridManager.AllActiveGrids)
        {
            int GridCount = (int)(kvp.Value.probability * occupiedPositions.Count);
            if (NeedCreate.ContainsKey(kvp.Value.IntType))
                NeedCreate[kvp.Value.IntType] = GridCount;
            else
                NeedCreate.Add(kvp.Value.IntType, GridCount);
            Total += GridCount;
            NeedCreate[1] = occupiedPositions.Count - Total;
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
        // 保证起始格是原始地块
        grid[0, 0] = 1;
    }
    void PrintGrid()
    {
        string output = "";
        for (int i = 0; i <= ySteps; i++)
        {
            //显示每一行
            for (int j = 0; j <= xSteps; j++)
            {
                output += grid[i, j] + " ";
            }
            output += "\n";
        }
        Debug.Log(output);
    }
}
