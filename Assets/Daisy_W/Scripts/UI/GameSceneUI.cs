using DG.Tweening;
using EasyTransition;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;
using static System.TimeZoneInfo;

public class GameSceneUI : MonoBehaviour
{
    public ProcessManager processManager;

    public TextMeshProUGUI weekText;
    public TextMeshProUGUI dateText;
    //[Tooltip("星期显示")]
    //Dictionary<int, string> dates = new()
    //{
    //    {1,"周一"},
    //    {2,"周二"},
    //    {3,"周三"},
    //    {4,"周四"},
    //    {5,"周五"},
    //    {6,"周六"},
    //    {7,"周日"}
    //};

    [Header("金币数")]
    public TextMeshProUGUI coinsText;
    //public TextMeshProUGUI addCoinsText;
    //Color addCoinsTextColor;
    public TextMeshProUGUI CS_coinsText;

    [Header("预估分数")]
    public TextMeshProUGUI powerScore;
    public TextMeshProUGUI gridScore;
    public TextMeshProUGUI totalScore;
    [Header("总分")]
    public TextMeshProUGUI currentScore;
    //public TextMeshProUGUI addScoreText;
    //Color addScoreTextColor;
    //public TextMeshProUGUI currentScore;
    public TextMeshProUGUI targetScore;

    [Header("Debuff")]
    public TextMeshProUGUI gridDiceDebuffDetailText;
    public TextMeshProUGUI dateDebuffDetailText;
    public Image gridDiceDebuffIcon;
    public Image dateDebuffIcon;
    public Sprite[] debuffIcons;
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
    [Tooltip("debuff效果描述文本")]
    static Dictionary<Debuff, string> debuffEffectDescription = new();

    [Header("结算界面图片")]
    public Image settleImage;
    [Header("关卡衔接图片")]
    public Image levelChangeImage;
    public Sprite[] changeLevelSprites;


    [Tooltip("骰子效果描述文本")]
    public static Dictionary<DiceEffect, string> diceEffectDescription = new();

    [Tooltip("效果卡片描述文本")]
    public static Dictionary<DiceEffect, string> effectCardDescription = new();

    [Header("背景图片")]
    public Image backgroundImage;
    //public Sprite[] backgroundSprites;

    [Header("设置界面")]
    public GameObject settingPanel;
    public GameObject diceDetailPanel;

    [Header("上侧UI")]
    public GameObject upUI;

    [Header("右侧骰子遮罩")]
    public GameObject rightDiceMask;
    public GameObject rightDiceOutline;
    void Start()
    {
        processManager = ProcessManager.Instance;
        diceDetailPanel = FindObjectOfType<DiceConstructionSystem>().diceDetailPanel;
        settingPanel.SetActive(false);
        //addScoreTextColor = addScoreText.color;
        //addCoinsTextColor = addCoinsText.color;
        //读取文本，存入字典
        if (LanguageChange.isChanged)
        {
            LanguageChange.isChanged = false;
            LoadTextData();
        }
    }
    private void Update()
    {
        //出现返回主界面弹窗
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!settingPanel.activeSelf && !diceDetailPanel.activeSelf)
            {
                ShowSettingPanel();
            }
            else if (settingPanel.activeSelf)
            {
                HideSettingPanel();
            }
        }
    }
    public void ShowSettingPanel()
    {
        settingPanel.SetActive(true);
        settingPanel.GetComponent<Animator>().Play("appear");
    }
    public void HideSettingPanel()
    {
        var anim = settingPanel.GetComponent<Animator>();
        anim.Play("returnToMenu");
        var seq = DOTween.Sequence();
        seq.SetDelay(0.75f);
        seq.OnComplete(() =>
        {
            settingPanel.gameObject.SetActive(false);
        });
    }
    void LoadTextData()
    {
        string[] diceData = LanguageChange.diceEffectDescriptionData.text.Split('\n');
        foreach (string line in diceData)
        {
            string[] effectInfo = line.Split('|');
            if (effectInfo.Length == 2)
            {
                DiceEffect effect = (DiceEffect)System.Enum.Parse(typeof(DiceEffect), effectInfo[0]);
                string description = effectInfo[1];
                if (diceEffectDescription.ContainsKey(effect))
                    diceEffectDescription[effect] = description;
                else
                    diceEffectDescription.Add(effect, description);
            }
        }

        string[] debuffData = LanguageChange.debuffDescriptionData.text.Split('\n');
        foreach (string line in debuffData)
        {
            string[] effectInfo = line.Split('|');
            if (effectInfo.Length == 2)
            {
                Debuff effect = (Debuff)System.Enum.Parse(typeof(Debuff), effectInfo[0]);
                string description = effectInfo[1];
                if (debuffEffectDescription.ContainsKey(effect))
                    debuffEffectDescription[effect] = description;
                else
                    debuffEffectDescription.Add(effect, description);
            }
        }

        string[] effectCardData = LanguageChange.effectCardDescription.text.Split('\n');
        foreach (string line in effectCardData)
        {
            string[] effectInfo = line.Split('|');
            if (effectInfo.Length == 2)
            {
                DiceEffect effect = (DiceEffect)System.Enum.Parse(typeof(DiceEffect), effectInfo[0]);
                string description = effectInfo[1];
                if (effectCardDescription.ContainsKey(effect))
                    effectCardDescription[effect] = description;
                else
                    effectCardDescription.Add(effect, description);
            }
        }

    }
    public void UpdateCS_CoinsText()
    {
        CS_coinsText.transform.parent.gameObject.SetActive(true);
        string moneyStr = processManager.coins.ToString("f0");
        string moneytext = "<sprite=10>";
        foreach (char c in moneyStr)
        {
            moneytext = moneytext + "<sprite=" + c + ">";
        }
        CS_coinsText.text = moneytext;
    }
    public void UpdateScoreText(TextMeshProUGUI text, float score)
    {
        string moneyStr = score.ToString("f0");
        string moneytext = "";
        foreach (char c in moneyStr)
        {
            moneytext += "<sprite=" + c + ">";
        }
        text.text = moneytext;
    }
    public void CloseTotalCoins()
    {
        CS_coinsText.transform.parent.gameObject.SetActive(false);
    }
    public void SetUI(bool isActivate)
    {
        weekText.gameObject.SetActive(isActivate);
        dateText.gameObject.SetActive(isActivate);
        currentScore.gameObject.SetActive(isActivate);
        targetScore.gameObject.SetActive(isActivate);
        coinsText.gameObject.SetActive(isActivate);
        settleImage.gameObject.SetActive(false);

        string week = processManager.currentLevel.ToString("f0");
        weekText.text = "";
        foreach (char c in week)
        {
            weekText.text = weekText.text + "<sprite=" + c + ">";
        }
        dateText.text = "<sprite=" + (processManager.currentDate - 1) + ">";
        //currentScore.text = processManager.currentScore.ToString("f0");
        UpdateScoreText(currentScore, processManager.currentScore);
        //targetScore.text = processManager.levelTargetScore.ToString("f0");
        UpdateScoreText(targetScore, processManager.levelTargetScore);
        coinsText.text = processManager.coins.ToString("f0");
    }
    public void addScoreOrCoins(float num, bool isScore)
    {
        //TextMeshProUGUI addText;
        TextMeshProUGUI totalText;
        //Color addColor;
        if (isScore)
        {
            totalText = currentScore;
            //addText = addScoreText;
            //addColor = addScoreTextColor;
        }
        else
        {
            totalText = coinsText;
            //addText = addCoinsText;
            //addColor = addCoinsTextColor;
        }

        //addText.gameObject.SetActive(true);
        //addText.color = addScoreTextColor;
        //addText.text = "+" + num.ToString("f0");

        var sequence = DOTween.Sequence();
        //sequence.Append(addText.transform.DOScale(1.1f, 0.2f));
        sequence.AppendCallback(() =>
        {
            if (isScore)
                UpdateScoreText(totalText, processManager.currentScore);
            else
                totalText.text = processManager.coins.ToString("f0");
        });
        //Color color = addColor;
        //color.a = 0;
        sequence.Append(totalText.transform.DOScale(1.05f, 0.2f))
                                                /* .Join(addText.transform.DOScale(1f, 0.2f))
                                                 .Join(addText.DOColor(color, 0.3f))*/;
        sequence.Append(totalText.transform.DOScale(1f, 0.2f));
        sequence.OnComplete(() =>
        {
            //addText.gameObject.SetActive(false);
        });
    }
    public void updatePreScore(Vector3 preScoreVec)
    {
        if (Mathf.Approximately(preScoreVec.x, Mathf.Floor(preScoreVec.x)))
        {
            gridScore.text = preScoreVec.x.ToString("f0");
            gridScore.fontSize = 20;
        }
        else
        {
            gridScore.text = preScoreVec.x.ToString("f2");
            gridScore.fontSize = 15;
        }

        if (Mathf.Approximately(preScoreVec.y, Mathf.Floor(preScoreVec.y)))
        {
            powerScore.text = preScoreVec.y.ToString("f0");
            powerScore.fontSize = 20;
        }
        else
        {
            powerScore.text = preScoreVec.y.ToString("f2");
            powerScore.fontSize = 15;
        }
        totalScore.text = preScoreVec.z.ToString("f0");
    }
    public void ShowDebuff()
    {
        if (processManager.currentDateDebuff != Debuff.None)
        {
            Debuff debuff = processManager.currentDateDebuff;
            dateDebuffIcon.transform.parent.gameObject.SetActive(true);
            dateDebuffIcon.sprite = debuffIcons[(int)debuff - 1];
            dateDebuffDetailText.transform.parent.gameObject.SetActive(true);
            dateDebuffDetailText.text = /*DebuffName[debuff] + '\n' + */debuffEffectDescription[debuff];
        }
        else
        {
            dateDebuffIcon.transform.parent.gameObject.SetActive(false);
            dateDebuffDetailText.transform.parent.gameObject.SetActive(false);
        }
        if (processManager.currentGridDiceDebuff != Debuff.None)
        {
            Debuff debuff = processManager.currentGridDiceDebuff;
            gridDiceDebuffIcon.transform.parent.gameObject.SetActive(true);
            gridDiceDebuffIcon.sprite = debuffIcons[(int)debuff - 1];
            gridDiceDebuffDetailText.transform.parent.gameObject.SetActive(true);
            gridDiceDebuffDetailText.text = /*DebuffName[debuff] + '\n' + */debuffEffectDescription[debuff];
        }
        else
        {
            gridDiceDebuffIcon.transform.parent.gameObject.SetActive(false);
            gridDiceDebuffDetailText.transform.parent.gameObject.SetActive(false);
        }
    }
    public void SettleAnim(bool isWin)
    {
        settleImage.gameObject.SetActive(true);
        if (!isWin)
        {
            AudioManager.Instance.PlaySfx("fail");
            settleImage.GetComponent<Animator>().SetTrigger("lose");
        }
        else
        {
            AudioManager.Instance.PlaySfx("win");
            settleImage.GetComponent<Animator>().SetTrigger("win");
        }
    }
    public void LevelChangeAnim(Debuff lastDateDebuff)
    {
        levelChangeImage.transform.parent.gameObject.SetActive(true);
        levelChangeImage.sprite = changeLevelSprites[(processManager.currentLevel - 1) % 4];

        var hardIcon = levelChangeImage.transform.GetChild(0).GetComponent<Image>();
        var bossRoot = levelChangeImage.transform.GetChild(1);
        var hard_chain = levelChangeImage.transform.parent.GetChild(1);
        var boss_chain = levelChangeImage.transform.parent.GetChild(2);

        if (processManager.currentLevelInfo == levelInfo.Boss)
        {
            if (lastDateDebuff != Debuff.None)
                hardIcon.sprite = debuffIcons[(int)lastDateDebuff - 1];
            hardIcon.gameObject.SetActive(true);

            var bossIcon0 = bossRoot.GetChild(0).GetComponent<Image>();
            var bossIcon1 = bossRoot.GetChild(1).GetComponent<Image>();
            bossIcon0.sprite = debuffIcons[(int)processManager.currentDateDebuff - 1];
            bossIcon1.sprite = debuffIcons[(int)processManager.currentGridDiceDebuff - 1];
            bossRoot.gameObject.SetActive(true);

            hard_chain.gameObject.SetActive(false);
            boss_chain.GetComponent<Animator>().SetTrigger("split");
        }
        else if (processManager.currentLevelInfo == levelInfo.Hard)
        {
            hardIcon.sprite = debuffIcons[(int)processManager.currentDateDebuff - 1];
            hardIcon.gameObject.SetActive(true);

            hard_chain.GetComponent<Animator>().SetTrigger("split");
        }
        else
        {
            levelChangeImage.transform.GetChild(0).gameObject.SetActive(false);
            levelChangeImage.transform.GetChild(1).gameObject.SetActive(false);

            hard_chain.gameObject.SetActive(false);
            boss_chain.gameObject.SetActive(false);
        }
    }
    public void ChangeCoins(int num)
    {
        if (num > 0)
        {
            addScoreOrCoins(num, false);
            AudioManager.Instance.PlaySfx("get_coin");
        }
        else
        {
            coinsText.text = processManager.coins.ToString("f0");
            UpdateCS_CoinsText();
        }
    }
    public void ChangeDate()
    {
        dateText.text = "<sprite=" + (processManager.currentDate - 1) + ">";
    }
    public void ChangeBG(string info)
    {
        backgroundImage.GetComponent<Animator>().Play(info);
        if (info == "normal")
        {
            backgroundImage.transform.GetChild(0).DORotate(new Vector3(0, 0, -360), 15, RotateMode.LocalAxisAdd)
            .SetSpeedBased(true)
            .SetLoops(-1, LoopType.Restart)
            .SetEase(Ease.Linear);

            backgroundImage.transform.GetChild(1).DORotate(new Vector3(0, 0, 360), 15, RotateMode.LocalAxisAdd)
            .SetSpeedBased(true)
            .SetLoops(-1, LoopType.Restart)
            .SetEase(Ease.Linear);
        }
    }
    public void showUpUI()
    {
        RectTransform upUIRectTransform = upUI.GetComponent<RectTransform>();
        upUIRectTransform.DOAnchorPosY(-250f, 0.5f);
    }
    public void GameOver()
    {
        Animator anim = settleImage.GetComponent<Animator>();
        AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);
        if (stateInfo.normalizedTime > 0.95f)
        {
            processManager.changeState(ProcessState.EndGame, ProcessState.None);
        }
    }
    public void AppearRightDice()
    {
        rightDiceMask.GetComponent<Animator>().SetTrigger("appear");
        rightDiceOutline.GetComponent<Image>().raycastTarget = false;
    }
    /// <summary>
    /// 开头生成地图时的相机动画
    /// </summary>
    public void MoveCamera()
    {
        var camera = Camera.main;
        Vector3 cameraPos = camera.transform.position;
        var sequence = DOTween.Sequence();
        sequence.Append(camera.transform.DOMove(new Vector3(18, cameraPos.y, -21), 4f));
        sequence.Append(camera.transform.DOMove(cameraPos, 2f));
        sequence.OnComplete(() =>
        {
            processManager.changeState(ProcessState.GameStart, ProcessState.None);
        });
    }
}