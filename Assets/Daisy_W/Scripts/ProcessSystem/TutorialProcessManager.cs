using EasyTransition;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialProcessManager : ProcessManager
{
    [Tooltip("对话序号")]
    public int dialogIndex = 0;
    public TutorialPanel tutorialPanel;
    public bool isFirstGridEffect = true;
    public bool isFirstGridGailv = true;
    public bool isFirstDiceEffect = true;
    public bool isFirstDebuffAppear = true;
    protected override void Start()
    {
        if (isNewGame)
        {
            changeState(ProcessState.GenerateMap, ProcessState.GameStart);
        }
        DiceManager.isTuto = true;
        TutorialPanel.limitDiceMove = true;
    }
    protected override void ChangeLevel(Scene scene, LoadSceneMode mode)
    {
        tutorialPanel = FindObjectOfType<TutorialPanel>();
        tutorialPanel.gameObject.SetActive(false);
        //教程显示完毕后销毁
        //if (dialogIndex >= LanguageChange.TutoData.text.Split('\n').Length - 1)
        //{
        //    Debug.Log("Tutorial Finished");
        //    Destroy(tutorialPanel.gameObject);
        //}

        base.ChangeLevel(scene, mode);

        if (isNewGame)
        {
            GridManager.isXinShou = true;
            GridManager.isXinShouFirstTime = true;
        }
        else
            GridManager.isXinShouFirstTime = false;

    }

    #region 状态切换函数覆写
    protected override void GameStart()
    {
        if (isNewGame)
        {
            ShowDialog(0, 5);
        }
        base.GameStart();
        if (isFirstDebuffAppear && currentDateDebuff != Debuff.None)
        {
            ShowDialog(23, 2);
            isFirstDebuffAppear = false;
        }
    }
    protected override void DisplayGridEffectConstructionWindow(ProcessState nextState)
    {
        if (isFirstGridEffect)
        {
            ShowDialog(18, 3);
            isFirstGridEffect = false;
        }
        base.DisplayGridEffectConstructionWindow(nextState);
    }
    protected override void DisplayGridProbabilityConstructionWindow(ProcessState nextState)
    {
        if (isFirstGridGailv)
        {
            ShowDialog(21, 2);
            isFirstGridGailv = false;
        }
        base.DisplayGridProbabilityConstructionWindow(nextState);
    }
    protected override void DisplayDiceConstructionWindow(ProcessState nextState)
    {
        if (isFirstDiceEffect)
        {
            ShowDialog(25, 2);
            isFirstDiceEffect = false;
        }
        base.DisplayDiceConstructionWindow(nextState);
    }
    #endregion
    public override void ShowDialog(int index, int dialogCount)
    {
        tutorialPanel.DisplayTutorialText(index, dialogCount);
        int newIndex = index + dialogCount - 1;
        if (dialogIndex < newIndex)
            dialogIndex = newIndex;//记录最新序号
    }
}