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
        if (dialogIndex == 24)
        {
            Destroy(tutorialPanel.gameObject);
        }

        base.ChangeLevel(scene, mode);

        if (isNewGame)
        {
            GridManager.isXinShou = true;
            GridManager.isXinShouFirstTime = true;
        }
        else
            GridManager.isXinShouFirstTime = false;
        if (isFirstDebuffAppear && currentDateDebuff != Debuff.None)
        {
            ShowDialog(21, 2);
            isFirstDebuffAppear = false;
        }
    }

    #region 状态切换函数覆写
    protected override void GameStart()
    {
        if (isNewGame)
        {
            ShowDialog(0, 5);
        }
        base.GameStart();
    }
    protected override void DisplayGridEffectConstructionWindow(ProcessState nextState)
    {
        if (isFirstGridEffect)
        {
            ShowDialog(17, 3);
            isFirstGridEffect = false;
        }
        base.DisplayGridEffectConstructionWindow(nextState);
    }
    protected override void DisplayGridProbabilityConstructionWindow(ProcessState nextState)
    {
        if (isFirstGridGailv)
        {
            ShowDialog(20, 1);
            isFirstGridGailv = false;
        }
        base.DisplayGridProbabilityConstructionWindow(nextState);
    }
    protected override void DisplayDiceConstructionWindow(ProcessState nextState)
    {
        if (isFirstDiceEffect)
        {
            Debug.Log("显示骰子效果窗口");
            ShowDialog(23, 2);
            isFirstDiceEffect = false;
        }
        base.DisplayDiceConstructionWindow(nextState);
    }
    protected override void EnterNewLevel()
    {
        UIManager.CloseTotalCoins();
        UIManager.LevelChangeAnim();
        TransitionManager.Instance.LoadScene("Tutorial", TransitionName, 1.5f);
    }
    #endregion
    public override void ShowDialog(int index, int dialogCount)
    {
        //if (index >= dialogIndex)
        tutorialPanel.DisplayTutorialText(index, dialogCount);
        dialogIndex = index + dialogCount - 1;
    }
}