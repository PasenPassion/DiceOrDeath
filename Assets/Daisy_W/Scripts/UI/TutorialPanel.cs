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
    public TextAsset TutoTextData;
    string[] tutoLines = new string[0];
    public TextMeshProUGUI TutorialText;
    bool isTextFull = false;
    bool clickToFull = false;
    int textIndex = 0;
    int remainDialogCount = 0;
    public Image mouse;
    public List<Sprite> mouseSpriteList;

    Coroutine showTextCoroutine;
    //某些对话需要限制骰子移动
    public static bool limitDiceMove = false;
    private void Start()
    {
        diceManager = FindObjectOfType<DiceManager>();
        tutorialProcessManager = FindObjectOfType<TutorialProcessManager>();
        if (tutorialProcessManager.dialogIndex == 24)
        {
            Destroy(gameObject);
        }
        LoadTutorialData();

    }
    void LoadTutorialData()
    {
        if (TutoTextData != null)
        {
            tutoLines = TutoTextData.text.Split('\n');
        }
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
        if (textIndex == 20)
        {
            transform.GetChild(0).gameObject.SetActive(true);
        }
        else
        {
            transform.GetChild(0).gameObject.SetActive(false);
        }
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
        if ((Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)) && textIndex != 20)
        {
            ClickTuto();
        }
        if ((textIndex == 0 || textIndex == 7 || textIndex == 16) && limitDiceMove)
        {
            diceManager.canPrepare = false;
        }
        else if ((textIndex == 4 || textIndex == 15) && limitDiceMove)
        {
            diceManager.canPrepare = true;
        }
    }
    public void ClickTuto()
    {
        if (isTextFull && remainDialogCount == 0)
        {
            ExitTutorialText();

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
        gameObject.SetActive(false);
        if (textIndex == 16 && limitDiceMove)
        {
            diceManager.canPrepare = true;
            limitDiceMove = false;
            Debug.Log("终点移动");
        }
    }
    void ShowHightlightGrid(string stateName)
    {
        hightlightGridAnim.Play(stateName);
    }
    void ShowShowHightlightGrid()
    {
        //todo:终点的动画需要改,gridDetail需要在特定序号下才显示教程
        switch (textIndex)
        {
            case 2:
                ShowHightlightGrid("scaleTargetScore");
                break;
            case 9:
                ShowHightlightGrid("scaleGridIcon");
                break;
            case 10:
                ShowHightlightGrid("scaleGridDetail");
                break;
            case 11:
                ShowHightlightGrid("scaleDice");
                break;
            case 14:
                ShowHightlightGrid("scaleRightDice");
                break;
            case 16:
                ShowHightlightGrid("scaleEnd");
                break;
            case 17:
                ShowHightlightGrid("scaleNewGrid");
                break;
            case 18:
                ShowHightlightGrid("scaleOldGrid");
                break;
            case 21:
                ShowHightlightGrid("scaleDebuff");
                break;
            case 23:
                ShowHightlightGrid("scaleEffectCard");
                break;
            case 24:
                ShowHightlightGrid("scaleDiceDetail");
                break;
            default:
                break;
        }
    }
}
