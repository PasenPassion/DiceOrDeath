using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SetMainSettingButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    int index;
    Image img;
    SettingWindow settingWindow;

    public void OnPointerEnter(PointerEventData eventData)
    {
        AudioManager.Instance.PlaySfx("enter_button");
        settingWindow.EnterButton(img);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        settingWindow.ExitButton(img);
    }

    private void Start()
    {
        index = transform.GetSiblingIndex();
        img = GetComponent<Image>();
        settingWindow = FindObjectOfType<SettingWindow>();
        GetComponent<Button>().onClick.AddListener(ClickTrigger);//场景卸载时该事件即被销毁
    }
    public void ClickTrigger()
    {
        AudioManager.Instance.PlaySfx("click");
        if (index != 1)
            settingWindow.OpenWindow(index);
        else
            settingWindow.ChangeLanguage();//切换语言
    }
}
