using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GridMapGenerator : MonoBehaviour
{
    ProcessManager processManager;
    ProcessState nextState;
    public Dictionary<Vector2Int, GridType> grids = new Dictionary<Vector2Int, GridType>();
    private int xSteps, ySteps;
    int targetSteps = 21; // 总步数
    private int[,] grid; // 地图网格，先行再列
    private bool isFirstTime = true;
    public float gridSpacing = 1.0f;
    public static Dictionary<int, GameObject> IntToObj = new Dictionary<int, GameObject>();
    private Dictionary<int, int> NeedCreate = new Dictionary<int, int>();
    private List<Vector2Int> rectSizes = new List<Vector2Int> {
        new Vector2Int(3,3), new Vector2Int(3,4),new Vector2Int(2,4),new Vector2Int(2,3)
    };
    List<Vector2Int> occupiedPositions = new List<Vector2Int>();
    int CoinNumber = 4;
    List<Vector2Int> selectedPositions = new List<Vector2Int>();
    public GameObject CoinPrefab;
    Dictionary<Vector2Int, GameObject> tileInstances = new Dictionary<Vector2Int, GameObject>(); // 用于查找tile上金币
    [Header("Grid Animation Settings")]
    [SerializeField] private float minScale = 0.2f;         // 起始缩放值
    [SerializeField] private float appearSpeed = 5.0f;      // 缩放速度（越大越快）
    [SerializeField] private float maxScale = 1.1f;
    private void Start()
    {
        processManager = ProcessManager.Instance;
        NeedCreate.Clear();
        if (!processManager.isNewGame)
        {
            processManager.changeState(ProcessState.GenerateMap, ProcessState.GameStart);
        }
    }
    public void StartGenerate(ProcessState nextState)
    {
        this.nextState = nextState;
        if (processManager.isNewGame && IntToObj.Count == 0)
        {
            LoadPrefabs();
        }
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
        IntToObj.Add(1, Resources.Load<GameObject>("Prefabs/Grids/XuTai"));
        IntToObj.Add(2, Resources.Load<GameObject>("Prefabs/Grids/HolyMother"));
        IntToObj.Add(3, Resources.Load<GameObject>("Prefabs/Grids/QiQi"));
        IntToObj.Add(4, Resources.Load<GameObject>("Prefabs/Grids/XueMeng"));
        IntToObj.Add(5, Resources.Load<GameObject>("Prefabs/Grids/TaiYi"));
        IntToObj.Add(6, Resources.Load<GameObject>("Prefabs/Grids/LingShu"));
        IntToObj.Add(7, Resources.Load<GameObject>("Prefabs/Grids/YiShu"));
        IntToObj.Add(8, Resources.Load<GameObject>("Prefabs/Grids/YongDao"));
        IntToObj.Add(9, Resources.Load<GameObject>("Prefabs/Grids/ChuJia"));
        IntToObj.Add(10, Resources.Load<GameObject>("Prefabs/Grids/TaiQi"));
    }

    void GenerateMap()
    {
        ySteps = UnityEngine.Random.Range(10, 12);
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
            endPos = new Vector2Int(startPos.y + rectSize.y - 1, startPos.x + rectSize.x - 1);
            endPos.y = Mathf.Min(endPos.y, ySteps);
            endPos.x = Mathf.Min(endPos.x, xSteps);
            FillRectangle(startPos, endPos);
            startPos = FindNextPosition(startPos, endPos);
        }

        if (endPos.x >= finalStartPos.x && endPos.y < finalStartPos.y)
        {
            startPos = endPos;
            endPos.x = Mathf.Min(endPos.x + 1, xSteps);
            //endPos.x = finalStartPos.x;
            endPos.y = finalStartPos.y;
            FillRectangle(startPos, endPos);
        }
        else if (endPos.x < finalStartPos.x && endPos.y >= finalStartPos.y)
        {
            startPos = endPos;
            endPos.y = Mathf.Min(endPos.y + 1, ySteps);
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
        foreach (var kvp in GridEffectCS.AllActiveGrids)
        {
            int GridCount = (int)(kvp.Value.probability * occupiedPositions.Count);
            if (NeedCreate.ContainsKey(kvp.Value.IntType))
                NeedCreate[kvp.Value.IntType] = GridCount;
            else
                NeedCreate.Add(kvp.Value.IntType, GridCount);
            Total += GridCount;
            foreach (var a in NeedCreate)
            {
                Debug.Log(a.Key);
            }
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

    void InstantiateGridObjects()
    {
        StartCoroutine(AnimateInstantiateGrids());
    }
    IEnumerator AnimateInstantiateGrids()
    {
        for (int i = 0; i < grid.GetLength(0); i++)
        {
            for (int j = 0; j < grid.GetLength(1); j++)
            {
                if (grid[i, j] == 0) continue;

                Vector3 position = new Vector3(j * gridSpacing, 0, -i * gridSpacing) + transform.position;
                Vector2Int gridPos = new Vector2Int(i, j);

                if (IntToObj.ContainsKey(grid[i, j]))
                {
                    GridType type = GetNeedGridType(grid[i, j]);
                    if (grids.ContainsKey(gridPos))
                        grids[gridPos] = type;
                    else
                        grids.Add(gridPos, type);

                    GameObject gridObject = Instantiate(IntToObj[grid[i, j]], position, Quaternion.identity, this.transform);
                    gridObject.transform.localScale = Vector3.one * minScale; // 初始缩放
                    tileInstances.Add(gridPos, gridObject);
                    int index = occupiedPositions.IndexOf(gridPos);
                    // 缩放动画（协程）
                    StartCoroutine(ScaleUp(gridObject.transform, index));
                    yield return new WaitForSeconds(0.05f); // 每个地块延迟出现
                }
            }
        }
    }
    IEnumerator ScaleUp(Transform objTransform, int index)
    {
        Vector3 targetScale = Vector3.one * maxScale;
        while (Vector3.Distance(objTransform.localScale, targetScale) > 0.01f)
        {
            objTransform.localScale = Vector3.Lerp(objTransform.localScale, targetScale, Time.deltaTime * appearSpeed);
            yield return null;
        }
        objTransform.localScale = targetScale;
        //所有地块生成完成
        if (index == occupiedPositions.Count - 1)
        {
            processManager.SetGrids(grids);
            SpawnCoins();
            // 生成完成
            OnGenerateComplete();
        }
    }
    void SpawnCoins()
    {
        List<Vector2Int> availablePositions = new List<Vector2Int>(grids.Keys);
        while (selectedPositions.Count < CoinNumber && availablePositions.Count > 0)
        {
            int index = UnityEngine.Random.Range(0, availablePositions.Count);
            Vector2Int pos = availablePositions[index];
            if (pos.x == 0 && pos.y == 0)
                continue;
            selectedPositions.Add(pos);
            availablePositions.RemoveAt(index);
        }

        foreach (var pos in selectedPositions)
        {
            GameObject parentTile = tileInstances[pos];
            Vector3 coinPosition = parentTile.transform.position + Vector3.up * 1f;
            Quaternion coinRotation = CoinPrefab.transform.rotation;
            GameObject coin = Instantiate(CoinPrefab, coinPosition, coinRotation, parentTile.transform);
            coin.GetComponent<SpriteRenderer>().sortingOrder = 10 * pos.x + pos.y + 100;
            coin.name = "YiShu";
        }
    }

    public bool HasTileAtPosition(Vector2Int pos)
    {
        if (grid == null) return false;
        int height = grid.GetLength(0);//y，表示有多少行
        int width = grid.GetLength(1);//x，表示有多少列
        if (pos.y < 0 || pos.y >= width || pos.x < 0 || pos.x >= height)
            return false;
        return grid[pos.x, pos.y] != 0;
    }

    public void CheckAndCollectCoin(Vector2Int pos)
    {
        if (selectedPositions.Contains(pos))
        {
            GameObject tile;
            if (tileInstances.TryGetValue(pos, out tile))
            {
                Transform coin = tile.transform.Find("YiShu");
                if (coin != null)
                {
                    Destroy(coin.gameObject);
                    processManager.ChangeCoinsNumber(1);
                    selectedPositions.Remove(pos);
                }
            }
        }
    }

    GridType GetNeedGridType(int type)
    {
        switch (type)
        {
            case 1: return GridType.XuTai;
            case 2: return GridType.HolyMother;
            case 3: return GridType.QiQi;
            case 4: return GridType.XueMeng;
            case 5: return GridType.TaiYi;
            case 6: return GridType.LingShu;
            case 7: return GridType.YiShu;
            case 8: return GridType.YongDao;
            case 9: return GridType.ChuJia;
            case 10: return GridType.TaiQi;
            default: return GridType.XuTai;
        }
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

    void OnGenerateComplete()
    {
        processManager.changeState(nextState, ProcessState.None);
    }
}
