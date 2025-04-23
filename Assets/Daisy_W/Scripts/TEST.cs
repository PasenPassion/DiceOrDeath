using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class TEST : MonoBehaviour
{
    enum testEnum
    {
        test1,
        test2
    }
    string testString = "test1";
    void ParseNeedEnum()
    {
        testEnum enumValue_1 = (testEnum)System.Enum.Parse(typeof(testEnum), testString);//失败时会抛出异常
        //频繁调用时建议改用 Enum.TryParse（更安全且避免异常）
        if (System.Enum.TryParse(testString, out testEnum enumValue_2))
        {
            //解析成功
        }
        else
        {
            //解析失败，但不会抛出异常
        }
    }
}
