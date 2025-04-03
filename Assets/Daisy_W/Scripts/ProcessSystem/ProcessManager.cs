using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using EasyTransition;

//结算达标后先进入新关卡，在进入新关卡后出现构筑界面
public enum ProcessState
{
    DiceConstruction,//骰子构筑
    GridEffectConstruction,//格子效果构筑
    GridProbabilityConstruction,//格子概率构筑
    GenerateMap,//生成地图
    GameStart,//游戏开始
    LevelCompletion,//关卡结算
    EndGame,//游戏结束
    None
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
    public ProcessState processState = ProcessState.GridEffectConstruction;
    [Header("场景切换ID")]
    public string TransitionName;
    [Header("关卡信息")]
    public int currentLevel = 0;
    public float currentScore = 0;
    public int levelTargetScore;

    [Header("骰子管理器")]
    public DiceManager diceManager;
    [Header("格子管理器")]
    public GridManager gridManager;
    [Header("骰子构筑系统")]
    public DiceConstructionSystem diceConstructionSystem;
    //TODO:格子效果构筑系统
    [Header("格子效果构筑系统")]
    //TODO:格子概率构筑系统
    [Header("格子概率构筑系统")]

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
        //TODO:格子管理器
        //gridManager = FindObjectOfType<GridManager>();

        //TODO:游戏刚开始显示格子效果构筑窗口
        //changeState(ProcessState.GridEffectConstruction, ProcessState.GridProbabilityConstruction);
        changeState(ProcessState.DiceConstruction, ProcessState.GameStart);
    }
    public void changeState(ProcessState state, ProcessState nextState)
    {
        switch (state)
        {
            case ProcessState.GridEffectConstruction:
                DisplayGridEffectConstructionWindow(nextState);
                break;
            case ProcessState.GridProbabilityConstruction:
                DisplayGridProbabilityConstructionWindow();
                break;
            case ProcessState.DiceConstruction:
                DisplayDiceConstructionWindow(nextState);
                break;
            case ProcessState.GenerateMap:
                GenerateMap();
                break;
            case ProcessState.GameStart:
                GameStart();
                break;
            case ProcessState.LevelCompletion:
                Settle();
                break;
            case ProcessState.EndGame:
                GameOver();
                break;
            default:
                break;
        }
    }
    #region 状态相关函数
    void GenerateMap()
    {
        //TODO:生成地图
        changeState(ProcessState.GameStart, ProcessState.None);
    }
    /// <summary>
    /// 显示格子效果构筑窗口
    /// </summary>
    void DisplayGridEffectConstructionWindow(ProcessState nextState)
    {
        processState = ProcessState.GridEffectConstruction;
        //如果是初始构筑则在该窗口关闭后显示格子概率构筑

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
    void DisplayDiceConstructionWindow(ProcessState nextState)
    {
        diceConstructionSystem.gameObject.SetActive(true);
        diceConstructionSystem.IdentifyNextProcess(nextState);
    }
    void GameStart()
    {
        diceManager.GameStart();
    }
    /// <summary>
    /// 结算
    /// </summary>
    void Settle()
    {
        if (currentScore >= levelTargetScore)
        {
            //胜利切换界面
            Debug.Log("Congratulations! You have completed the level!");
            TransitionManager.Instance.LoadScene(1, TransitionName, 0f);
        }
        else
        {
            //失败
            Debug.Log("Sorry, you failed to complete this level.");
            changeState(ProcessState.EndGame, ProcessState.None);
        }
    }
    void GameOver()
    {
        Debug.Log("Game Over!");
        TransitionManager.Instance.LoadScene(0, TransitionName, 0f);
    }
    #endregion
    #region 金币相关函数
    public bool isEnoughCoins(int cost)
    {
        if (coins >= cost)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public void ChangeCoinsNumber(int amount)
    {
        coins += amount;
    }
    #endregion
    void ChangeLevel(Scene scene, LoadSceneMode mode)
    {
        currentLevel++;
        //TODO:根据关卡信息初始化分数等信息
        levelTargetScore += 100;
        currentScore = 0;

        //根据关卡数显示不同的构筑窗口
        diceConstructionSystem = FindObjectOfType<DiceConstructionSystem>();
        //TODO:先全失活
        //diceConstructionSystem.gameObject.SetActive(false);

        if ((currentLevel - 1) % 4 == 0)
        {
            changeState(ProcessState.GridEffectConstruction, ProcessState.None);
        }
        else if ((currentLevel - 1) % 4 == 1)
        {
            changeState(ProcessState.GridEffectConstruction, ProcessState.GridProbabilityConstruction);
        }
        else if ((currentLevel - 1) % 4 == 2)
        {
            changeState(ProcessState.GridEffectConstruction, ProcessState.None);
        }
        else if ((currentLevel - 1) % 4 == 3)
        {
            changeState(ProcessState.DiceConstruction, ProcessState.GridProbabilityConstruction);
        }
    }
}
