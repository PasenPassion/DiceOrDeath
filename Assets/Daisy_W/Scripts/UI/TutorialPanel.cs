using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialPanel : MonoBehaviour
{
    DiceManager diceManager;
    TutorialProcessManager tutorialProcessManager;
    [Header("教程")]
    public Animator hightlightGridAnim;
    string[] tutoLines = new string[0];
    public TextMeshProUGUI TutorialText;
    public TextMeshProUGUI SkipText;
    bool isTextFull = false;
    bool clickToFull = false;
    public int textIndex = 0;
    int remainDialogCount = 0;
    public Image mouse;
    public List<Sprite> mouseSpriteList;
    bool isExit = false;

    Coroutine showTextCoroutine;
    //某些对话需要限制骰子移动
    public static bool limitDiceMove = false;
    //防止误触地块强化和概率界面
    //List<int> AntiWrongClick = new()
    //{
    //    18,21
    //};
    private void Start()
    {
        diceManager = FindObjectOfType<DiceManager>();
        tutorialProcessManager = FindObjectOfType<TutorialProcessManager>();
        SkipText.text = LanguageChange.mainSceneLanguageDic["TutoSkip"][0];
        //if (LanguageChange.isChanged)
        //    LoadTutorialData();

    }
    void LoadTutorialData()
    {
        tutoLines = LanguageChange.TutoData.text.Split('\n');
    }
    /// <summary>
    /// 显示教程文字
    /// </summary>
    /// <param name="textIndex">第几句话</param>
    /// <param name="remainDialogCount">还有几句话待显示</param>
    /// <returns></returns>
    public void DisplayTutorialText(int textIndex, int remainDialogCount)
    {
        gameObject.SetActive(true);
        isExit = false;
        //if (AntiWrongClick.Contains(textIndex))
        //{
        //    transform.GetChild(0).gameObject.SetActive(true);
        //}
        //else
        //{
        //    transform.GetChild(0).gameObject.SetActive(false);
        //}
        ShowHightlightGrid("None");
        this.textIndex = textIndex;
        this.remainDialogCount = remainDialogCount;

        if (showTextCoroutine != null)
        {
            StopCoroutine(showTextCoroutine);
        }
        showTextCoroutine = StartCoroutine(ShowTutorialText(textIndex));
    }

    IEnumerator ShowTutorialText(int textIndex)
    {
        isTextFull = false;
        remainDialogCount--;
        ShowShowHightlightGrid();
        int randomIndex = Random.Range(0, mouseSpriteList.Count);
        mouse.sprite = mouseSpriteList[randomIndex];
        TutorialText.text = "";
        if (tutoLines.Length <= 0)
            LoadTutorialData();
        var text = tutoLines[textIndex];
        for (int i = 0; i < text.Length; i++)
        {
            if (clickToFull)
            {
                clickToFull = false;
                TutorialText.text = text;
                break;
            }
            else
            {
                TutorialText.text = TutorialText.text + text[i];
                yield return new WaitForSeconds(0.03f);
            }
        }
        isTextFull = true;
    }
    private void Update()
    {
        if ((Input.GetMouseButtonDown(0)) /*&& !AntiWrongClick.Contains(textIndex)*/)
        {
            ClickTuto();
        }
        if (!isExit)
            diceManager.canPrepare = false;//教程中禁止骰子移动
        else
            diceManager.canPrepare = true;
        //if ((textIndex == 0 || textIndex == 7 || textIndex == 14 || textIndex == 17) && limitDiceMove)
        //{
        //    diceManager.canPrepare = false;
        //}
        //else if ((textIndex == 4) && limitDiceMove)
        //{
        //    diceManager.canPrepare = true;
        //}
        //显示qiqi地块详情
        if (textIndex == 9)
        {
            FindObjectOfType<GridDetail>().ShowDetail(1);
        }
        else if (textIndex == 10)
        {
            FindObjectOfType<GridDetail>().HideDetail();
        }
    }
    public void ClickTuto()
    {
        if (isTextFull && remainDialogCount == 0)
        {
            ExitTutorialText();
            ////解决骰子移动限制
            //if ((textIndex == 13 || textIndex == 16) && limitDiceMove)
            //{
            //    diceManager.canPrepare = true;
            //}
            ////显示完终点后，恢复骰子移动限制
            //else if (textIndex == 17 && limitDiceMove)
            //{
            //    diceManager.canPrepare = true;
            //    limitDiceMove = false;
            //}
        }
        else if (!isTextFull)
        {
            clickToFull = true;
        }
        else if (isTextFull && remainDialogCount > 0)
        {
            if (showTextCoroutine != null)
            {
                StopCoroutine(showTextCoroutine);
            }
            showTextCoroutine = StartCoroutine(ShowTutorialText(++textIndex));
        }
    }
    void ExitTutorialText()
    {
        isExit = true;
        gameObject.SetActive(false);
    }
    void ShowHightlightGrid(string stateName)
    {
        hightlightGridAnim.Play(stateName);
    }
    void ShowShowHightlightGrid()
    {
        switch (textIndex)
        {
            case 2:
                ShowHightlightGrid("scaleTargetScore");
                break;
            case 8:
                ShowHightlightGrid("scaleGridIcon");
                break;
            case 9:
                ShowHightlightGrid("scaleGridDetail");
                break;
            case 10:
                ShowHightlightGrid("scaleDice");
                break;
            case 12:
                ShowHightlightGrid("scaleScoreFrame");
                break;
            case 16:
                ShowHightlightGrid("scaleRightDice");
                break;
            case 17:
                ShowHightlightGrid("scaleEnd");
                break;
            case 18:
                ShowHightlightGrid("scaleNewGrid");
                break;
            case 19:
                ShowHightlightGrid("scaleOldGrid");
                break;
            case 23:
                ShowHightlightGrid("scaleDebuff");
                break;
            case 25:
                ShowHightlightGrid("scaleEffectCard");
                break;
            case 26:
                ShowHightlightGrid("scaleDiceDetail");
                break;
            default:
                break;
        }
    }
}
