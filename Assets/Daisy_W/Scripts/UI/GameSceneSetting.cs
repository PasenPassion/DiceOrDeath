using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameSceneSetting : MonoBehaviour
{
    ProcessManager processManager;
    public Transform sonWindowRoot;
    Transform sonFrame;
    public Transform gameSettingButtonRoot;
    public Transform Audio;
    public Sprite[] buttonSprites;
    public float changeAmount = 0.08f;
    public Image MusicSlider;
    public Image SfxSlider;
    private void Start()
    {
        sonFrame = sonWindowRoot.transform.parent;
        processManager = FindObjectOfType<ProcessManager>();
        ChangeText();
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
    public void OpenMusicWindow()
    {
        MusicSlider.fillAmount = AudioManager.Instance.musicSource.volume;
        SfxSlider.fillAmount = AudioManager.Instance.sfxSource.volume;

        AudioManager.Instance.PlaySfx("click");
        //foreach (Transform child in sonWindowRoot)
        //{
        //    child.gameObject.SetActive(false);
        //}
        //sonWindowRoot.GetChild(0).gameObject.SetActive(true);

        sonFrame.transform.localScale = Vector3.zero;
        sonFrame.gameObject.SetActive(true);
        sonFrame.DOScale(1, 0.5f);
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
    public void CloseWindow()
    {
        AudioManager.Instance.PlaySfx("click");
        sonFrame.DOScale(0, 0.5f).OnComplete(() =>
        {
            sonFrame.gameObject.SetActive(false);
        });
    }
    public void Replay()
    {
        AudioManager.Instance.PlaySfx("click");
        processManager.Relplay();
    }
    public void ReturnToMenu()
    {
        AudioManager.Instance.PlaySfx("click");
        processManager.EndProcess();
    }
    public void ReturnToGame()
    {
        AudioManager.Instance.PlaySfx("click");
        var anim = GetComponent<Animator>();
        anim.Play("returnToMenu");
        var seq = DOTween.Sequence();
        seq.SetDelay(0.75f);
        seq.OnComplete(() =>
        {
            gameObject.SetActive(false);
        });
    }
    void ChangeText()
    {
        //设置按钮
        for (int i = 0; i < gameSettingButtonRoot.childCount; i++)
        {
            gameSettingButtonRoot.GetChild(i).GetComponentInChildren<TextMeshProUGUI>().text =
                LanguageChange.mainSceneLanguageDic["GameSetting"][i];
            //设置字体大小
            string buttonName = LanguageChange.mainSceneLanguageDic["GameSetting"][i];
            if (buttonName == "Return to Main Menu")
            {
                gameSettingButtonRoot.GetChild(i).GetComponentInChildren<TextMeshProUGUI>().fontSize = 20;
            }
            else
            {
                gameSettingButtonRoot.GetChild(i).GetComponentInChildren<TextMeshProUGUI>().fontSize = 32;
            }
        }
        //音乐标题
        Audio.GetChild(0).GetComponentInChildren<TextMeshProUGUI>().text = LanguageChange.mainSceneLanguageDic["GameSetting"][0];
        var audioCategory = Audio.GetChild(1);
        for (int i = 0; i < audioCategory.childCount; i++)
        {
            var audioText = audioCategory.GetChild(i).GetChild(0).GetComponentInChildren<TextMeshProUGUI>();
            audioText.text = LanguageChange.mainSceneLanguageDic["Audio"][i];
            //设置字体大小
            audioText.fontSize = LanguageChange.currentLanguage == Language.Chinese ? 22 : 15;
        }
    }
}
