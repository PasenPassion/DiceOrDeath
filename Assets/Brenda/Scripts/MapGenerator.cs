using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    private const int TotalSteps = 21;
    private int[,] map;
    private List<Vector2Int> path = new List<Vector2Int>();
    private int xSteps, ySteps;
    private int rectCount = 0;
    private float gridSpacing = 1.0f;
    private Dictionary<int, GameObject> IntToObj = new Dictionary<int, GameObject>();
    private Dictionary<int, int> NeedCreate = new Dictionary<int, int>();

    void Start()
    {
        LoadPrefabs();
        GenerateMap();
        PrintNumericMap();
        InitializeMapData();
        ReplaceOnesWithGridTypes();
        PrintNumericMap();
        ShuffleGridTypes();
        PrintNumericMap();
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

    void InitializeMapData()
    {

        foreach (var kvp in GridManager.AllActiveGrids)
        {
            NeedCreate.Add(GetNeedCreateID(kvp.Key), (int)(kvp.Value.probability * path.Count));

        }
        foreach (var kvp in NeedCreate)
        {
            Debug.Log($"GridID: {kvp.Key}, Count: {kvp.Value}");
        }
        Debug.Log($"path.Count: {path.Count}");
    }

    void GenerateMap()
    {
        ySteps = UnityEngine.Random.Range(11, 13);
        xSteps = TotalSteps - ySteps;
        map = new int[ySteps + 1, xSteps + 1];

        int x = 0, y = 0;
        path.Add(new Vector2Int(x, y));
        map[y, x] = 1;

        while (x + y < TotalSteps)
        {
            if (rectCount < 2 && (x + y > TotalSteps / 3 || x + y > 2 * TotalSteps / 3))
            {
                if (GenerateRectangle(ref x, ref y))
                {
                    rectCount++;
                    continue;
                }
            }

            if (xSteps > 0 && ySteps > 0)
            {
                if (UnityEngine.Random.value < (float)ySteps / (xSteps + ySteps))
                {
                    y++; ySteps--;
                }
                else
                {
                    x++; xSteps--; 
                }
            }
            else if (xSteps > 0)
            {
                x++; xSteps--;
            }
            else
            {
                y++; ySteps--; 
            }

            path.Add(new Vector2Int(x, y));
            map[y, x] = 1;
        }
    }

    bool GenerateRectangle(ref int x, ref int y)
    {
        int[,] sizes = { { 2, 2 }, { 2, 3 }, { 3, 2 }, { 3, 3 } };
        int index = Random.Range(0, sizes.GetLength(0));
        int rectWidth = sizes[index, 0], rectHeight = sizes[index, 1];

        if (x + rectWidth >= map.GetLength(1) || y + rectHeight >= map.GetLength(0)) return false;

        for (int i = 0; i < rectHeight; i++)
            for (int j = 0; j < rectWidth; j++)
            {
                map[y + i, x + j] = 1;
                path.Add(new Vector2Int(x + j, y + i));
            }

        x += rectWidth - 1;
        y += rectHeight - 1;
        xSteps -= (rectWidth - 1);
        ySteps -= (rectHeight - 1);
        return true;
    }

    void ReplaceOnesWithGridTypes()
    {
        int Num=0;
        for(int i = 0;i < NeedCreate.Count; i++)
        {
            for(int j = 0; j < NeedCreate.ElementAt(i).Value; j++)
            {
                map[path[Num].y, path[Num].x] = NeedCreate.ElementAt(i).Key;
                Num++;
            }
        }
    }

    void ShuffleGridTypes()
    {
        List<Vector2Int> occupiedPositions = new List<Vector2Int>();

        for (int i = 0; i < map.GetLength(0); i++)
        {
            for (int j = 0; j < map.GetLength(1); j++)
            {
                if (map[i, j] != 0)
                    occupiedPositions.Add(new Vector2Int(i, j));
            }
        }

        for (int i = occupiedPositions.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            Vector2Int pos1 = occupiedPositions[i];
            Vector2Int pos2 = occupiedPositions[j];

            int temp = map[pos1.x, pos1.y];
            map[pos1.x, pos1.y] = map[pos2.x, pos2.y];
            map[pos2.x, pos2.y] = temp;
        }
    }
    void InstantiateGridObjects()
    {
        for (int i = 0; i < map.GetLength(0); i++)
        {
            for (int j = 0; j < map.GetLength(1); j++)
            {
                if (map[i, j] == 0) continue;

                Vector3 position = new Vector3(j * gridSpacing, 0, -i * gridSpacing);
                if (IntToObj.ContainsKey(map[i, j]))
                {
                    GameObject gridObject = Instantiate(IntToObj[map[i, j]], position, Quaternion.identity);

                    GridPostCard postCard = gridObject.GetComponent<GridPostCard>();
                    if (postCard != null)
                    {
                        postCard.Setup(new Vector2Int(j, i), map[i, j]);
                    }
                    else
                    {
                        Debug.LogWarning($"GridPostCard script missing on {gridObject.name}");
                    }
                }
            }
        }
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
    void PrintNumericMap()
    {
        string output = "";
        for (int i = 0; i < map.GetLength(0); i++)
        {
            for (int j = 0; j < map.GetLength(1); j++)
            {
                output += map[i, j] + " ";  // 直接打印数字
            }
            output += "\n";
        }
        Debug.Log(output);
    }
}
