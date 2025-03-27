using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum DiceEffectType
{

}
public enum GridEffectType
{

}
public enum ConstructionType
{
    Dice,
    Grid,
    Both
}
public class ConstructionSystem : MonoBehaviour
{
    ProcessManager processManager;
    ConstructionType constructionType = ConstructionType.Both;
    int money;
    [Header("当前刷新次数")]
    public int updateTimes = 0;
    void Start()
    {
        processManager = FindObjectOfType<ProcessManager>();
        money = processManager.money;
    }
}
