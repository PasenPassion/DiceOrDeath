using DG.Tweening;
using EasyTransition;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class mainScene : MonoBehaviour
{
    public GameObject TutoWindow;
    public GameObject SettingWindow;
    public string TransitionName;
    public string gameSceneName;
    public string TutoSceneName;
    Button[] buttons;
    Vector3 originalScale;
    public float bigMultiple;
    public float smallMultiple;
    private void Start()
    {
        AudioManager.Instance.PlayMusic("bgm");
        buttons = GetComponentsInChildren<Button>();
        originalScale = buttons[0].transform.localScale;
    }
    public void StartGame()
    {
        AudioManager.Instance.PlaySfx("click");
        TutoWindow.SetActive(true);
    }
    public void EnterGame(bool isTuto)
    {
        AudioManager.Instance.PlaySfx("click");
        if (isTuto)
            TransitionManager.Instance.LoadScene(TutoSceneName, TransitionName, 0f);
        else
            TransitionManager.Instance.LoadScene(gameSceneName, TransitionName, 0f);
    }
    public void EnterNewButton(int index)
    {
        AudioManager.Instance.PlaySfx("enter_button");
        buttons[index].transform.DOScale(bigMultiple, 0.5f);
        for (int i = 0; i < buttons.Length; i++)
        {
            if (i != index)
            {
                buttons[i].transform.DOScale(smallMultiple, 0.5f);
            }
        }
    }
    public void ExitButton()
    {
        foreach (var button in buttons)
        {
            button.transform.DOScale(originalScale, 0.5f);
        }
    }
    public void OpenSetting()
    {
        SettingWindow.SetActive(true);
        SettingWindow.GetComponent<Animator>().Play("appear");
    }
    public void ExitGame()
    {
        Application.Quit();
    }
}
