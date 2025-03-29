using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum DiceEffectType
{

}

public enum ConstructionType
{
    Dice,
    GridEffect,//格子效果
    GridProbability//格子概率

}
public class ConstructionSystem : MonoBehaviour
{
    ProcessManager processManager;
    //ConstructionType constructionType = ConstructionType.GridEffect;
    int money;
    [Header("当前刷新次数")]
    public int updateTimes = 0;
    void Start()
    {
        processManager = FindObjectOfType<ProcessManager>();
        money = processManager.money;
    }
}
