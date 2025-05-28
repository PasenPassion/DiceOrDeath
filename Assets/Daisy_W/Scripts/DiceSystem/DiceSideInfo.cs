using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DiceSideInfo : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    DiceManager diceManager;
    DiceConstructionSystem diceConstructionSystem;
    //public GameObject detailPanel;
    //public Image detailImage;
    //TextMeshProUGUI detailText;
    

    //UI与非UI物体的区分
    RectTransform rectTransform;
    public ShowDiceUI_Info parent;
    public bool isEnter;
    //子物体序号
    int index;
    void Start()
    {
        //获取子物体序号
        index = transform.GetSiblingIndex();
        rectTransform = GetComponent<RectTransform>();
        diceManager = FindObjectOfType<DiceManager>();
        diceConstructionSystem = FindObjectOfType<DiceConstructionSystem>();
        if (rectTransform == null)
        {
            //detailText = detailImage.GetComponentInChildren<TextMeshProUGUI>();
        }
        else
        {
            UpdateSprite();
            parent = transform.parent.GetComponent<ShowDiceUI_Info>();
        }
    }
    //void UpdateText()
    //{
    //    //获取该骰子面的信息
    //    var dice = diceManager.DiceRoot.GetChild(index).GetComponent<DiceBase>();
    //    var points = dice.Points;
    //    DiceMaterial material = dice.Material;
    //    Seal seal = dice.Seal;
    //    DiceEffect effect;

    //    string str = "点数:";
    //    for (int i = 0; i < points.Count; i++)
    //    {
    //        if (i == 0)
    //            str += points[i].ToString();
    //        else
    //            str += "." + points[i].ToString();
    //    }
    //    str += '\n';

    //    if (material != DiceMaterial.None)
    //    {
    //        effect = (DiceEffect)System.Enum.Parse(typeof(DiceEffect), material.ToString());
    //        str += GameSceneUI.diceEffectDescription[effect];
    //    }
    //    else
    //    {
    //        str += "无材质";
    //    }
    //    str += '\n';

    //    if (seal != Seal.NoSeal)
    //    {
    //        effect = (DiceEffect)System.Enum.Parse(typeof(DiceEffect), seal.ToString());
    //        str += GameSceneUI.diceEffectDescription[effect];
    //    }
    //    else
    //    {
    //        str += "无印章";
    //    }
    //    detailText.text = str;
    //}
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (rectTransform == null)
        {
            //detailImage.gameObject.SetActive(true);

            //UpdateText();
        }
        else
        {
            isEnter = true;
            parent.ShowDetailPanel(index);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (rectTransform == null)
        {
            //detailImage.gameObject.SetActive(false);
        }
        else
        {
            isEnter = false;
            parent.ExitPanel();
        }
    }
    public void UpdateSprite()
    {
        var dice = diceManager.DiceRoot.GetChild(index).GetComponent<DiceBase>();
        //材质底片
        var material = dice.Material;
        GetComponent<Image>().sprite = diceManager.materialSprites[(int)material];
        //基础点数
        var point0 = dice.Points[0];
        transform.GetChild(0).GetComponent<Image>().sprite = diceManager.pointSprites[point0 - 1];
        //印章
        var seal = dice.Seal;
        if (seal != Seal.NoSeal)
        {
            transform.GetChild(1).gameObject.SetActive(true);
            transform.GetChild(1).GetComponent<Image>().sprite = diceManager.sealSprites[(int)seal - 1];
        }
        else
        {
            transform.GetChild(1).gameObject.SetActive(false);
        }
        //共用点数左
        if (dice.Points.Count > 1)
        {
            var point1 = dice.Points[1];
            transform.GetChild(2).gameObject.SetActive(true);
            transform.GetChild(2).GetComponent<Image>().sprite = diceManager.coexistLeftSprites[point1 - 1];
        }
        else
        {
            transform.GetChild(2).gameObject.SetActive(false);
        }
        //共用点数右
        if (dice.Points.Count > 2)
        {
            var point2 = dice.Points[2];
            transform.GetChild(3).gameObject.SetActive(true);
            transform.GetChild(3).GetComponent<Image>().sprite = diceManager.coexistRightSprites[point2 - 1];
        }
        else
        {
            transform.GetChild(3).gameObject.SetActive(false);
        }
    }

    //public void OnPointerClick(PointerEventData eventData)
    //{
    //    var sequence = DOTween.Sequence();
    //    if (rectTransform == null)
    //    {
    //        diceConstructionSystem.ShowDiceDetailPanel(sequence);
    //    }
    //}
}
