using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShowDiceUI_Info : MonoBehaviour/*,IPointerEnterHandler*/
{
    //public Transform diceParent;
    public GameObject detailPanel;
    public GameObject highlightGrid;

    public void ShowDetailPanel(int index)
    {
        Debug.Log("show Detail Panel");
        detailPanel.gameObject.SetActive(true);
        detailPanel.GetComponent<DiceUI_Info>().ShowDetail(index);
        highlightGrid.SetActive(true);
        highlightGrid.transform.position = transform.GetChild(index).position;
    }

    public void ExitPanel()
    {
        bool isExit = true;
        foreach (Transform child in transform)
        {
            if (child.GetComponent<DiceSideInfo>().isEnter)
            {
                isExit = false;
            }
        }
        if (isExit)
        {
            detailPanel.gameObject.SetActive(false);
            highlightGrid.SetActive(false);

        }

    }

    //public void OnPointerEnter(PointerEventData eventData)
    //{
    //    detailPanel.gameObject.SetActive(false);
    //    highlightGrid.SetActive(false);
    //}
}
