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
    public float changeAmount = 0.08f;
    public Image MusicSlider;
    public Image SfxSlider;

    private void Start()
    {
        sonFrame = sonWindowRoot.transform.parent;
        languages = Enum.GetValues(typeof(Language)) as Language[];
        languageChange = FindObjectOfType<LanguageChange>();
    }
    public void OpenWindow(int index)
    {
        MusicSlider.fillAmount = AudioManager.Instance.musicSource.volume;
        SfxSlider.fillAmount = AudioManager.Instance.sfxSource.volume;

        AudioManager.Instance.PlaySfx("click");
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
        AudioManager.Instance.PlaySfx("enter_button");
        img.sprite = buttonSprites[1];
    }
    public void ExitButton(Image img)
    {
        img.sprite = buttonSprites[0];
    }
    public void CloseWindow()
    {
        AudioManager.Instance.PlaySfx("click");
        sonFrame.DOScale(0, 0.5f).OnComplete(() =>
        {
            sonFrame.gameObject.SetActive(false);
        });
    }
    public void ReturnToMenu()
    {
        AudioManager.Instance.PlaySfx("click");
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
        AudioManager.Instance.PlaySfx("click");
        var newLanguage = (Language)(((int)LanguageChange.currentLanguage + 1) % languages.Length);
        languageChange.Change(newLanguage);
    }
    public void ChangeMusicVolume(bool isUp)
    {
        AudioManager.Instance.PlaySfx("click");
        float newFill = MusicSlider.fillAmount + (isUp ? changeAmount : -changeAmount);
        newFill = Mathf.Clamp01(newFill);//限制在0-1之间
        MusicSlider.fillAmount = newFill;
        AudioManager.Instance.MusicVolume(newFill);
    }
    public void ChangeSfxVolume(bool isUp)
    {
        AudioManager.Instance.PlaySfx("click");
        float newFill = SfxSlider.fillAmount + (isUp ? changeAmount : -changeAmount);
        newFill = Mathf.Clamp01(newFill);
        SfxSlider.fillAmount = newFill;
        AudioManager.Instance.SFXVolume(newFill);
    }
}
