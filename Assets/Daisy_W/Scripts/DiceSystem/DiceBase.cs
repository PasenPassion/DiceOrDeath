using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;


public enum DiceSide
{
    Front,
    Back,
    Top,
    Bottom,
    Left,
    Right

}
public enum PointAddMode
{
    Coexist,//合并
    None
}
public enum Seal
{
    NoSeal,
    CoinAdd2,
    NextMultiply3,
    GridScoreAddPermanently,
    GradeAddPermanently,
    Bounce
}
public enum DiceMaterial
{
    NoMaterial,
    ScoreMultiply2,
    PointAdd2,
    GridAdd40,
    GradeAdd,
    TouchEndMultiply
}
public class DiceBase : MonoBehaviour
{
    [SerializeField] private DiceSide currentSide;
    [SerializeField] private int index;//每个面唯一不变的索引
                                       //每个面对应的点数不变
    [SerializeField] private List<int> points;
    [SerializeField] private PointAddMode addMode;
    [SerializeField] private Seal seal;
    [SerializeField] private DiceMaterial material;
    //以下为额外属性
    [SerializeField] int addCoinNum = 0;//通过印章已经获得的金币数量
    private DiceManager diceManager;

    public void Initialize(DiceManager diceManager, DiceSide side, 
        int index, List<int> points, PointAddMode addMode, 
        DiceMaterial material = DiceMaterial.NoMaterial, Seal seal = Seal.NoSeal)
    {
        this.diceManager = diceManager;
        currentSide = side;
        this.index = index;
        this.points = points;
        this.addMode = addMode;
        this.material = material;
        this.seal = seal;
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
    public DiceMaterial Material
    {
        get => material;
        set => material = value;
    }
    public Seal Seal
    {
        get => seal;
        set => seal = value;
    }
    public int AddCoinNum
    {
        get => addCoinNum;
        set => addCoinNum = value;
    }

}

