using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum DiceEffectType
{
    ChangePoint,
    Coexist,
    Upgrade
}
public enum ChangePointType
{
    ChangePoint1,
    ChangePoint2,
    ChangePoint3,
    ChangePoint4,
}
public enum CoexistType
{
    Coexist1,
    Coexist2,
    Coexist3,
    Coexist4,
}
public enum UpgradeType
{
    ScoreMultiply2,
    PointAdd2,
    GridAdd40,
    CoinAdd2,
    NextMultiply3,
}
public class DiceConstructionSystem : MonoBehaviour
{
    ProcessManager processManager;
    //ConstructionType constructionType = ConstructionType.GridEffect;
    int coins;
    //[Header("当前刷新次数")]
    //public int updateTimes = 0;
    void Start()
    {
        processManager = FindObjectOfType<ProcessManager>();
        coins = processManager.coins;
    }
}
