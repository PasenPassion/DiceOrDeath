using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using System;

public class SettingWindow : MonoBehaviour
{
    public Transform sonWindowRoot;
    Transform sonFrame;
    public Sprite[] buttonSprites;
    Language[] languages;
    LanguageChange languageChange;
    private void Start()
    {
        sonFrame = sonWindowRoot.transform.parent;
        languages = Enum.GetValues(typeof(Language)) as Language[];
        languageChange = FindObjectOfType<LanguageChange>();
    }
    public void OpenWindow(int index)
    {
        foreach (Transform child in sonWindowRoot)
        {
            child.gameObject.SetActive(false);
        }
        sonWindowRoot.GetChild(index).gameObject.SetActive(true);

        sonFrame.transform.localScale = Vector3.zero;
        sonFrame.gameObject.SetActive(true);
        sonFrame.DOScale(1, 0.5f);
    }
    public void EnterButton(Image img)
    {
        img.sprite = buttonSprites[1];
    }
    public void ExitButton(Image img)
    {
        img.sprite = buttonSprites[0];
    }
    public void CloseWindow()
    {
        sonFrame.DOScale(0, 0.5f).OnComplete(() =>
        {
            sonFrame.gameObject.SetActive(false);
        });
    }
    public void ReturnToMenu()
    {
        var anim = GetComponent<Animator>();
        anim.Play("returnToMenu");
        var seq = DOTween.Sequence();
        seq.SetDelay(1f);
        seq.OnComplete(() =>
        {
            transform.gameObject.SetActive(false);
        });
    }
    public void ChangeLanguage()
    {
        var newLanguage = (Language)(((int)LanguageChange.currentLanguage + 1) % languages.Length);
        languageChange.Change(newLanguage);
    }
}
