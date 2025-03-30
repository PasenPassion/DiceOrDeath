using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

namespace Daisy.DiceSystem
{
    [System.Serializable]
    public class DiceSideData
    {
        public int index;
        public List<int> points;
        public PointAddMode addMode;
        public DiceMaterial material;
        public Seal seal;
    }
    public enum InputType
    {
        FrontMove,
        RightMove,
        DisplayDiceBack,//按住S显示后三面
        DontDisplayDiceBack,//松开S
        RollDice,//在场景中翻滚骰子
        None
    }
    public class DiceManager : MonoBehaviour
    {
        [Header("进程管理属性")]
        public ProcessManager processManager;
        [Header("效果计算脚本")]
        public EffectCalculation effectCalculation;
        [Header("剩余可移动步数")]
        public int RemainingMoveSteps = 21;

        //初始化骰子数据包，索引与子物体排序相同
        public static List<DiceSideData> DiceSideDatas = new List<DiceSideData>() {
            new DiceSideData() { index = 0, points = new List<int>() { 1 }, addMode = PointAddMode.None, material = DiceMaterial.None, seal = Seal.None },
            new DiceSideData() { index = 1, points = new List<int>() { 1 }, addMode = PointAddMode.None, material = DiceMaterial.None, seal = Seal.None },
            new DiceSideData() { index = 2, points = new List<int>() { 2 }, addMode = PointAddMode.None, material = DiceMaterial.None, seal = Seal.None },
            new DiceSideData() { index = 3, points = new List<int>() { 2 }, addMode = PointAddMode.None, material = DiceMaterial.None, seal = Seal.None },
            new DiceSideData() { index = 4, points = new List<int>() { 3 }, addMode = PointAddMode.None, material = DiceMaterial.None, seal = Seal.None },
            new DiceSideData() { index = 5, points = new List<int>() { 4 }, addMode = PointAddMode.None, material = DiceMaterial.None, seal = Seal.None },
            };

        [Header("骰子相关属性")]
        public Transform DiceRoot;
        //按前后左右上下排序
        [SerializeField] private Dictionary<DiceSide, Transform> diceSides = new();
        List<DiceBase> diceSidesScripts = new();

        Vector2Int dicePos = new Vector2Int(0, 0);
        public float gridSize = 1.2f;
        [Header("坐标和移动相关属性")]
        [Tooltip("当前右移步数")]
        public int currentRightMoveSteps = 0;
        [Tooltip("当前前移步数")]
        public int currentfrontMoveSteps = 0;

        Vector2Int currentPos = new Vector2Int(0, 0);
        [SerializeField] float xCameraMove = 0.5f;
        [SerializeField] float zCameraMove = 0.5f;
        [SerializeField] float yOffset = 0.23f;
        [SerializeField] float moveTime = 0.5f;
        [SerializeField] Ease moveEase = Ease.Linear;
        bool isMoving = false;
        Vector3 targetPos;
        Vector3 targetRot;
        //待处理的移动方向
        List<Vector3> pendingMoveDirections = new();

        bool isRolling = false;
        [Header("翻滚到随机度数相关属性")]
        [SerializeField] int maxRandomRotateTimes = 3;
        [SerializeField] int currentRandomRotateTimes = 0;
        [SerializeField] int maxRolls = 20;
        [SerializeField] int minRolls = 15;
        //初始翻滚时间和末尾翻滚时间，实现一个渐渐慢下来的翻滚效果
        [SerializeField] float initialRollTime = 0.02f;
        [SerializeField] Ease rollEase;

        public InputType CurrentInputType { get; set; }//当前操作
        void Start()
        {
            processManager = ProcessManager.Instance;
            effectCalculation = FindObjectOfType<EffectCalculation>();
            CurrentInputType = InputType.None;
            //初始时随机旋转骰子
            ApplyRandomRotation();
            //把骰子各面的脚本添加进字典并初始化各个面
        }
        void UpdateDiceSides()
        {
            //游戏刚开始的初始化
            if (diceSides.Count == 0)
            {
                for (int i = 0; i < DiceRoot.childCount; i++)
                {
                    //该面的游戏物体
                    var child = DiceRoot.GetChild(i);
                    //该面是哪个面
                    var side = GetSideType(child);
                    diceSides.Add(side, child);
                    //读取数据包
                    var sideData = DiceSideDatas[i];
                    child.GetComponent<DiceBase>().Initialize(this, side, sideData.index, sideData.points, sideData.addMode, sideData.material, sideData.seal);
                }
            }
            //游戏中途旋转后的更新
            else
            {
                for (int i = 0; i < DiceRoot.childCount; i++)
                {
                    //该面的游戏物体
                    var child = DiceRoot.GetChild(i);
                    //该面是哪个面
                    var side = GetSideType(child);
                    //更新字典
                    diceSides[side] = child;
                    diceSides[side].GetComponent<DiceBase>().CurrentSide = side;
                }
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
                UpdateDiceSides();
            });
        }
        void CheckInput()
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                CurrentInputType = InputType.FrontMove;
            }
            else if (Input.GetKeyDown(KeyCode.D))
            {
                CurrentInputType = InputType.RightMove;
            }
            else if (Input.GetKey(KeyCode.S))
            {
                CurrentInputType = InputType.DisplayDiceBack;
            }
            else if (Input.GetKeyUp(KeyCode.S))
            {
                CurrentInputType = InputType.DontDisplayDiceBack;
            }
            else if (Input.GetKeyDown(KeyCode.W))
            {
                CurrentInputType = InputType.RollDice;
            }
            else
            {
                CurrentInputType = InputType.None;
            }
        }
        void Update()
        {
            CheckInput();
            if (CurrentInputType != InputType.None && !isRolling)
            {
                DisplayDiceBackOrNot(false);
                switch (CurrentInputType)
                {
                    //TODO:需要先判断能否移动
                    case InputType.FrontMove:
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


        }
        /// <summary>
        /// 构筑添加效果
        /// </summary>
        /// <param name="diceSideIndex"></param>
        /// <param name="effectType"></param>
        public void AddEffect(int diceSideIndex, DiceEffectType effectType)
        {
            //读取该索引（子物体序号）对应的骰子面
        }
        void Move(Vector3 direction)
        {
            //先判断是否可以移动
            RemainingMoveSteps--;
            if (RemainingMoveSteps < 0)
            {
                return;
            }

            //动画
            if (!isMoving)
            {
                MoveAnimation(direction);
            }
            else
            {
                pendingMoveDirections.Add(direction);
            }
            if (direction == Vector3.right)
            {
                RollRight();
            }
            else if (direction == Vector3.back)
            {
                RollFront();
            }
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
        }
        void RollFront()
        {
            currentfrontMoveSteps++;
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
        }
        void MoveAnimation(Vector3 direction)
        {
            isMoving = true;
            //计算目标位置和旋转
            targetPos += direction * gridSize;
            Vector3 midPos = new Vector3(targetPos.x - direction.x * gridSize / 2,
                targetPos.y + yOffset, targetPos.z - direction.z * gridSize / 2);
            targetRot = direction == Vector3.right ? new Vector3(0, 0, -90) : direction == Vector3.back ? new Vector3(-90, 0, 0) : Vector3.zero;

            var sequence = DOTween.Sequence();
            sequence.Append(DiceRoot.DOPath(new Vector3[] { DiceRoot.position, midPos, targetPos }, moveTime, PathType.CatmullRom)).
                Join(DiceRoot.DORotate(targetRot, moveTime, RotateMode.WorldAxisAdd)).SetEase(moveEase).
                OnComplete(() =>
                {
                    OnMoveComplete();
                });
            var camTransform = Camera.main.transform;
            Vector3 camTargetPos = new Vector3(camTransform.position.x + direction.x * xCameraMove,
                camTransform.position.y, camTransform.position.z + direction.z * zCameraMove);
            sequence.Join(camTransform.DOMove(camTargetPos, moveTime)).SetEase(Ease.OutBounce);
        }
        void OnMoveComplete()
        {
            isMoving = false;
            //处理待处理的移动方向
            if (pendingMoveDirections.Count > 0)
            {
                MoveAnimation(pendingMoveDirections[0]);
                pendingMoveDirections.RemoveAt(0);
            }
            //TODO:读取地图信息，拾取金币
            var dice = diceSides[DiceSide.Bottom].GetComponent<DiceBase>();
            effectCalculation.CalculateFinalEffect(dice, currentPos);
        }
        void DisplayDiceBackOrNot(bool isDisplay)
        {
            List<GameObject> frontSides = new(){
                diceSides[DiceSide.Front].gameObject,
                diceSides[DiceSide.Top].gameObject,
                diceSides[DiceSide.Right].gameObject,
            };

            List<GameObject> backSides = new() {
                diceSides[DiceSide.Back].gameObject,
                diceSides[DiceSide.Bottom].gameObject,
                diceSides[DiceSide.Left].gameObject,
            };
            if (isDisplay)
            {
                foreach (var side in frontSides)
                {
                    side.SetActive(false);
                }
            }
            else
            {
                foreach (var side in frontSides)
                {
                    side.SetActive(true);
                }
            }
        }
    }
}
