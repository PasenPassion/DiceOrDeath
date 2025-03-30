using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Daisy.DiceSystem
{
    public enum DiceSide
    {
        Front,
        Back,
        Left,
        Right,
        Top,
        Bottom
    }
    public enum PointAddMode
    {
        Coexist,//合并
        None
    }
    public enum UpdateType
    {
        Multiply2,

        NextMultiply3,
    }
    public class DiceBase : MonoBehaviour, IPointerEnterHandler
    {
        [SerializeField] private DiceSide currentSide;
        [SerializeField] private int index;//每个面唯一不变的索引
        //每个面对应的点数不变
        [SerializeField] private List<int> points;
        [SerializeField] private PointAddMode addMode;
        [SerializeField] protected bool isUpgraded;
        private DiceManager diceManager;
        public void Initialize(DiceManager diceManager, DiceSide side, int index, List<int> points, PointAddMode addMode, bool isUpgraded)
        {
            this.diceManager = diceManager;
            currentSide = side;
            this.index = index;
            this.points = points;
            this.addMode = addMode;
            this.isUpgraded = isUpgraded;

        }
        public DiceSide CurrentSide
        {
            get => currentSide;
            set => currentSide = value;
        }
        public List<int> Points
        {
            get { return points; }
            set { Points = value; }
        }
        public void AddPoint(int point)
        {
            points.Add(point);
        }


        public PointAddMode AddMode
        {
            get => addMode;
            set => addMode = value;
        }
        public bool IsUpgrade
        {
            get => isUpgraded;
            set => isUpgraded = value;
        }



        public void OnPointerEnter(PointerEventData eventData)
        {
            Debug.Log("OnPointerEnter:" + currentSide.ToString());
        }
    }
}
