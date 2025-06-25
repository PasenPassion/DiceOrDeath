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
    TaiYi,//专一
    LingShu,
    YiShu,//金币
    YongDao,//机制1
    ChuJia,//机制2
    TaiQi,//机制3
    ShenDian,//神癫
    GongJi,//共祭
    WeiZhen,//伪娠
    ZuiYe//罪业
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
    public bool isTuto = false;
    public GameSceneUI UIManager;
    public ProcessState processState = ProcessState.GridEffectConstruction;
    [Header("场景切换方式")]
    public string TransitionName;
    [Header("关卡信息")]
    public int currentLevel = 0;
    public levelInfo currentLevelInfo = levelInfo.Normal;
    public int currentDate = 1;
    public float currentScore = 0;
    public int levelTargetScore;
    public int coins = 20;
    List<int> levelTargetScoreList = new List<int>() {
        100,200,300,400,
        550,700,850,1000,
        1250,1500,1750,2000,
        3000,4000,4500,5000,
        6000,7000,7500,8000,
        10000,12000,14000,15000,
        20000,25000,27500,30000,
        37500,45000,52500,60000,
        70000,80000,90000,100000,
        125000,150000,175000,200000
    };
    List<Debuff> DateDebuffType = new()
    { Debuff.None, Debuff.ChiLun, Debuff.AnXi, Debuff.DuShenJiJia, Debuff.HuiYueLianJia };
    List<Debuff> GridDiceDebuffType = new()
    { Debuff.None, Debuff.GuShenShiTaiLv, Debuff.ShuangShengKuiNongZhou, Debuff.JinShu, Debuff.FuDuJi, Debuff.YeGongYan };
    public Debuff currentGridDiceDebuff = Debuff.None;
    public Debuff currentDateDebuff = Debuff.None;

    [Header("各种管理器")]
    public DiceManager diceManager;
    //[Tooltip("格子管理器")]
    //public GridManager gridManager;
    public DiceConstructionSystem diceConstructionSystem;
    public GridEffectCS gridEffectCS;
    public GridGailvCS gridProbabilityCS;
    public GridManager gridManager;
    public GridMap gridMap;
    public EffectCalculation effectCalculation;

    [Tooltip("结算时间")]
    float settleTime = 0f;
    //bool isWin = false;
    public bool isNewGame = true;//是否是新流程
    bool isReplay = false;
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
    protected virtual void Start()
    {
        if (isNewGame)
        {
            changeState(ProcessState.GridEffectConstruction, ProcessState.GridProbabilityConstruction);
            //changeState(ProcessState.DiceConstruction, ProcessState.GridEffectConstruction);
        }
    }


    public void changeState(ProcessState state, ProcessState nextState)
    {
        //Debug.Log($"change {state}");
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
    protected virtual void DisplayGridEffectConstructionWindow(ProcessState nextState)
    {
        AudioManager.Instance.PlayMusic("construction");
        UIManager.UpdateCS_CoinsText();
        processState = ProcessState.GridEffectConstruction;
        gridEffectCS.gameObject.SetActive(true);
        StartCoroutine(DelayIdentifyGridEffect(nextState));
    }

    private IEnumerator DelayIdentifyGridEffect(ProcessState nextState)
    {
        yield return null; // 等待一帧
        gridEffectCS.IdentifyNextProcess(nextState);
    }
    /// <summary>
    /// 显示格子概率构筑窗口
    /// </summary>
    protected virtual void DisplayGridProbabilityConstructionWindow(ProcessState nextState)
    {
        AudioManager.Instance.PlayMusic("construction");
        UIManager.UpdateCS_CoinsText();
        processState = ProcessState.GridProbabilityConstruction;
        gridProbabilityCS.gameObject.SetActive(true);
        gridProbabilityCS.IdentifyNextProcess(nextState);
    }
    /// <summary>
    /// 显示骰子构筑窗口
    /// </summary>
    protected virtual void DisplayDiceConstructionWindow(ProcessState nextState)
    {
        AudioManager.Instance.PlayMusic("construction");
        UIManager.UpdateCS_CoinsText();
        processState = ProcessState.DiceConstruction;
        diceConstructionSystem.IdentifyNextProcess(nextState);
    }
    void GenerateMap(ProcessState nextState)
    {
        UIManager.MoveCamera();
        UIManager.CloseTotalCoins();
        PlayGameSceneMusic();
        //UIManager.CloseTotalCoins();
        processState = ProcessState.GenerateMap;
        gridMap.StartGenerate(nextState);
    }
    protected virtual void GameStart()
    {
        UIManager.showUpUI();
        //开始第一次游戏后不视为新流程
        if (isNewGame)
        {
            isNewGame = false;
        }
        UIManager.SetUI(true);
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
            GetWinCoins();

            if (currentLevel == 40)
            {
                //流程结束，显示胜利结算界面
                UIManager.SettleAnim(true);
                //isWin = true;
                //changeState(ProcessState.EndGame, ProcessState.None);
                return;
            }
            //胜利进入构筑界面
            DisplayConstrutionWindow();
        }
        else
        {
            //失败
            UIManager.SettleAnim(false);
            //changeState(ProcessState.EndGame, ProcessState.None);
        }
    }
    void GetWinCoins()
    {
        if (currentLevelInfo == levelInfo.Normal)
            coins += 3;
        else if (currentLevelInfo == levelInfo.Hard)
            coins += 5;
        else
            coins += 7;
        UIManager.addScoreOrCoins(coins, false);
    }
    protected virtual void EnterNewLevel()
    {
        UIManager.CloseTotalCoins();
        //记录小boss关的日期debuff
        Debuff lastDateDebuff = Debuff.None;
        if (currentLevelInfo == levelInfo.Hard)
        {
            lastDateDebuff = currentDateDebuff;
        }

        SetNewLevelInfo();
        AddDebuff();

        UIManager.LevelChangeAnim(lastDateDebuff);
        if (!isTuto)
            TransitionManager.Instance.LoadScene("Demo", TransitionName, 2f);
        else
            TransitionManager.Instance.LoadScene("Tutorial", TransitionName, 2f);
    }
    void GameOver()
    {
        processState = ProcessState.EndGame;
        //if (isWin)
        //    settleTime *= 2f;//胜利动画是失败动画的两倍时间
        EndProcess();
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
        UIManager.ChangeCoins(amount);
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
        gridManager.ResetGridsValue();
        diceManager.ResetDiceData();
    }
    protected virtual void ChangeLevel(Scene scene, LoadSceneMode mode)
    {
        if (isNewGame)
        {
            GridManager.isXinShou = false;
            GridManager.isXinShouFirstTime = false;
            SetNewLevelInfo();
        }

        //重新赋值管理器
        diceManager = FindObjectOfType<DiceManager>();
        //gridManager = FindObjectOfType<GridManager>();
        gridManager = FindObjectOfType<GridManager>();
        gridMap = FindObjectOfType<GridMap>();
        effectCalculation = FindObjectOfType<EffectCalculation>();
        UIManager = FindObjectOfType<GameSceneUI>();
        UIManager.processManager = this;
        diceConstructionSystem = FindObjectOfType<DiceConstructionSystem>();
        //diceConstructionSystem.gameObject.SetActive(false);
        gridEffectCS = FindObjectOfType<GridEffectCS>();
        gridEffectCS.gameObject.SetActive(false);
        gridProbabilityCS = FindObjectOfType<GridGailvCS>();
        gridProbabilityCS.gameObject.SetActive(false);

        ChangeGameSceneBG();
        // SetTargetScore();
        UIManager.ShowDebuff();

        UIManager.SetUI(false);
    }
    void SetNewLevelInfo()
    {
        if (!isReplay)
        {
            SetTargetScore();
            currentLevel++;
            GetCurrentLevelInfo();
        }
        else
        {
            isReplay = false;
        }
        currentDate = 1;
        currentScore = 0;
    }
    void ChangeGameSceneBG()
    {
        if (currentLevelInfo == levelInfo.Normal)
        {
            UIManager.ChangeBG("normal");
        }
        else if (currentLevelInfo == levelInfo.Hard)
        {
            UIManager.ChangeBG("hard");
        }
        else if (currentLevelInfo == levelInfo.Boss)
        {
            UIManager.ChangeBG("boss");
        }
    }
    void PlayGameSceneMusic()
    {
        //根据关卡数播放不同的音乐
        if (currentLevelInfo == levelInfo.Normal)
        {
            AudioManager.Instance.PlayMusic("bgm");
        }
        else if (currentLevelInfo == levelInfo.Hard)
        {
            AudioManager.Instance.PlayMusic("smallBoss");
        }
        else if (currentLevelInfo == levelInfo.Boss)
        {
            AudioManager.Instance.PlayMusic("bigBoss");
        }
    }
    public void ChangeDate()
    {
        currentDate++;
        if (currentDate > 7)
        {
            currentDate = 1;
        }
        UIManager.ChangeDate();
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
    void SetTargetScore()
    {
        levelTargetScore = levelTargetScoreList[currentLevel];
        //levelTargetScore = (currentLevel+1) * 250;

        //if(isNewGame)
        //{
        //    levelTargetScore = 300;
        //}
        //else
        //{
        //    if (currentLevelInfo == levelInfo.Normal)
        //        levelTargetScore += 300;
        //    else
        //        levelTargetScore += 200;
        //}
    }

    //根据关卡数上debuff
    void AddDebuff()
    {
        //第三关小boss加日期debuff
        if (currentLevelInfo == levelInfo.Hard)
        {
            AudioManager.Instance.PlaySfx("date_debuff_appear");
            int ran = Random.Range(1, DateDebuffType.Count);
            currentDateDebuff = DateDebuffType[ran];
        }
        //第四关boss加日期+格子debuff
        else if (currentLevelInfo == levelInfo.Boss)
        {
            AudioManager.Instance.PlaySfx("date_debuff_appear");
            int ran = Random.Range(1, DateDebuffType.Count);
            currentDateDebuff = DateDebuffType[ran];

            AudioManager.Instance.PlaySfx("grid_dice_debuff_appear");
            ran = Random.Range(1, GridDiceDebuffType.Count);
            currentGridDiceDebuff = GridDiceDebuffType[ran];
        }
        else
        {
            currentDateDebuff = Debuff.None;
            currentGridDiceDebuff = Debuff.None;
        }
    }
    void GetCurrentLevelInfo()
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
        currentLevelInfo = info;

    }
    private void OnApplicationQuit()
    {
        gridManager.ResetGridsValue();
    }
    /// <summary>
    /// 显示对话
    /// </summary>
    /// <param name="index">从序号几开始</param>
    /// <param name="dialogCount">需要连续输出几句话</param>
    public virtual void ShowDialog(int index, int dialogCount)
    {

    }
    public void EndProcess()
    {
        SceneManager.sceneLoaded -= ChangeLevel;

        TransitionManager.Instance.LoadScene("main", TransitionName, settleTime);//返回主界面
        Destroy(gameObject);
        ResetData();
    }
    public void Relplay()
    {
        if (currentLevel == 1)
        {
            SceneManager.sceneLoaded -= ChangeLevel;

            Destroy(gameObject);
            ResetData();
        }
        else
        {
            isReplay = true;
            SetNewLevelInfo();
        }
        if (!isTuto)
            TransitionManager.Instance.LoadScene("Demo", TransitionName, 0f);
        else
            TransitionManager.Instance.LoadScene("Tutorial", TransitionName, 0f);
    }
}
