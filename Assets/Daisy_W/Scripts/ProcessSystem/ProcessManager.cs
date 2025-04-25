using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using EasyTransition;
using Unity.VisualScripting;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;

public enum GridType
{
    XuTai,//原生
    HolyMother,//圣母
    QiQi,//偏心
    XueMeng,
    TaiYi,//专一
    LingShu,
    YiShu,//金币
    YongDao,//机制1
    ChuJia,//机制2
    TaiQi,//机制3
}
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
[Tooltip("所有debuff效果，方便字典读取")]
public enum Debuff
{
    None,
    ChiLun,
    AnXi,
    DuShenJiJia,
    HuiYueLianJia,
    GuShenShiTaiLv,
    ShuangShengKuiNongZhou,
    JinShu,
    FuDuJi,
    YeGongYan
}
public enum levelInfo
{
    Normal,
    Hard,
    Boss
}
public class ProcessManager : MonoBehaviour
{
    #region         变量
    public static ProcessManager Instance;
    public ProcessState processState = ProcessState.GridEffectConstruction;
    [Header("场景切换方式")]
    public string TransitionName;
    [Header("关卡信息")]
    public int currentLevel = 0;
    [Tooltip("星期显示")]
    public Dictionary<int, string> dates = new()
    {
        {1,"周一"},
        {2,"周二"},
        {3,"周三"},
        {4,"周四"},
        {5,"周五"},
        {6,"周六"},
        {7,"周日"}
    };
    public int currentDate = 1;
    public float currentScore = 0;
    public int levelTargetScore;

    static List<Debuff> DateDebuffType = new()
    { Debuff.None, Debuff.ChiLun, Debuff.AnXi, Debuff.DuShenJiJia, Debuff.HuiYueLianJia };
    static List<Debuff> GridDiceDebuffType = new()
    { Debuff.None, Debuff.GuShenShiTaiLv, Debuff.ShuangShengKuiNongZhou, Debuff.JinShu, Debuff.FuDuJi, Debuff.YeGongYan };
    public Debuff currentGridDiceDebuff = Debuff.None;
    public Debuff currentDateDebuff = Debuff.None;

    public TextMeshProUGUI levelText;
    public TextMeshProUGUI dateText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI CS_coinsText;
    public Image settleImage;

    [Tooltip("骰子管理器")]
    public DiceManager diceManager;
    //[Tooltip("格子管理器")]
    //public GridManager gridManager;
    [Tooltip("骰子构筑系统")]
    public DiceConstructionSystem diceConstructionSystem;
    [Tooltip("格子效果构筑系统")]
    public GridEffectCS gridEffectCS;
    [Tooltip("格子概率构筑系统")]
    public GridGailvCS gridProbabilityCS;
    [Tooltip("地图生成器")]
    public GameObject GridsGenerator;
    [Tooltip("游戏地图类")]
    public GridMapGenerator gridMapGenerator;
    public GridMap gridMap;
    [Tooltip("效果计算器")]
    public EffectCalculation effectCalculation;

    [Tooltip("玩家金币数")]
    public int coins = 20;

    [Header("结算界面图片")]
    public Sprite[] settleSprites;
    [Tooltip("Debuff名字")]
    Dictionary<Debuff, string> DebuffName = new()
    {
        { Debuff.None, "无" },
        { Debuff.ChiLun, "齿轮" },
        { Debuff.AnXi, "安息" },
        { Debuff.DuShenJiJia, "独神祭枷" },
        { Debuff.HuiYueLianJia, "秽月连枷" },
        { Debuff.GuShenShiTaiLv, "孤神蚀胎律" },
        { Debuff.ShuangShengKuiNongZhou, "双生溃脓咒" },
        { Debuff.JinShu, "禁数" },
        { Debuff.FuDuJi, "肤渎祭" },
        { Debuff.YeGongYan, "夜宫魇" }
    };
    [Header("debuff效果描述文本")]
    public TextAsset debuffDescriptionData;
    static Dictionary<Debuff, string> debuffEffectDescription = new();
    public List<Sprite> debuffSprites;

    [Header("骰子效果描述文本")]
    public TextAsset diceDescriptionData;
    public static Dictionary<DiceEffect, string> diceEffectDescription = new();

    [Tooltip("结算时间")]
    public float settleTime = 3f;

    public bool isNewGame = true;//是否是新流程
    #endregion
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
        //读取效果描述文本，存入字典
        LoadEffectData();
    }
    void LoadEffectData()
    {
        if (diceEffectDescription.Count == 0)
        {
            foreach (string line in diceDescriptionData.text.Split('\n'))
            {
                string[] effectInfo = line.Split('|');
                if (effectInfo.Length == 2)
                {
                    DiceEffect effect = (DiceEffect)System.Enum.Parse(typeof(DiceEffect), effectInfo[0]);
                    string description = effectInfo[1];
                    diceEffectDescription.Add(effect, description);
                }
            }
        }

        if (debuffEffectDescription.Count == 0)
        {
            foreach (string line in debuffDescriptionData.text.Split('\n'))
            {
                string[] effectInfo = line.Split('|');
                if (effectInfo.Length == 2)
                {
                    Debuff effect = (Debuff)System.Enum.Parse(typeof(Debuff), effectInfo[0]);
                    string description = effectInfo[1];
                    debuffEffectDescription.Add(effect, description);
                }
            }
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
        gridMap.StartGenerate(nextState);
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
            //成功，获得金币
            if (GetCurrentLevelInfo() == levelInfo.Boss)
                coins += 5;
            else if (GetCurrentLevelInfo() == levelInfo.Hard)
                coins += 4;
            else
                coins += 3;
            effectCalculation.addScoreOrCoins(coins, false);

            if (currentLevel == 40)
            {
                //流程结束，显示胜利结算界面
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
        //TODO:增加关卡衔接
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
        TransitionManager.Instance.LoadScene("main", TransitionName, settleTime);//返回主界面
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
        GridGailvCS.NeedCreateObj.Clear();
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
        currentDate = 1;
        AddDebuff();

        if (!isNewGame)
            levelTargetScore += 300;
        currentScore = 0;
        SetUI(false);

        diceConstructionSystem = FindObjectOfType<DiceConstructionSystem>();
        //diceConstructionSystem.gameObject.SetActive(false);
        gridEffectCS = FindObjectOfType<GridEffectCS>();
        gridEffectCS.gameObject.SetActive(false);
        gridProbabilityCS = FindObjectOfType<GridGailvCS>();
        gridProbabilityCS.gameObject.SetActive(false);

    }
    public void ChangeDate()
    {
        currentDate++;
        if (currentDate > 7)
        {
            currentDate = 1;
        }
        dateText.text = dates[currentDate];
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
        dateText = effectCalculation.dateText;
        scoreText = effectCalculation.scoreText;
        coinsText = effectCalculation.coinsText;
        CS_coinsText = effectCalculation.CS_coinsText;
        settleImage = effectCalculation.settleImage;

        levelText.gameObject.SetActive(isActivate);
        dateText.gameObject.SetActive(isActivate);
        scoreText.gameObject.SetActive(isActivate);
        coinsText.gameObject.SetActive(isActivate);
        settleImage.gameObject.SetActive(false);

        levelText.text = "Level " + currentLevel;
        dateText.text = dates[currentDate];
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
    //根据关卡数上debuff
    void AddDebuff()
    {
        //TODO:ui显示debuff
        //第三关小boss加日期debuff
        if (GetCurrentLevelInfo() == levelInfo.Hard)
        {
            int ran = Random.Range(0, DateDebuffType.Count);
            currentDateDebuff = DateDebuffType[ran];
        }
        //第四关boss加日期+格子debuff
        else if (GetCurrentLevelInfo() == levelInfo.Boss)
        {
            int ran = Random.Range(0, DateDebuffType.Count);
            currentDateDebuff = GridDiceDebuffType[ran];
            ran = Random.Range(0, GridDiceDebuffType.Count);
            currentGridDiceDebuff = GridDiceDebuffType[ran];
        }
        else
        {
            currentDateDebuff = Debuff.None;
            currentGridDiceDebuff = Debuff.None;
        }
    }
    levelInfo GetCurrentLevelInfo()
    {
        levelInfo info = levelInfo.Normal;
        if ((currentLevel - 1) % 4 == 2)
        {
            info = levelInfo.Hard;
        }
        else if ((currentLevel - 1) % 4 == 3)
        {
            info = levelInfo.Boss;
        }
        return info;

    }
    private void OnApplicationQuit()
    {
        gridEffectCS.ResetGridsValue();
    }
}
