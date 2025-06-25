using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Rendering;

[System.Serializable]
public class DiceSideData
{
    public int index;//子物体序号
    public List<int> points;
    public PointAddMode addMode;
    public DiceMaterial material;
    public Seal seal;
}
public enum InputType
{
    LeftPrepare,
    RightPrepare,
    LeftMove,
    RightMove,
    DisplayDiceBack,//按住S显示后三面
    DontDisplayDiceBack,//松开S
    RollDice,//在场景中翻滚骰子
    None
}
public enum MoveMode
{
    OneStep,
    TwoStep
}
public class DiceManager : MonoBehaviour
{
    #region 变量
    ProcessManager processManager;
    GridMapGenerator gridMapGenerator;
    EffectCalculation effectCalculation;
    GameSceneUI UIManager;
    [Tooltip("是否是教学模式第一关")]
    public static bool isTuto = false;
    GridDetail gridDetail;
    [Header("剩余可移动步数")]
    public int RemainingMoveSteps = 21;
    public Vector3 scoreVec = Vector3.zero;
    [Header("替换材质")]
    public Image image;
    public float OriginIntensity = 1.1f;
    public Color red = new Color(0.4f, 0.05f, 0, 1);
    public Color gold = new Color(0.54f, 0.48f, 0.36f, 1);
    //初始化骰子数据包，索引与子物体排序相同
    public static List<DiceSideData> DiceSideDatas = new List<DiceSideData>() {
            new DiceSideData() { index = 0, points = new List<int>() { 1 }, addMode = PointAddMode.None, material = DiceMaterial.NoMaterial, seal = Seal.NoSeal },
            new DiceSideData() { index = 1, points = new List<int>() { 1 }, addMode = PointAddMode.None, material = DiceMaterial.NoMaterial, seal = Seal.NoSeal },
            new DiceSideData() { index = 2, points = new List<int>() { 2 }, addMode = PointAddMode.None, material = DiceMaterial.NoMaterial, seal = Seal.NoSeal },
            new DiceSideData() { index = 3, points = new List<int>() { 2 }, addMode = PointAddMode.None, material = DiceMaterial.NoMaterial, seal = Seal.NoSeal },
            new DiceSideData() { index = 4, points = new List<int>() { 3 }, addMode = PointAddMode.None, material = DiceMaterial.NoMaterial, seal = Seal.NoSeal },
            new DiceSideData() { index = 5, points = new List<int>() { 1 }, addMode = PointAddMode.None, material = DiceMaterial.NoMaterial, seal = Seal.NoSeal },
            };

    [Header("骰子相关属性及图片")]
    [Tooltip("骰子根物体")]
    public Transform DiceRoot;
    [Tooltip("反映各个面和物体的映射关系的字典")]
    public Dictionary<DiceSide, Transform> diceSides = new();
    [Tooltip("材质底片")]
    public List<Sprite> materialSprites;
    [Tooltip("骰子点数图片")]
    public List<Sprite> pointSprites;
    [Tooltip("印章图片")]
    public List<Sprite> sealSprites;
    [Tooltip("左下角共用点数")]
    public List<Sprite> coexistLeftSprites;
    [Tooltip("右上角共用点数")]
    public List<Sprite> coexistRightSprites;

    [Header("右边骰子")]
    [Tooltip("右侧骰子根物体")]
    public Transform RightDiceRoot;
    [Tooltip("右侧骰子描边")]
    public Image RightDiceOutline;
    [Tooltip("骰子描边框图片")]
    public List<Sprite> Outlines;

    [Header("坐标和移动相关属性")]
    [Tooltip("格子大小")]
    public float gridSize = 1.2f;
    bool updatedDate = false;
    public bool canPrepare = true;
    bool isPrepared = false;
    public Vector2 preDir = Vector2.zero;
    Vector2Int lastPreparedPos = new Vector2Int(0, 0);
    [Tooltip("当前右移步数")]
    public int currentRightMoveSteps = 0;
    [Tooltip("当前前移步数")]
    public int currentLeftMoveSteps = 0;
    [Tooltip("当前总共移动步数")]
    public int currentTotalMoveSteps = 0;

    public Vector2Int currentPos = new Vector2Int(0, 0);//x表示行，y表示列
    [SerializeField] float xCameraMove = 0.5f;
    [SerializeField] float zCameraMove = 0.5f;
    [SerializeField] float yOffset = 0.23f;
    [SerializeField] float moveTime = 0.5f;
    [SerializeField] Ease moveEase = Ease.Linear;
    public bool isMoving = false;
    Vector3 targetPos;
    Vector3 targetRot;
    //待处理的移动方向(未移动完前按下方向会记录，仅记录最早按下的方向）
    //Vector3 pendingMoveDirection = Vector3.zero;
    //List<Vector3> pendingMoveDirections = new();

    bool isRolling = false;
    [Header("随机翻滚相关属性")]
    [SerializeField] int maxRandomRotateTimes = 3;
    [SerializeField] int currentRandomRotateTimes = 0;
    [SerializeField] int maxRolls = 20;
    [SerializeField] int minRolls = 15;
    //初始翻滚时间和末尾翻滚时间，实现一个渐渐慢下来的翻滚效果
    [SerializeField] float initialRollTime = 0.02f;
    [SerializeField] Ease rollEase;

    [Tooltip("自动移动")]
    public bool isAutoMove = false;
    public int remainingAutoMoveSteps = 0;
    public int maxAutoMoveSteps = 3;
    [Tooltip("shendian地块分数最后乘以的倍数")]
    float ShenDianScoreMultiply = 1;
    bool isWeiZhen = false;
    [Tooltip("weizhen地块分数最后乘以的倍数")]
    float WeiZhenScoreMultiply = 1;

    [Tooltip("是否原地弹跳")]
    public bool isBounce = false;
    int maxBounceCount = 5;
    int currentBounceCount = 0;
    bool isGameOver = false;
    #endregion
    public InputType CurrentInputType { get; set; }//当前操作
    void Awake()
    {
        CurrentInputType = InputType.None;
        image.GetComponent<Image>().material.SetFloat("_GlowIntensity", OriginIntensity);
        InitDiceSides();
    }
    /// <summary>
    /// 初始化各个骰子面的脚本数据
    /// </summary>
    void InitDiceSides()
    {
        for (int i = 0; i < DiceRoot.childCount; i++)
        {
            var child = DiceRoot.GetChild(i);
            //读取数据包
            var sideData = DiceSideDatas[i];
            var side = GetSideType(child);
            child.GetComponent<DiceBase>().Initialize(this, side, sideData.index, sideData.points, sideData.addMode, sideData.material, sideData.seal);
        }
    }
    DiceSide GetSideType(Transform currentSide)
    {
        var sidePos = currentSide.position;
        var diceRootPos = DiceRoot.position;
        if (sidePos.x - diceRootPos.x > 0.1f)
        {
            return DiceSide.Right;
        }
        else if (sidePos.x - diceRootPos.x < -0.1f)
        {
            return DiceSide.Left;
        }
        else if (sidePos.z - diceRootPos.z < -0.1f)
        {
            return DiceSide.Front;
        }
        else if (sidePos.z - diceRootPos.z > 0.1f)
        {
            return DiceSide.Back;
        }
        else if (sidePos.y - diceRootPos.y > 0.1f)
        {
            return DiceSide.Top;
        }
        else
        {
            return DiceSide.Bottom;
        }
    }
    void Start()
    {
        processManager = ProcessManager.Instance;
        gridMapGenerator = FindObjectOfType<GridMapGenerator>();
        effectCalculation = FindObjectOfType<EffectCalculation>();
        UIManager = FindObjectOfType<GameSceneUI>();
        gridDetail = FindObjectOfType<GridDetail>();

        DiceRoot.gameObject.SetActive(false);
        targetPos = DiceRoot.transform.position;
    }
    public void GameStart()
    {
        gridMapGenerator.GridUp(new Vector2Int(0, 0));
        DiceRoot.gameObject.SetActive(true);
        //更换骰子面显示和数据
        for (int i = 0; i < DiceRoot.childCount; i++)
        {
            var child = DiceRoot.GetChild(i);
            UpdateDiceSideSprites(child);
            //SaveDiceData(child, i);
        }
        ApplyRandomRotation();
        gridDetail.ChangeFrame(new Vector2Int(1, 0), new Vector2Int(0, 1));
    }

    #region 更新图片和数据
    /// <summary>
    /// 游戏开始后，首次旋转结束更新骰子信息
    /// </summary>
    void UpdateDiceSidesData()
    {
        //更新字典和各面脚本信息
        for (int i = 0; i < DiceRoot.childCount; i++)
        {
            //该面的游戏物体
            var child = DiceRoot.GetChild(i);
            //该面是哪个面
            var side = GetSideType(child);
            //更新字典
            if (!diceSides.ContainsKey(side))
                diceSides.Add(side, child);
            else
                diceSides[side] = child;
            child.GetComponent<DiceBase>().CurrentSide = side;
        }
        UIManager.AppearRightDice();
        UpdateRightDice();
    }
    void UpdateRightDice()
    {
        //更新右侧骰子
        var dices = RightDiceRoot.GetComponentsInChildren<RightDice>();
        foreach (var dice in dices)
        {
            dice.UpdateSprite();
        }
    }
    void UpdateDiceSideSprites(Transform side)
    {
        var dice = side.GetComponent<DiceBase>();
        //材质底片
        var material = dice.Material;
        side.GetComponent<SpriteRenderer>().sprite = materialSprites[(int)material];
        //基础点数
        var point0 = dice.Points[0];
        side.GetChild(0).GetComponent<SpriteRenderer>().sprite = pointSprites[point0 - 1];
        //印章
        var seal = dice.Seal;
        if (seal != Seal.NoSeal)
        {
            side.GetChild(1).gameObject.SetActive(true);
            side.GetChild(1).GetComponent<SpriteRenderer>().sprite = sealSprites[(int)seal - 1];
        }
        else
        {
            side.GetChild(1).gameObject.SetActive(false);
        }
        //共用点数左
        if (dice.Points.Count > 1)
        {
            var point1 = dice.Points[1];
            side.GetChild(2).gameObject.SetActive(true);
            side.GetChild(2).GetComponent<SpriteRenderer>().sprite = coexistLeftSprites[point1 - 1];
        }
        else
        {
            side.GetChild(2).gameObject.SetActive(false);
        }
        //共用点数右
        if (dice.Points.Count > 2)
        {
            var point2 = dice.Points[2];
            side.GetChild(3).gameObject.SetActive(true);
            side.GetChild(3).GetComponent<SpriteRenderer>().sprite = coexistRightSprites[point2 - 1];
        }
        else
        {
            side.GetChild(3).gameObject.SetActive(false);
        }
    }
    /// <summary>
    /// 构筑添加效果
    /// </summary>
    /// <param name="diceSideIndex"></param>
    /// <param name="effect"></param>
    public void AddEffect(int diceSideIndex, DiceEffect effect)
    {
        //读取该索引（子物体序号）对应的骰子面
        var diceSide = DiceRoot.GetChild(diceSideIndex);
        var diceSideScript = diceSide.GetComponent<DiceBase>();
        //添加效果
        switch (effect)
        {
            case DiceEffect.ChangePoint1:
                diceSideScript.Points[0] = 1;
                break;
            case DiceEffect.ChangePoint2:
                diceSideScript.Points[0] = 2;
                break;
            case DiceEffect.ChangePoint3:
                diceSideScript.Points[0] = 3;
                break;
            case DiceEffect.ChangePoint4:
                diceSideScript.Points[0] = 4;
                break;
            case DiceEffect.Coexist1:
                diceSideScript.AddMode = PointAddMode.Coexist;
                diceSideScript.AddPoint(1);
                break;
            case DiceEffect.Coexist2:
                diceSideScript.AddMode = PointAddMode.Coexist;
                diceSideScript.AddPoint(2);
                break;
            case DiceEffect.Coexist3:
                diceSideScript.AddMode = PointAddMode.Coexist;
                diceSideScript.AddPoint(3);
                break;
            case DiceEffect.Coexist4:
                diceSideScript.AddMode = PointAddMode.Coexist;
                diceSideScript.AddPoint(4);
                break;
            case DiceEffect.ScoreMultiply2:
                diceSideScript.Material = DiceMaterial.ScoreMultiply2;
                break;
            case DiceEffect.PointAdd2:
                diceSideScript.Material = DiceMaterial.PointAdd2;
                break;
            case DiceEffect.GridAdd40:
                diceSideScript.Material = DiceMaterial.GridAdd40;
                break;
            case DiceEffect.CoinAdd2:
                diceSideScript.Seal = Seal.CoinAdd2;
                break;
            case DiceEffect.NextMultiply3:
                diceSideScript.Seal = Seal.NextMultiply3;
                break;
            case DiceEffect.GradeAdd:
                diceSideScript.Material = DiceMaterial.GradeAdd;
                break;
            case DiceEffect.TouchEndMultiply:
                diceSideScript.Material = DiceMaterial.TouchEndMultiply;
                break;
            case DiceEffect.GridScoreAddPermanently:
                diceSideScript.Seal = Seal.GridScoreAddPermanently;
                break;
            case DiceEffect.GradeAddPermanently:
                diceSideScript.Seal = Seal.GradeAddPermanently;
                break;
            case DiceEffect.Bounce:
                diceSideScript.Seal = Seal.Bounce;
                break;
            default:
                break;
        }
        SaveDiceData(diceSide, diceSideIndex);
    }
    /// <summary>
    /// 保存骰子数据
    /// </summary>
    /// <param name="child">物体Transform</param>
    /// <param name="index">子物体序号</param>
    void SaveDiceData(Transform child, int index)
    {
        var side = child.GetComponent<DiceBase>();
        DiceSideDatas[index].points = side.Points;
        DiceSideDatas[index].addMode = side.AddMode;
        DiceSideDatas[index].material = side.Material;
        DiceSideDatas[index].seal = side.Seal;
    }
    /// <summary>
    /// 每次移动结束调用该函数更新骰子面图层顺序
    /// </summary>
    void SetLayer()
    {
        foreach (Transform side in DiceRoot)
        {
            side.GetComponent<SortingGroup>().sortingOrder = currentPos.x * 10 + currentPos.y + 100;
        }
    }
    #endregion

    void CheckInput()
    {
        //弹跳、自动移动和翻滚期间禁用移动和翻滚
        if (!isBounce && !isAutoMove && !isRolling)
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                if (isPrepared && preDir == Vector2.left && !isMoving)
                {
                    isPrepared = false;
                    preDir = Vector2.zero;

                    if (isTuto && currentPos.x == 0 && currentPos.y == 0)
                    {
                        processManager.ShowDialog(6, 1);
                    }
                    CurrentInputType = InputType.LeftMove;
                    return;
                }
                else if (canPrepare)
                {
                    //同方向不重复执行
                    if (isPrepared && preDir == Vector2.left)
                        return;
                    if (preDir == Vector2.right)
                        gridMapGenerator.GridDown(lastPreparedPos);
                    isPrepared = true;
                    preDir = Vector2.left;

                    if (isTuto && currentPos.x == 0 && currentPos.y == 0)
                    {
                        processManager.ShowDialog(5, 1);
                    }
                    CurrentInputType = InputType.LeftPrepare;
                    return;
                }
            }
            else if (Input.GetKeyDown(KeyCode.D))
            {
                if (isPrepared && preDir == Vector2.right && !isMoving)
                {
                    isPrepared = false;
                    preDir = Vector2.zero;

                    if (isTuto && currentPos.x == 1 && currentPos.y == 0)
                    {
                        processManager.ShowDialog(7, 7);
                    }
                    CurrentInputType = InputType.RightMove;
                    return;
                }
                else if (canPrepare)
                {
                    //新手教程第一步不能往右
                    if (isTuto && currentPos.x == 0 && currentPos.y == 0)
                        return;
                    //同方向不重复执行
                    if (isPrepared && preDir == Vector2.right)
                        return;
                    if (preDir == Vector2.left)
                        gridMapGenerator.GridDown(lastPreparedPos);
                    isPrepared = true;
                    preDir = Vector2.right;
                    CurrentInputType = InputType.RightPrepare;
                    return;
                }
            }
            else if (Input.GetKeyDown(KeyCode.W) && !isMoving)
            {
                CurrentInputType = InputType.RollDice;
                return;
            }
        }

        if (Input.GetKey(KeyCode.S))
        {
            CurrentInputType = InputType.DisplayDiceBack;
            return;
        }
        else if (Input.GetKeyUp(KeyCode.S))
        {
            CurrentInputType = InputType.DontDisplayDiceBack;
            return;
        }

        CurrentInputType = InputType.None;

    }
    void Update()
    {
        //游戏开始后检测输入
        if (processManager.processState == ProcessState.GameStart)
        {
            CheckInput();
        }
        //处理输入
        if (CurrentInputType != InputType.None)
        {
            //DisplayDiceBackOrNot(false);
            switch (CurrentInputType)
            {
                case InputType.LeftPrepare:
                    PrepareMove(Vector3.back);
                    CurrentInputType = InputType.None;
                    break;
                case InputType.RightPrepare:
                    PrepareMove(Vector3.right);
                    CurrentInputType = InputType.None;
                    break;
                case InputType.LeftMove:
                    Move(Vector3.back);
                    CurrentInputType = InputType.None;
                    break;
                case InputType.RightMove:
                    Move(Vector3.right);
                    CurrentInputType = InputType.None;
                    break;
                case InputType.DisplayDiceBack:
                    DisplayDiceBackOrNot(true);
                    CurrentInputType = InputType.None;
                    break;
                case InputType.DontDisplayDiceBack:
                    DisplayDiceBackOrNot(false);
                    CurrentInputType = InputType.None;
                    break;
                case InputType.RollDice:
                    if (currentRandomRotateTimes <= maxRandomRotateTimes)
                        ApplyRandomRotation();
                    CurrentInputType = InputType.None;
                    break;
                default:
                    break;
            }

        }
        if (isAutoMove)
        {
            AutoMove();
        }
    }

    #region 移动相关函数

    void AutoMove()
    {
        //两种结束方式，剩余自动移动步数为0或移动到终点
        if (/*!isPrepared && */!isMoving && !isBounce && remainingAutoMoveSteps > 0 && RemainingMoveSteps > 0)
        {
            Debug.Log("AutoMove");
            List<Vector3> moveableDirections = GetCurrentMoveableDirections();
            Vector3 direction = Vector3.zero;
            int ran = Random.Range(0, moveableDirections.Count);
            direction = moveableDirections[ran];
            //isPrepared = true;
            PrepareMove(direction);
            //var seq = DOTween.Sequence();
            //seq.AppendInterval(0.5f);
            //seq.AppendCallback(() =>
            //{
            //    Move(direction);
            //});

            //if (isPrepared)
            Move(direction);
            //else
            //    isAutoMove = false;//剩余步数不足
            remainingAutoMoveSteps--;
        }
    }
    //获取当前右边和下边可走的方向
    List<Vector3> GetCurrentMoveableDirections()
    {
        List<Vector3> directions = new List<Vector3>();
        directions.Add(Vector3.right);
        directions.Add(Vector3.back);
        //采用倒序遍历避免删除元素影响到未访问的元素
        for (int i = directions.Count - 1; i >= 0; i--)
        {
            Vector3 direction = directions[i];
            Vector2Int targetPos = new Vector2Int(currentPos.x - (int)direction.z, currentPos.y + (int)direction.x);
            if (!gridMapGenerator.HasTileAtPosition(targetPos))
            {
                directions.RemoveAt(i);
            }
        }
        return directions;
    }

    void PrepareMove(Vector3 direction)
    {
        Vector2Int targetPos = new Vector2Int(currentPos.x - (int)direction.z, currentPos.y + (int)direction.x);
        if (RemainingMoveSteps == 0 || !gridMapGenerator.HasTileAtPosition(targetPos))
        {
            isPrepared = false;
            preDir = Vector2.zero;
            return;
        }
        if (direction == Vector3.right)
            gridDetail.UpUIAnima(false);
        else
            gridDetail.UpUIAnima(true);

        gridDetail.ChangeText(targetPos);
        gridMapGenerator.GridUp(targetPos);
        lastPreparedPos = targetPos;


        CalculateScore(direction);
    }
    //通过移动方向获取目标点的预估分数
    void CalculateScore(Vector3 direction)
    {
        Vector2Int targetPos = new Vector2Int(currentPos.x - (int)direction.z, currentPos.y + (int)direction.x);

        DiceBase dice = null;
        if (direction == Vector3.right)
            dice = diceSides[DiceSide.Right].GetComponent<DiceBase>();
        else if (direction == Vector3.back)
            dice = diceSides[DiceSide.Front].GetComponent<DiceBase>();
        CalculateScore(dice, targetPos);
    }
    //计算预估分数
    void CalculateScore(DiceBase dice, Vector2Int targetPos)
    {
        scoreVec = effectCalculation.CalculateFinalEffect(dice, targetPos);
        //特殊地块
        if (isAutoMove)
        {
            var gridType = gridMapGenerator.grids[targetPos];
            var touchCount = GridManager.AllGrids[gridType].touchCount + 1;
            ShenDianScoreMultiply = GridManager.AllGrids[GridType.ShenDian].EffectNum;
            //如果首次弹跳是在触发随机滚动的地块但还没开始随机滚动，弹跳期间得分不能乘；如果首次弹跳处于随机滚动期间，则需要乘
            //罪业第三次得分也不能乘
            //todo:目前有个特殊情况bug，当在随机滚动期间碰到触发随机滚动的地块，得分会不*3
            if (!((isBounce && remainingAutoMoveSteps == maxAutoMoveSteps)
                || (gridType == GridType.ZuiYe && touchCount % 3 == 0)))
                scoreVec.z *= ShenDianScoreMultiply;
        }
        if (isWeiZhen)
        {
            isWeiZhen = false;
            WeiZhenScoreMultiply = GridManager.AllGrids[GridType.WeiZhen].EffectNum;
            scoreVec.z *= WeiZhenScoreMultiply;
        }
        UIManager.updatePreScore(scoreVec);
        if (scoreVec.z > processManager.levelTargetScore * 0.5f)
        {
            AudioManager.Instance.PlaySfx("score_explode");
        }
    }
    void Move(Vector3 direction)
    {
        //Vector2Int targetPos = new Vector2Int(currentPos.x - (int)direction.z, currentPos.y + (int)direction.x);
        //if (RemainingMoveSteps == 0 || !gridMapGenerator.HasTileAtPosition(targetPos) /*|| pendingMoveDirection != Vector3.zero*/)
        //{
        //    return;
        //}
        Vector2Int targetPos = new Vector2Int(currentPos.x - (int)direction.z, currentPos.y + (int)direction.x);
        if (gridMapGenerator.grids[targetPos] == GridType.WeiZhen)
        {
            isWeiZhen = true;
            gridMapGenerator.ReplaceTileWithRandomOtherType(targetPos);
            //var type=gridMapGenerator.ChangeGrid(targetPos, GridType.WeiZhen);
            CalculateScore(direction);
        }
        //动画
        MoveAnimation(direction);

        //if (!isMoving)
        //{
        //    MoveAnimation(direction);
        //}
        //else
        //{
        //    //只记录一步，最早输入的方向
        //    pendingMoveDirection = direction;
        //    //pendingMoveDirections.Add(direction);
        //}
    }
    void MoveAnimation(Vector3 direction)
    {
        isMoving = true;
        canPrepare = false;
        updatedDate = false;
        AudioManager.Instance.PlaySfx("move");

        //更新数据
        if (direction == Vector3.right)
        {
            RollRight();
        }
        else if (direction == Vector3.back)
        {
            RollLeft();
        }
        //显示教程中的骰子相关信息
        if (isTuto && currentPos.x == 2 && currentPos.y == 2)
        {
            processManager.ShowDialog(14, 3);
        }
        //显示教程中的终点信息
        if (isTuto && currentPos.x == 11 && currentPos.y == 8)
        {
            isTuto = false;
            gridDetail.HideDetail();
            processManager.ShowDialog(17, 1);
        }
        //计算目标位置和旋转
        targetPos += direction * gridSize;
        Vector3 midPos = new Vector3(targetPos.x - direction.x * gridSize / 2,
            targetPos.y + yOffset, targetPos.z - direction.z * gridSize / 2);
        targetRot = direction == Vector3.right ? new Vector3(0, 0, -90) : direction == Vector3.back ? new Vector3(-90, 0, 0) : Vector3.zero;

        DOTween.Kill(DiceRoot);
        DOTween.Kill(Camera.main.transform);
        var sequence = DOTween.Sequence();
        sequence.Append(DiceRoot.DOPath(new Vector3[] { DiceRoot.position, midPos, targetPos }, moveTime, PathType.CatmullRom))
            .Join(DiceRoot.DORotate(targetRot, moveTime, RotateMode.WorldAxisAdd)).SetEase(moveEase)
            .OnComplete(() =>
            {
                OnMoveComplete(direction);
            });
        var camTransform = Camera.main.transform;
        Vector3 camTargetPos = new Vector3(camTransform.position.x + direction.x * xCameraMove,
            camTransform.position.y, camTransform.position.z + direction.z * zCameraMove);
        sequence.Join(camTransform.DOMove(camTargetPos, moveTime)).SetEase(Ease.OutBounce);
        sequence.InsertCallback(moveTime * 0.95f, () =>
        {
            //提前更新影响下一次预选的效果
            UpdatePreEffect();

            canPrepare = true;
        });
    }
    void RollRight()
    {
        currentRightMoveSteps++;
        //先保留原先下面骰子的位置
        var bottomSide = diceSides[DiceSide.Bottom];
        //再更新各个面的位置
        diceSides[DiceSide.Bottom] = diceSides[DiceSide.Right];
        diceSides[DiceSide.Bottom].GetComponent<DiceBase>().CurrentSide = DiceSide.Bottom;

        diceSides[DiceSide.Right] = diceSides[DiceSide.Top];
        diceSides[DiceSide.Right].GetComponent<DiceBase>().CurrentSide = DiceSide.Right;

        diceSides[DiceSide.Top] = diceSides[DiceSide.Left];
        diceSides[DiceSide.Top].GetComponent<DiceBase>().CurrentSide = DiceSide.Top;

        diceSides[DiceSide.Left] = bottomSide;
        diceSides[DiceSide.Left].GetComponent<DiceBase>().CurrentSide = DiceSide.Left;

        currentPos.y++;
        SetLayer();
    }
    void RollLeft()
    {
        currentLeftMoveSteps++;
        //先保留原先下面骰子的位置
        var bottomSide = diceSides[DiceSide.Bottom];
        //再更新各个面的位置
        diceSides[DiceSide.Bottom] = diceSides[DiceSide.Front];
        diceSides[DiceSide.Bottom].GetComponent<DiceBase>().CurrentSide = DiceSide.Bottom;

        diceSides[DiceSide.Front] = diceSides[DiceSide.Top];
        diceSides[DiceSide.Front].GetComponent<DiceBase>().CurrentSide = DiceSide.Front;

        diceSides[DiceSide.Top] = diceSides[DiceSide.Back];
        diceSides[DiceSide.Top].GetComponent<DiceBase>().CurrentSide = DiceSide.Top;

        diceSides[DiceSide.Back] = bottomSide;
        diceSides[DiceSide.Back].GetComponent<DiceBase>().CurrentSide = DiceSide.Back;

        currentPos.x++;
        SetLayer();
    }
    void OnMoveComplete(Vector3 direction)
    {
        isMoving = false;

        //拾取金币
        gridMapGenerator.CheckAndCollectCoin(currentPos);
        //更新影响下一次预选的效果
        UpdatePreEffect();
        //分数更新
        UpdateCurrentScore();

        if (remainingAutoMoveSteps == 0)
            isAutoMove = false;
        //关卡结算
        if (RemainingMoveSteps == 0)
        {
            if (!isBounce && !isGameOver)
                LevelSettle();
        }
        else if (2 < RemainingMoveSteps && RemainingMoveSteps < 10)
        {
            image.transform.gameObject.SetActive(true);
            if (processManager.currentScore < processManager.levelTargetScore * 0.9f)
            {
                image.GetComponent<Image>().material.SetColor("_Color", red);
            }
            else
            {
                image.GetComponent<Image>().material.SetColor("_Color", gold);
            }
            OriginIntensity += 0.125f;
            image.GetComponent<Image>().material.SetFloat("_GlowIntensity", OriginIntensity);
        }
        //更新UI
        UpdateRightDice();
        gridDetail.ChangeFrame(currentPos + new Vector2Int(1, 0), currentPos + new Vector2Int(0, 1));
        gridDetail.ResetUIBgScale();


        //处理待处理的移动方向
        //if (pendingMoveDirection != Vector3.zero)
        //{
        //    MoveAnimation(pendingMoveDirection);
        //    pendingMoveDirection = Vector3.zero;
        //}
        //if (pendingMoveDirections.Count > 0)
        //{
        //    MoveAnimation(pendingMoveDirections[0]);
        //    pendingMoveDirections.RemoveAt(0);
        //}
    }
    void UpdatePreEffect()
    {
        //以日期是否更新为标志判断是否需要更新
        if (!updatedDate)
        {
            RemainingMoveSteps--;
            updateDate();
            AfterTouchUpdate();
        }
    }
    void AfterTouchUpdate()
    {
        //移动后需要添加的效果
        effectCalculation.EffectAfterMoveComplete(diceSides[DiceSide.Bottom].GetComponent<DiceBase>(), currentPos);
        //更新地块接触次数
        GridType gridType = gridMapGenerator.grids[currentPos];
        var grid = GridManager.AllActiveGrids[gridType];
        grid.touchCount++;
    }
    void updateDate()
    {
        //更新星期
        currentTotalMoveSteps++;
        if (currentTotalMoveSteps % 3 == 0)
        {
            processManager.ChangeDate();
        }
        updatedDate = true;
    }
    //更新当前分数
    void UpdateCurrentScore()
    {
        float result = scoreVec.z;
        processManager.currentScore += result;
        AudioManager.Instance.PlaySfx("get_score");
        UIManager.addScoreOrCoins(result, true);
    }
    void LevelSettle()
    {
        isGameOver = true;
        isAutoMove = false;
        //隐藏地块详情
        gridDetail.HideDetail();
        processManager.changeState(ProcessState.LevelCompletion, ProcessState.None);
    }

    #endregion

    void ApplyRandomRotation()
    {
        isRolling = true;
        //旋转次数
        int rollCount = Random.Range(minRolls, maxRolls + 1);
        int fastRollCount = rollCount - 3;
        Sequence sequence = DOTween.Sequence();
        Vector3 accumulateRot = Vector3.zero;
        for (int i = 0; i < fastRollCount; i++)
        {
            //随机旋转角度
            float rotateParam = Random.value;
            Vector3 rot = rotateParam < 0.3f ? new Vector3(90, 0, 0) : rotateParam < 0.6f ? new Vector3(0, 90, 0) : new Vector3(0, 0, 90);
            accumulateRot += rot;
            sequence.Append(DiceRoot.DORotate(rot, initialRollTime, RotateMode.LocalAxisAdd)).SetEase(Ease.Linear).SetRelative();
        }

        float slowDownTime = initialRollTime;
        for (int i = 0; i < 5; i++)
        {
            //计算当前旋转时间
            slowDownTime *= 2f;
            //随机旋转角度
            float rotateParam = Random.value;
            Vector3 rot = rotateParam < 0.3f ? new Vector3(90, 0, 0) : rotateParam < 0.6f ? new Vector3(0, 90, 0) : new Vector3(0, 0, 90);
            sequence.Append(DiceRoot.DORotate(rot, slowDownTime, RotateMode.LocalAxisAdd)).SetEase(rollEase).SetRelative();
        }
        sequence.OnComplete(() =>
        {
            isRolling = false;
            currentRandomRotateTimes++;
            UpdateDiceSidesData();
            if (isPrepared)
            {
                if (preDir == Vector2.left)
                    CalculateScore(Vector3.back);
                else if (preDir == Vector2.right)
                    CalculateScore(Vector3.right);
            }
        });
    }
    void DisplayDiceBackOrNot(bool isDisplay)
    {
        //List<GameObject> frontSides = new(){
        //        diceSides[DiceSide.Front].gameObject,
        //        diceSides[DiceSide.Top].gameObject,
        //        diceSides[DiceSide.Right].gameObject,
        //    };
        if (isDisplay)
        {
            RightDiceOutline.sprite = Outlines[0];
            //foreach (var side in frontSides)
            //{
            //    side.SetActive(false);
            //}
            foreach (Transform dice in RightDiceRoot)
            {
                dice.GetComponent<RightDice>().DisplayBackSides(true);
            }
        }
        else
        {
            RightDiceOutline.sprite = Outlines[1];
            //foreach (var side in frontSides)
            //{
            //    side.SetActive(true);
            //}
            foreach (Transform dice in RightDiceRoot)
            {
                dice.GetComponent<RightDice>().DisplayBackSides(false);
            }
        }
    }
    public void ResetDiceData()
    {
        DiceSideDatas = new List<DiceSideData>() {
            new DiceSideData() { index = 0, points = new List<int>() { 1 }, addMode = PointAddMode.None, material = DiceMaterial.NoMaterial, seal = Seal.NoSeal },
            new DiceSideData() { index = 1, points = new List<int>() { 1 }, addMode = PointAddMode.None, material = DiceMaterial.NoMaterial, seal = Seal.NoSeal },
            new DiceSideData() { index = 2, points = new List<int>() { 2 }, addMode = PointAddMode.None, material = DiceMaterial.NoMaterial, seal = Seal.NoSeal },
            new DiceSideData() { index = 3, points = new List<int>() { 2 }, addMode = PointAddMode.None, material = DiceMaterial.NoMaterial, seal = Seal.NoSeal },
            new DiceSideData() { index = 4, points = new List<int>() { 3 }, addMode = PointAddMode.None, material = DiceMaterial.NoMaterial, seal = Seal.NoSeal },
            new DiceSideData() { index = 5, points = new List<int>() { 1 }, addMode = PointAddMode.None, material = DiceMaterial.NoMaterial, seal = Seal.NoSeal },
        };
    }
    void Bounce()
    {
        var seq = DOTween.Sequence();
        //todo:这里的弹跳效果还需要优化
        //seq.Append(DiceRoot.DOJump(
        //endValue: DiceRoot.position,   // 结束位置为当前的位置，表示来回
        //jumpPower: 1f,                 // 跳跃高度（上抛多高）
        //numJumps: 1,                   // 一次上抛下落
        //duration: 1f                   // 总时长
        //));
        Vector3 startPos = DiceRoot.position;
        float height = 1.5f;
        float duration = 1f;

        seq.Append(DOTween.To(
            () => 0f,
            t =>
            {
                // 抛物线：Y = 4h * t * (1 - t)，t从0到1时，y从0到h再回到0
                float yOffset = 4 * height * t * (1 - t);
                DiceRoot.position = new Vector3(startPos.x, startPos.y + yOffset, startPos.z);
            },
            1f,
            duration
        ));
        seq.AppendInterval(0.2f);
        seq.OnComplete(() =>
        {
            //算分加分
            var dice = diceSides[DiceSide.Bottom].GetComponent<DiceBase>();
            CalculateScore(dice, currentPos);
            AfterTouchUpdate();
            UpdateCurrentScore();
        });
    }
    /// <summary>
    /// 触发弹跳
    /// </summary>
    public void TriggerBounce()
    {
        if (Random.Range(0, 2) == 0 && currentBounceCount < maxBounceCount)
        {
            isBounce = true;
            //奖池还在累加
            Bounce();
            currentBounceCount++;
        }
        else
        {
            //结束弹跳
            isBounce = false;
            currentBounceCount = 0;
            //在最后一格弹跳导致暂时没结算的情况，需要在这结算
            if (RemainingMoveSteps == 0 && !isGameOver)
            {
                LevelSettle();
            }
        }
    }
}