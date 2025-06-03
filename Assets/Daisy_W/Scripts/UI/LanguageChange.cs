using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
public enum Language
{
    Chinese,
    English
}
public class LanguageChange : MonoBehaviour
{
    public static Language currentLanguage = Language.Chinese;
    public static bool isChanged = false;
    public static bool isInit = false;
    public static TextAsset settingTextData;
    [Header("设置文本")]
    public List<TextAsset> settingTextList;
    public static Dictionary<string, string[]> mainSceneLanguageDic = new();
    public Transform menuButtonRoot;
    public Transform mainSettingButtonRoot;
    public List<Transform> returnButtonList;
    public Transform Audio;
    public Transform Credits;
    public Transform TutoPanel;

    [Header("地块效果")]
    public TextAsset GridDiscription;
    public List<TextAsset> GridDiscriptionList;
    public static string[] GridDiscriptionStr;
    [Header("地块名字")]
    public TextAsset GridName;
    public List<TextAsset> GridNameList;
    public static string[] GridNameStr;

    public static TextAsset diceEffectDescriptionData;
    [Header("骰子效果描述")]
    public List<TextAsset> diceEffectDescriptionList;

    public static TextAsset debuffDescriptionData;
    [Header("Debuff描述")]
    public List<TextAsset> debuffDescriptionList;

    public static TextAsset effectCardDescription;
    [Header("骰子效果卡片描述")]
    public List<TextAsset> effectCardDescriptionList;

    public static TextAsset TutoData;
    [Header("教程文本")]
    public List<TextAsset> TutoList;
    void Awake()
    {
        if (!isInit)
        {
            isInit = true;
            Change(Language.Chinese);
        }
        else
        {
            ChangeMainSceneText();
        }
    }
    public void Change(Language language)
    {
        isChanged = true;
        switch (language)
        {
            case Language.Chinese:
                currentLanguage = Language.Chinese;
                settingTextData = settingTextList[0];
                GridName = GridNameList[0];
                GridDiscription = GridDiscriptionList[0];
                diceEffectDescriptionData = diceEffectDescriptionList[0];
                debuffDescriptionData = debuffDescriptionList[0];
                effectCardDescription = effectCardDescriptionList[0];
                TutoData = TutoList[0];
                break;
            case Language.English:
                currentLanguage = Language.English;
                settingTextData = settingTextList[1];
                GridName = GridNameList[1];
                GridDiscription = GridDiscriptionList[1];
                diceEffectDescriptionData = diceEffectDescriptionList[1];
                debuffDescriptionData = debuffDescriptionList[1];
                effectCardDescription = effectCardDescriptionList[1];
                TutoData = TutoList[1];
                break;
        }
        Split();
        UpdateMainSceneTextDic();
    }
    void Split()
    {
        GridNameStr = GridName.text.Split('\n');
        GridDiscriptionStr = GridDiscription.text.Split('\n');
    }
    void UpdateMainSceneTextDic()
    {
        var lines = settingTextData.text.Split('\n');
        foreach (var line in lines)
        {
            var keys = line.Split('|');//类别和信息用竖线分割

            var strs = keys[1].Split(',');//信息用逗号分割
            if (!mainSceneLanguageDic.ContainsKey(keys[0]))
            {
                mainSceneLanguageDic.Add(keys[0], strs);
            }
            else
            {
                mainSceneLanguageDic[keys[0]] = strs;
            }
        }
        ChangeMainSceneText();
    }
    void ChangeMainSceneText()
    {
        //菜单按钮
        for (int i = 0; i < menuButtonRoot.childCount; i++)
        {
            menuButtonRoot.GetChild(i).GetComponentInChildren<TextMeshProUGUI>().text = mainSceneLanguageDic["MenuName"][i];
        }

        //设置按钮
        for (int i = 0; i < mainSettingButtonRoot.childCount; i++)
        {
            mainSettingButtonRoot.GetChild(i).GetComponentInChildren<TextMeshProUGUI>().text = mainSceneLanguageDic["MainSetting"][i];
            //设置字体大小
            string buttonName = mainSceneLanguageDic["MainSetting"][i];
            if (buttonName == "Language/English")
            {
                mainSettingButtonRoot.GetChild(i).GetComponentInChildren<TextMeshProUGUI>().fontSize = 20;
            }
            else
            {
                mainSettingButtonRoot.GetChild(i).GetComponentInChildren<TextMeshProUGUI>().fontSize = 32;
            }
        }

        //返回按钮
        for (int i = 0; i < returnButtonList.Count; i++)
        {
            returnButtonList[i].GetComponentInChildren<TextMeshProUGUI>().text = mainSceneLanguageDic["Return"][0];
        }
        foreach (Transform child in returnButtonList)
        {
            child.GetComponentInChildren<TextMeshProUGUI>().text = mainSceneLanguageDic["Return"][0];
        }

        //音乐标题
        Audio.GetChild(0).GetComponentInChildren<TextMeshProUGUI>().text = mainSceneLanguageDic["MainSetting"][0];
        var audioCategory = Audio.GetChild(1);
        for (int i = 0; i < audioCategory.childCount; i++)
        {
            var audioText = audioCategory.GetChild(i).GetChild(0).GetComponentInChildren<TextMeshProUGUI>();
            audioText.text = mainSceneLanguageDic["Audio"][i];
            //设置字体大小
            audioText.fontSize = currentLanguage == Language.Chinese ? 22 : 15;
        }

        //制作人员标题
        Credits.GetChild(0).GetComponentInChildren<TextMeshProUGUI>().text = mainSceneLanguageDic["MainSetting"][2];
        Transform positions = Credits.GetChild(1);
        for (int i = 0; i < positions.childCount; i++)
        {
            //职位名称
            var position = positions.GetChild(i);
            var posText = position.GetChild(0).GetComponentInChildren<TextMeshProUGUI>();
            posText.text = mainSceneLanguageDic["MakerPosition"][i];
            //设置职称的字体大小
            posText.fontSize = currentLanguage == Language.Chinese ? 22 : 10;

            //制作人员名称
            switch (i)
            {
                case 0:
                    position.GetChild(1).GetComponentInChildren<TextMeshProUGUI>().text = mainSceneLanguageDic["Designer"][0];
                    break;
                case 1:
                    position.GetChild(1).GetComponentInChildren<TextMeshProUGUI>().text =
                        mainSceneLanguageDic["Artist"][0] + " " + mainSceneLanguageDic["Artist"][1] + " " + mainSceneLanguageDic["Artist"][2];
                    break;
                case 2:
                    position.GetChild(1).GetComponentInChildren<TextMeshProUGUI>().text =
                        mainSceneLanguageDic["Programmer"][0] + " " + mainSceneLanguageDic["Programmer"][1];
                    break;
            }
        }

        //教程文本
        TutoPanel.GetComponentInChildren<TextMeshProUGUI>().text = mainSceneLanguageDic["Tutorial"][0];
        var choices = TutoPanel.GetChild(1);
        for (int i = 0; i < choices.childCount; i++)
        {
            choices.GetChild(i).GetComponentInChildren<TextMeshProUGUI>().text = mainSceneLanguageDic["Tutorial"][i + 1];
        }
    }
}