using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RightDice : MonoBehaviour, IPointerClickHandler
{
    DiceManager diceManager;
    DiceConstructionSystem diceConstructionSystem;
    public GameObject detailPanel;

    //子物体序号
    int index;
    public DiceSide diceSide;
    void Start()
    {
        //获取子物体序号
        index = transform.GetSiblingIndex();
        diceManager = FindObjectOfType<DiceManager>();
        diceConstructionSystem = FindObjectOfType<DiceConstructionSystem>();
    }


    public void UpdateSprite()
    {
        var dice = diceManager.diceSides[diceSide].GetComponent<DiceBase>();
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

    public void OnPointerClick(PointerEventData eventData)
    {
        var sequence = DOTween.Sequence();

        diceConstructionSystem.ShowDiceDetailPanel(sequence);
    }
    public void DisplayBackSides(bool isShow)
    {
        if (index >= 3)
        {
            if (isShow)
                gameObject.SetActive(false);
            else
                gameObject.SetActive(true);
        }
    }
}
