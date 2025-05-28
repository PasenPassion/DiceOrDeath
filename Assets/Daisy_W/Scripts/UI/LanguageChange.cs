using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum Language
{
    Chinese,
    English
}
public class LanguageChange : MonoBehaviour
{
    public static Language currentLanguage = Language.Chinese;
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
        ChangeChinese();
    }
    public void Change(Language language)
    {
        switch (language)
        {
            case Language.Chinese:
                currentLanguage = Language.Chinese;
                GridName = GridNameList[0];
                GridDiscription = GridDiscriptionList[0];
                diceEffectDescriptionData = diceEffectDescriptionList[0];
                debuffDescriptionData = debuffDescriptionList[0];
                effectCardDescription = effectCardDescriptionList[0];
                TutoData = TutoList[0];
                break;
            case Language.English:
                currentLanguage = Language.English;
                GridName = GridNameList[1];
                GridDiscription = GridDiscriptionList[1];
                diceEffectDescriptionData = diceEffectDescriptionList[1];
                debuffDescriptionData = debuffDescriptionList[1];
                effectCardDescription = effectCardDescriptionList[1];
                TutoData = TutoList[1];
                break;
        }
        Split();
    }
    void Split()
    {
        GridNameStr = GridName.text.Split('\n');
        GridDiscriptionStr = GridDiscription.text.Split('\n');
    }
    public void ChangeChinese()
    {
        Change(Language.Chinese);
    }
    public void ChangeEnglish()
    {
        Change(Language.English);
    }
}