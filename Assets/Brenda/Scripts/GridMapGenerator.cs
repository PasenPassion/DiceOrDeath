using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class GridMapGenerator : MonoBehaviour
{
    public XinShouGridMap gridMap;   //TODO:还有想起来procesmanager里用的是GridMap类，应该改成XinShouGridMap，因为XinShouGridMap继承的GridMap（汗。。

    ProcessManager processManager;
    public GridDetail gridDetail;
    public Dictionary<Vector2Int, GridType> grids = new Dictionary<Vector2Int, GridType>();
    [SerializeField] private float gridSpacing = 1.2f;
    [SerializeField] private float minScale = 0.2f;         // 起始缩放值
    [SerializeField] private float appearSpeed = 5.0f;      // 缩放速度（越大越快）
    [SerializeField] private float maxScale = 1.1f;
    [SerializeField] private float yHeight = -1.5f;
    [SerializeField] private float upHeight = 0.4f;
    [SerializeField] private float duration = 1;
    public static Dictionary<int, GameObject> IntToObj = new Dictionary<int, GameObject>();

    int CoinNumber = 4;
    List<Vector2Int> selectedPositions = new List<Vector2Int>();
    public GameObject CoinPrefab;
    public GameObject FuDuJiPrefab;
    public GameObject YeGongYanPrefab;
    public GameObject FinalPrefab;
    Dictionary<Vector2Int, GameObject> tileInstances = new Dictionary<Vector2Int, GameObject>(); // 用于查找tile上金币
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
    public void InstantiateGridObjects()
    {
        processManager = ProcessManager.Instance;

        if (processManager.isNewGame && IntToObj.Count == 0)
        {
            LoadPrefabs();
        }
        StartCoroutine(AnimateInstantiateGrids());
    }
    IEnumerator AnimateInstantiateGrids()
    {
        for (int i = 0; i < gridMap.grid.GetLength(0); i++)
        {
            for (int j = 0; j < gridMap.grid.GetLength(1); j++)
            {
                if (gridMap.grid[i, j] == 0) continue;

                Vector3 position = new Vector3(j * gridSpacing, yHeight, -i * gridSpacing);
                Vector2Int gridPos = new Vector2Int(i, j);

                if (IntToObj.ContainsKey(gridMap.grid[i, j]))
                {
                    GridType type = GetNeedGridType(gridMap.grid[i, j]);
                    if (grids.ContainsKey(gridPos))
                        grids[gridPos] = type;
                    else
                        grids.Add(gridPos, type);

                    GameObject gridObject = Instantiate(IntToObj[gridMap.grid[i, j]], position, Quaternion.identity, this.transform);
                    gridObject.transform.localScale = Vector3.one * minScale; // 初始缩放
                    tileInstances.Add(gridPos, gridObject);
                    int index = gridMap.occupiedPositions.IndexOf(gridPos);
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
        if (index == gridMap.occupiedPositions.Count - 1)
        {
            processManager.SetGrids(grids);
            SpawnCoins();
            if (processManager.currentGridDiceDebuff == Debuff.FuDuJi)
            {
                SpawnPrefab(FuDuJiPrefab);
            }
            else if (processManager.currentGridDiceDebuff == Debuff.YeGongYan)
            {
                SpawnPrefab(YeGongYanPrefab);
            }
            SpawnFinalPrefab();
            GridUp(new Vector2Int(0, 0));
            OnGenerateComplete();
        }
    }
    void SpawnFinalPrefab()
    {
        Vector2Int finalPos = gridMap.occupiedPositions[gridMap.occupiedPositions.Count - 1];
        if (tileInstances.TryGetValue(finalPos, out GameObject parentTile))
        {
            Vector3 spawnPosition = parentTile.transform.position + Vector3.up * 0.8f;
            Instantiate(FinalPrefab, spawnPosition, FinalPrefab.transform.rotation, parentTile.transform);
        }
    }

    void SpawnPrefab(GameObject prefab)
    {
        int spawnCount = Mathf.FloorToInt(gridMap.occupiedPositions.Count * 0.2f); // 取20%
        List<Vector2Int> availablePositions = new List<Vector2Int>(gridMap.occupiedPositions);

        // 先剔除（0,0）和有金币的
        availablePositions.RemoveAll(pos => pos == new Vector2Int(0, 0) || selectedPositions.Contains(pos));

        for (int i = 0; i < spawnCount && availablePositions.Count > 0; i++)
        {
            int index = Random.Range(0, availablePositions.Count);
            Vector2Int pos = availablePositions[index];
            availablePositions.RemoveAt(index);

            if (tileInstances.TryGetValue(pos, out GameObject parentTile))
            {
                Vector3 spawnPosition = parentTile.transform.position + Vector3.up * 0.8f; // 稍微浮起一点
                GameObject instance = Instantiate(prefab, spawnPosition, prefab.transform.rotation, parentTile.transform);

                // 更新GridSO的Debuff
                if (grids.TryGetValue(pos, out GridType gridType))
                {
                    if (GridEffectCS.AllActiveGrids.TryGetValue(gridType, out GridSO gridSO))
                    {
                        if (processManager.currentGridDiceDebuff == Debuff.FuDuJi)
                            gridSO.gridDebuffType = Debuff.FuDuJi;
                        else if (processManager.currentGridDiceDebuff == Debuff.YeGongYan)
                            gridSO.gridDebuffType = Debuff.YeGongYan;
                    }
                }
            }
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
            Vector3 coinPosition = parentTile.transform.position + Vector3.up * 0.8f;
            Quaternion coinRotation = CoinPrefab.transform.rotation;
            GameObject coin = Instantiate(CoinPrefab, coinPosition, coinRotation, parentTile.transform);
            //coin.GetComponent<SpriteRenderer>().sortingOrder = 10 * pos.x + pos.y + 100;
            coin.name = "YiShu";
            Debug.Log("selectedPositions"+pos);
        }
    }

    public bool HasTileAtPosition(Vector2Int pos)
    {
        if (gridMap.grid == null) return false;
        int height = gridMap.grid.GetLength(0);//y，表示有多少行
        int width = gridMap.grid.GetLength(1);//x，表示有多少列
        if (pos.y < 0 || pos.y >= width || pos.x < 0 || pos.x >= height)
            return false;
        return gridMap.grid[pos.x, pos.y] != 0;
    }

    public void CheckAndCollectCoin(Vector2Int pos)
    {
        Debug.Log("jinru" + pos);
        if (selectedPositions.Contains(pos))
        {
            Debug.Log("baohan");
            GameObject tile;
            if (tileInstances.TryGetValue(pos, out tile))
            {
                Transform coin = tile.transform.Find("YiShu");
                if (coin != null)
                {
                    Debug.Log("find");
                    processManager.ChangeCoinsNumber(1);
                    selectedPositions.Remove(pos);
                    Destroy(coin.gameObject);
                }
            }
        }
    }
    public Debuff WhichDebuff(Vector2Int pos)
    {
        if (grids.TryGetValue(pos, out GridType gridType))
        {
            if (GridEffectCS.AllActiveGrids.TryGetValue(gridType, out GridSO gridSO))
            {
                return gridSO.gridDebuffType;
            }
        }
        return Debuff.None;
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
    public void GridUp(Vector2Int whichGridPos)
    {
        AudioManager.Instance.PlaySfx("grid_up");
        GameObject go = tileInstances[whichGridPos];
        Vector3 targetPosition = new Vector3(go.transform.position.x, go.transform.position.y + upHeight, go.transform.position.z);
        go.transform.DOMove(targetPosition, duration);
    }
    public void GridDown(Vector2Int whichGridPos)
    {
        AudioManager.Instance.PlaySfx("grid_down");
        GameObject go = tileInstances[whichGridPos];
        Vector3 targetPosition = new Vector3(go.transform.position.x, yHeight, go.transform.position.z);
        go.transform.DOMove(targetPosition, duration);
    }


    void OnGenerateComplete()
    {
        gridDetail.Init();
        processManager.changeState(gridMap.nextState, ProcessState.None);
    }
}
