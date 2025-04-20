using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using EasyTransition;
using Unity.VisualScripting;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;

//结算达标后先进入新关卡，在进入新关卡后出现构筑界面
public enum ProcessState
{
    DiceConstruction,//骰子构筑
    GridEffectConstruction,//格子效果构筑
    GridProbabilityConstruction,//格子概率构筑
    EnterNewLevel,//进入新关卡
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
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI CS_coinsText;
    public Image settleImage;

    [Header("骰子管理器")]
    public DiceManager diceManager;
    //[Header("格子管理器")]
    //public GridManager gridManager;
    [Header("骰子构筑系统")]
    public DiceConstructionSystem diceConstructionSystem;
    [Header("格子效果构筑系统")]
    public GridEffectCS gridEffectCS;
    [Header("格子概率构筑系统")]
    public GridGailvCS gridProbabilityCS;
    [Header("地图生成器")]
    public GameObject GridsGenerator;
    [Header("游戏地图类")]
    public GridMapGenerator gridMapGenerator;
    [Header("效果计算器")]
    public EffectCalculation effectCalculation;

    [Header("玩家可移动步数")]
    public int maxMoveTimes = 21;
    [Header("玩家金币数")]
    public int coins = 0;

    [Header("结算界面图片")]
    public Sprite[] settleSprites;

    float settleTime = 2.5f;
    public bool isNewGame = true;//是否是新流程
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

        if (isNewGame)
        {
            changeState(ProcessState.GridEffectConstruction, ProcessState.GridProbabilityConstruction);
            //changeState(ProcessState.DiceConstruction, ProcessState.GridEffectConstruction);
        }
    }
    public void changeState(ProcessState state, ProcessState nextState)
    {
        Debug.Log($"change {state}");
        switch (state)
        {
            case ProcessState.GridEffectConstruction:
                DisplayGridEffectConstructionWindow(nextState);
                break;

            case ProcessState.GridProbabilityConstruction:
                if (!isNewGame)
                    DisplayGridProbabilityConstructionWindow(ProcessState.EnterNewLevel);
                else
                    DisplayGridProbabilityConstructionWindow(ProcessState.GenerateMap);
                break;

            case ProcessState.DiceConstruction:
                DisplayDiceConstructionWindow(nextState);
                break;

            case ProcessState.EnterNewLevel:
                EnterNewLevel();
                break;

            case ProcessState.GenerateMap:
                GenerateMap(ProcessState.GameStart);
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

    /// <summary>
    /// 显示格子效果构筑窗口
    /// </summary>
    void DisplayGridEffectConstructionWindow(ProcessState nextState)
    {
        CS_coinsText.gameObject.SetActive(true);
        UpdateCS_CoinsText();
        processState = ProcessState.GridEffectConstruction;
        gridEffectCS.gameObject.SetActive(true);
        gridEffectCS.IdentifyNextProcess(nextState);
    }
    /// <summary>
    /// 显示格子概率构筑窗口
    /// </summary>
    void DisplayGridProbabilityConstructionWindow(ProcessState nextState)
    {
        CS_coinsText.gameObject.SetActive(true);
        UpdateCS_CoinsText();
        processState = ProcessState.GridProbabilityConstruction;
        gridProbabilityCS.gameObject.SetActive(true);
        gridProbabilityCS.IdentifyNextProcess(nextState);
    }
    /// <summary>
    /// 显示骰子构筑窗口
    /// </summary>
    void DisplayDiceConstructionWindow(ProcessState nextState)
    {
        CS_coinsText.gameObject.SetActive(true);
        UpdateCS_CoinsText();
        processState = ProcessState.DiceConstruction;
        diceConstructionSystem.IdentifyNextProcess(nextState);
    }
    void GenerateMap(ProcessState nextState)
    {
        CS_coinsText.gameObject.SetActive(false);
        processState = ProcessState.GenerateMap;
        gridMapGenerator.StartGenerate(nextState);
    }
    void GameStart()
    {
        //开始第一次游戏后不视为新流程
        if (isNewGame)
        {
            isNewGame = false;
        }
        SetUI(true);
        processState = ProcessState.GameStart;
        diceManager.GameStart();
    }
    /// <summary>
    /// 结算
    /// </summary>
    void Settle()
    {
        processState = ProcessState.LevelCompletion;
        if (currentScore >= levelTargetScore)
        {
            if (currentLevel == 40)
            {
                //显示胜利结算界面
                DisplaySettleImage(settleSprites[0]);
                changeState(ProcessState.EndGame, ProcessState.None);
                return;
            }
            //胜利进入构筑界面
            DisplayConstrutionWindow();
        }
        else
        {
            //失败
            //DisplaySettleImage(settleSprites[1]);
            settleImage.gameObject.SetActive(true);
            settleImage.GetComponent<Animator>().SetTrigger("lose");
            changeState(ProcessState.EndGame, ProcessState.None);
        }
    }
    void EnterNewLevel()
    {
        TransitionManager.Instance.LoadScene(2, TransitionName, 0f);
    }
    void DisplaySettleImage(Sprite sprite)
    {
        settleImage.sprite = sprite;
        settleImage.color = new Color(1, 1, 1, 0);
        settleImage.gameObject.SetActive(true);
        settleImage.DOFade(1, 1f);
    }
    void GameOver()
    {
        processState = ProcessState.EndGame;
        SceneManager.sceneLoaded -= ChangeLevel;
        TransitionManager.Instance.LoadScene(1, TransitionName, settleTime);//返回主界面
        Destroy(gameObject);
        ResetData();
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
        if (amount > 0)
            effectCalculation.addScoreOrCoins(amount, false);
        else
            coinsText.text = "Coins: " + coins;

        UpdateCS_CoinsText();
    }
    #endregion
    /// <summary>
    /// 生成完地图传递格子数据
    /// </summary>
    /// <param name="grids"></param>
    public void SetGrids(Dictionary<Vector2Int, GridType> grids)
    {
        effectCalculation.SetGrids(grids);
    }
    //重置静态数据
    void ResetData()
    {
        GridEffectCS.AllActiveGrids.Clear();
        gridEffectCS.ResetGridsValue();
        DiceManager.DiceSideDatas = new List<DiceSideData>() {
            new DiceSideData() { index = 0, points = new List<int>() { 1 }, addMode = PointAddMode.None, material = DiceMaterial.None, seal = Seal.None },
            new DiceSideData() { index = 1, points = new List<int>() { 1 }, addMode = PointAddMode.None, material = DiceMaterial.None, seal = Seal.None },
            new DiceSideData() { index = 2, points = new List<int>() { 2 }, addMode = PointAddMode.None, material = DiceMaterial.None, seal = Seal.None },
            new DiceSideData() { index = 3, points = new List<int>() { 2 }, addMode = PointAddMode.None, material = DiceMaterial.None, seal = Seal.None },
            new DiceSideData() { index = 4, points = new List<int>() { 3 }, addMode = PointAddMode.None, material = DiceMaterial.None, seal = Seal.None },
            new DiceSideData() { index = 5, points = new List<int>() { 4 }, addMode = PointAddMode.None, material = DiceMaterial.None, seal = Seal.None },
            };
    }
    void ChangeLevel(Scene scene, LoadSceneMode mode)
    {
        //重新赋值管理器
        diceManager = FindObjectOfType<DiceManager>();
        //gridManager = FindObjectOfType<GridManager>();
        gridMapGenerator = FindObjectOfType<GridMapGenerator>();
        effectCalculation = FindObjectOfType<EffectCalculation>();

        currentLevel++;
        //TODO:根据关卡信息初始化分数等信息
        levelTargetScore += 100;
        currentScore = 0;
        SetUI(false);

        diceConstructionSystem = FindObjectOfType<DiceConstructionSystem>();
        //diceConstructionSystem.gameObject.SetActive(false);
        gridEffectCS = FindObjectOfType<GridEffectCS>();
        gridEffectCS.gameObject.SetActive(false);
        gridProbabilityCS = FindObjectOfType<GridGailvCS>();
        gridProbabilityCS.gameObject.SetActive(false);

    }
    void DisplayConstrutionWindow()
    {
        //根据关卡数显示不同的构筑窗口（每4关一循环）

        if ((currentLevel - 1) % 4 == 0)
        {
            changeState(ProcessState.GridEffectConstruction, ProcessState.EnterNewLevel);
        }
        else if ((currentLevel - 1) % 4 == 1)
        {
            changeState(ProcessState.GridEffectConstruction, ProcessState.GridProbabilityConstruction);
        }
        else if ((currentLevel - 1) % 4 == 2)
        {
            changeState(ProcessState.GridEffectConstruction, ProcessState.EnterNewLevel);
        }
        else if ((currentLevel - 1) % 4 == 3)
        {
            changeState(ProcessState.DiceConstruction, ProcessState.GridProbabilityConstruction);
        }

    }
    void SetUI(bool isActivate)
    {
        levelText = effectCalculation.levelText;
        scoreText = effectCalculation.scoreText;
        coinsText = effectCalculation.coinsText;
        CS_coinsText = effectCalculation.CS_coinsText;
        settleImage = effectCalculation.settleImage;

        levelText.gameObject.SetActive(isActivate);
        scoreText.gameObject.SetActive(isActivate);
        coinsText.gameObject.SetActive(isActivate);
        settleImage.gameObject.SetActive(false);

        levelText.text = "Level " + currentLevel;
        scoreText.text = "Score: " + currentScore + "/" + levelTargetScore;
        coinsText.text = "Coins: " + coins;
    }
    public void UpdateCS_CoinsText()
    {
        string moneyStr = coins.ToString();
        string moneytext = "Coins: <sprite=10>";
        foreach (char c in moneyStr)
        {
            moneytext = moneytext + "<sprite=" + c + ">";
        }
        CS_coinsText.text = moneytext;
    }
    private void OnApplicationQuit()
    {
        gridEffectCS.ResetGridsValue();
    }
}
