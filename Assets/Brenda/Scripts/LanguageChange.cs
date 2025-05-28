using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LanguageChange : MonoBehaviour
{
    public TextAsset GridName;
    public TextAsset GridDiscription;
    public List<TextAsset> GridDiscriptionList;
    public List<TextAsset> GridNameList;
    public static string[] GridDiscriptionStr;
    public static string[] GridNameStr;
    public void Change(int i)
    {
        switch (i)
        {
            case 0:
                GridName = GridNameList[0];
                GridDiscription = GridDiscriptionList[0];
                break;
            case 1:
                GridName = GridNameList[1];
                GridDiscription = GridDiscriptionList[1];
                break;
        }
        Split();
    }
    public void Split()
    {
        GridNameStr= GridName.text.Split('\n');
        GridDiscriptionStr = GridDiscription.text.Split('\n');
    }
}