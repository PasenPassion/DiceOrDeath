using Daisy.DiceSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum ProcessState
{
    StartGame,//开始新流程
    FirstConstruction,//初始构筑
    LevelCompletion,//关卡结算
    DiceConstruction,//骰子构筑
    GridEffectConstruction,//格子效果构筑
    GridProbabilityConstruction,//格子概率构筑
    EndGame,//游戏结束
    ChangeLevel//切换关卡
}
public class ProcessManager : MonoBehaviour
{
    public static ProcessManager Instance;
    public int currentLevel = 1;
    public int levelTargetScore;
    public DiceManager diceManager;
    [Header("玩家可移动步数")]
    public int maxMoveTimes = 21;
    [Header("玩家金币数")]
    public int money = 0;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoad;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        diceManager = FindObjectOfType<DiceManager>();
    }

    void Update()
    {

    }
    void OnSceneLoad(Scene scene, LoadSceneMode mode)
    {
        currentLevel++;
        Debug.Log("Current Level: " + currentLevel);
    }
}
