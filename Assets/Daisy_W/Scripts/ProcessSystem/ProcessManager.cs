using Daisy.DiceSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

//结算达标后先进入新关卡，在进入新关卡后出现构筑界面
public enum ProcessState
{
    StartGame,//开始新流程
    DiceConstruction,//骰子构筑
    GridEffectConstruction,//格子效果构筑
    GridProbabilityConstruction,//格子概率构筑
    GenerateMap,//生成地图
    LevelCompletion,//关卡结算
    EndGame,//游戏结束
}

public enum ConstructionType
{
    Dice,
    GridEffect,//格子效果
    GridProbability//格子概率

}
public class ProcessManager : MonoBehaviour
{
    public static ProcessManager Instance;
    public ProcessState processState = ProcessState.StartGame;
    public int currentLevel = 1;
    public int levelTargetScore;

    [Header("骰子管理器")]
    public DiceManager diceManager;
    [Header("格子管理器")]
    public GridManager gridManager;

    [Header("玩家可移动步数")]
    public int maxMoveTimes = 21;
    [Header("玩家金币数")]
    public int coins = 0;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            SceneManager.sceneLoaded += ChangeLevel;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        diceManager = FindObjectOfType<DiceManager>();
        //游戏刚开始显示格子效果构筑窗口
        changeState(ProcessState.GridEffectConstruction, true);
    }
    public void changeState(ProcessState state, bool isStart)
    {
        switch (state)
        {
            case ProcessState.GridEffectConstruction:
                DisplayGridEffectConstructionWindow(true);
                break;
            case ProcessState.GridProbabilityConstruction:
                DisplayGridProbabilityConstructionWindow();
                break;
            case ProcessState.DiceConstruction:
                DisplayDiceConstructionWindow();
                break;
            case ProcessState.LevelCompletion:
                break;
            case ProcessState.EndGame:
                break;
            default:
                break;
        }
    }
    /// <summary>
    /// 显示格子效果构筑窗口
    /// </summary>
    void DisplayGridEffectConstructionWindow(bool isStart)
    {
        processState = ProcessState.GridEffectConstruction;
        //如果是初始构筑则在该窗口关闭后显示格子概率构筑
        if (isStart)
        {

        }
    }
    /// <summary>
    /// 显示格子概率构筑窗口
    /// </summary>
    void DisplayGridProbabilityConstructionWindow()
    {
        processState = ProcessState.GridProbabilityConstruction;

    }
    /// <summary>
    /// 显示骰子构筑窗口
    /// </summary>
    void DisplayDiceConstructionWindow()
    {

    }
    void ChangeLevel(Scene scene, LoadSceneMode mode)
    {
        currentLevel++;
        //新关卡开启时重置格子的触摸次数
        foreach (var grid in GridManager.AllActiveGrids)
        {
            grid.Value.touchCount = 0;
        }
        Debug.Log("Current Level: " + currentLevel);
    }
}
