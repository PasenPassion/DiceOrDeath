using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class DeliverIndex : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public ShowDiceUI_Info parent;
    public bool isEnter;
    int index;
    public void Start()
    {
        //获取子物体序号
        index = transform.GetSiblingIndex();
    }


    public void OnPointerEnter(PointerEventData eventData)
    {
        isEnter = true;
        parent.ShowDetailPanel(index);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isEnter = false;
        parent.ExitPanel();
    }
}
