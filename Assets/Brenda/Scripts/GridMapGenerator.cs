using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System.Linq;
public class GtidPostCard
{
    public GameObject gameObject;
    public GridType gridType;
    public bool haveCoin;
    public Debuff debuff;
    public GtidPostCard(GameObject gameObject, GridType gridType, bool haveCoin, Debuff debuff)
    {
        this.gameObject = gameObject;
        this.gridType = gridType;
        this.haveCoin = haveCoin;
        this.debuff = debuff;
    }
}
public class GridMapGenerator : MonoBehaviour
{
    public GridMap gridMap;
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
    public int typeCount;
    int CoinNumber = 5;
    List<Vector2Int> selectedPositions = new List<Vector2Int>();
    public GameObject CoinPrefab;
    public GameObject FuDuJiPrefab;
    public GameObject YeGongYanPrefab;
    public GameObject FinalPrefab;
    public Dictionary<Vector2Int, GtidPostCard> tileInstances = new Dictionary<Vector2Int, GtidPostCard>(); // 用于查找tile上金币
    void LoadPrefabs()
    {
        IntToObj.Add(1, Resources.Load<GameObject>("Prefabs/Grids/XuTai"));
        IntToObj.Add(2, Resources.Load<GameObject>("Prefabs/Grids/HolyMother"));
        IntToObj.Add(3, Resources.Load<GameObject>("Prefabs/Grids/QiQi"));
        IntToObj.Add(4, Resources.Load<GameObject>("Prefabs/Grids/TaiYi"));
        IntToObj.Add(5, Resources.Load<GameObject>("Prefabs/Grids/LingShu"));
        IntToObj.Add(6, Resources.Load<GameObject>("Prefabs/Grids/YiShu"));
        IntToObj.Add(7, Resources.Load<GameObject>("Prefabs/Grids/YongDao"));
        IntToObj.Add(8, Resources.Load<GameObject>("Prefabs/Grids/ChuJia"));
        IntToObj.Add(9, Resources.Load<GameObject>("Prefabs/Grids/TaiQi"));
        IntToObj.Add(10, Resources.Load<GameObject>("Prefabs/Grids/ShenDian"));
        IntToObj.Add(11, Resources.Load<GameObject>("Prefabs/Grids/GongJi"));
        IntToObj.Add(12, Resources.Load<GameObject>("Prefabs/Grids/WeiZhen"));
        IntToObj.Add(13, Resources.Load<GameObject>("Prefabs/Grids/ZuiYe"));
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
                    GtidPostCard gtidPostCard = new GtidPostCard(gridObject, type, false, Debuff.None);
                    tileInstances.Add(gridPos, gtidPostCard);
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
            OnGenerateComplete();
        }
    }
    void SpawnFinalPrefab()
    {
        Vector2Int finalPos = gridMap.occupiedPositions[gridMap.occupiedPositions.Count - 1];
        if (tileInstances.TryGetValue(finalPos, out GtidPostCard gtidPostCard))
        {
            Vector3 spawnPosition =gtidPostCard.gameObject.transform.position - Vector3.up * 0.95f;
            Instantiate(FinalPrefab, spawnPosition, FinalPrefab.transform.rotation, gtidPostCard.gameObject.transform);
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

            if (tileInstances.TryGetValue(pos, out GtidPostCard gtidPostCard))
            {
                Vector3 spawnPosition = gtidPostCard.gameObject.transform.position + Vector3.up * 0.8f; // 稍微浮起一点
                Instantiate(prefab, spawnPosition, prefab.transform.rotation, gtidPostCard.gameObject.transform);

                  if (processManager.currentGridDiceDebuff == Debuff.FuDuJi)
                    gtidPostCard.debuff = Debuff.FuDuJi;
                  else if (processManager.currentGridDiceDebuff == Debuff.YeGongYan)
                    gtidPostCard.debuff = Debuff.YeGongYan;
                   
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
            GameObject parentTile = tileInstances[pos].gameObject;
            Vector3 coinPosition = parentTile.transform.position + Vector3.up * 0.8f;
            Quaternion coinRotation = CoinPrefab.transform.rotation;
            GameObject coin = Instantiate(CoinPrefab, coinPosition, coinRotation, parentTile.transform);
            tileInstances[pos].haveCoin = true;
            coin.name = "YiShu";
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
        if (selectedPositions.Contains(pos))
        {
            if (tileInstances.TryGetValue(pos, out GtidPostCard gtidPostCard))
            {
                Transform coin = gtidPostCard.gameObject.transform.Find("YiShu");
                if (coin != null)
                {
                    processManager.ChangeCoinsNumber(1);
                    selectedPositions.Remove(pos);
                    Destroy(coin.gameObject);
                }
            }
        }
    }
    public Debuff WhichDebuff(Vector2Int pos)
    {
        if (tileInstances.TryGetValue(pos, out GtidPostCard gtidPostCard))
        {
                return gtidPostCard.debuff;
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
            case 4: return GridType.TaiYi;
            case 5: return GridType.LingShu;
            case 6: return GridType.YiShu;
            case 7: return GridType.YongDao;
            case 8: return GridType.ChuJia;
            case 9: return GridType.TaiQi;
            case 10: return GridType.ShenDian;
            case 11: return GridType.GongJi;
            case 12: return GridType.WeiZhen;
            case 13: return GridType.ZuiYe;
            default: return GridType.XuTai;
        }
    }
    public void GridUp(Vector2Int whichGridPos)
    {
        AudioManager.Instance.PlaySfx("grid_up");
        GameObject go = tileInstances[whichGridPos].gameObject;
        Vector3 targetPosition = new Vector3(go.transform.position.x, go.transform.position.y + upHeight, go.transform.position.z);
        go.transform.DOMove(targetPosition, duration);
    }
    public void GridDown(Vector2Int whichGridPos)
    {
        AudioManager.Instance.PlaySfx("grid_down");
        GameObject go = tileInstances[whichGridPos].gameObject;
        Vector3 targetPosition = new Vector3(go.transform.position.x, yHeight, go.transform.position.z);
        go.transform.DOMove(targetPosition, duration);
    }
    void OnGenerateComplete()
    {
        Debug.Log("typecount: "+typeCount);
        StartCoroutine(DelayedInit());
    }

    IEnumerator DelayedInit()
    {
        yield return null;  // 等待一帧
        gridDetail.Init();
        //processManager.changeState(gridMap.nextState, ProcessState.None);
    }
    public GridType ReplaceTileWithRandomOtherType(Vector2Int pos)
    {
        int currentType = GridManager.AllActiveGrids[grids[pos]].IntType;

        List<int> candidateTypes = gridMap.NeedCreate.Keys
            .Where(type => type != currentType)
            .ToList();

        int newTypeInt = candidateTypes[Random.Range(0, candidateTypes.Count)];
        GridType newType = GetNeedGridType(newTypeInt);

        // -----------------------
        // 获取原 GtidPostCard，保存信息
        // -----------------------
        GameObject oldTile = null;
        bool oldHaveCoin = false;
        Debuff oldDebuff = Debuff.None;
        List<Transform> attachmentsToKeep = new List<Transform>();

        if (tileInstances.TryGetValue(pos, out GtidPostCard oldCard))
        {
            oldTile = oldCard.gameObject;
            oldHaveCoin = oldCard.haveCoin;
            oldDebuff = oldCard.debuff;

            foreach (Transform child in oldTile.transform)
            {
                if (!child.CompareTag("Itself"))
                {
                    attachmentsToKeep.Add(child);
                }
            }

            // 解绑需要保留的子物体
            foreach (var attachment in attachmentsToKeep)
            {
                attachment.SetParent(null); // 临时解绑
            }

            Destroy(oldTile);
            tileInstances.Remove(pos);
        }

        // -----------------------
        // 实例化新的 tile 本体
        // -----------------------
        Vector3 position = new Vector3(pos.y * gridSpacing, yHeight+upHeight, -pos.x * gridSpacing);
        GameObject newObj = Instantiate(IntToObj[newTypeInt], position, Quaternion.identity, this.transform);
        newObj.transform.localScale = Vector3.one * minScale;
        // 把保留的子物体 re-parent 到新 tile 上
        

        // -----------------------
        // 更新数据结构
        // -----------------------
        GtidPostCard newCard = new GtidPostCard(newObj, newType, oldHaveCoin, oldDebuff);
        tileInstances[pos] = newCard;
        grids[pos] = newType;
        newObj.transform
    .DOScale(Vector3.one * maxScale, duration)
    .OnComplete(() =>
    {
        foreach (var attachment in attachmentsToKeep)
        {
            attachment.SetParent(newObj.transform);
        }
    });

        // -----------------------
        // 如果原 tile 是 GongJi 类型，维护计数
        // -----------------------
        if (currentType == 11)
        {
            GridMap.howManyGongJiHave--;
            if (GridMap.howManyGongJiHave == 0)
            {
                typeCount--;
            }
        }

        Debug.Log($"替换坐标 {pos} 地块类型：{currentType} → {newTypeInt}");
        return newType;
    }

}