using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class TEST : MonoBehaviour
{
    public Transform DiceRoot;
    Vector2Int currentPos;
    public Vector3 targetPos;
    Vector3 targetRot;
    float gridSize = 1.2f;
    public bool isMoving;
    public float moveTime = 0.5f;
    public Ease moveEase = Ease.OutCubic;
    public float xCameraMove = 2f;
    public float zCameraMove = 2f;
    public float yOffset = 0.5f;
    public Dictionary<DiceSide, GameObject> diceSides;
    List<Transform> frontSides = new();
    List<Transform> backSides = new();

    private void Start()
    {
        diceSides = new Dictionary<DiceSide, GameObject>();
        foreach (Transform child in DiceRoot)
        {
            DiceSide side = GetSideType(child);
            diceSides.Add(side, child.gameObject);
            child.GetComponent<DiceBase>().CurrentSide = side;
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
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            Move(Vector3.back);
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            Move(Vector3.right);
        }
    }
    void Move(Vector3 direction)
    {

        MoveAnimation(direction);

    }
    void MoveAnimation(Vector3 direction)
    {
        isMoving = true;

        //更新数据
        if (direction == Vector3.right)
        {
            RollRight();
        }
        else if (direction == Vector3.back)
        {
            RollFront();
        }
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
                OnMoveComplete(direction);
            });
        var camTransform = Camera.main.transform;
        Vector3 camTargetPos = new Vector3(camTransform.position.x + direction.x * xCameraMove,
            camTransform.position.y, camTransform.position.z + direction.z * zCameraMove);
        sequence.Join(camTransform.DOMove(camTargetPos, moveTime)).SetEase(Ease.OutBounce);
    }
    void OnMoveComplete(Vector3 direction)
    {
        isMoving = false;
    }
    void RollRight()
    {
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
    }
    void RollFront()
    {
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
    }
   
}
