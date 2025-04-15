using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DiceUI_Info : MonoBehaviour
{
    bool isNew = true;
    public DiceManager diceManager;
    DiceConstructionSystem diceConstructionSystem;
    public TextAsset DescriptionData;
    Dictionary<DiceEffect, string> effectDescription = new();
    public Image[] pointImage;
    public Image materialImage;
    public Image sealImage;
    public TextMeshProUGUI pointText;
    public TextMeshProUGUI materialText;
    public TextMeshProUGUI sealText;
    int index;
    void Init()
    {
        diceConstructionSystem = FindObjectOfType<DiceConstructionSystem>();
        diceManager = FindObjectOfType<DiceManager>();
        //读取效果描述文本，存入字典
        foreach (string line in DescriptionData.text.Split('\n'))
        {
            string[] effectInfo = line.Split('|');
            if (effectInfo.Length == 2)
            {
                DiceEffect effect = (DiceEffect)System.Enum.Parse(typeof(DiceEffect), effectInfo[0]);
                string description = effectInfo[1];
                effectDescription.Add(effect, description);
            }
        }
    }
    public void ShowDetail(int index)
    {
        if (isNew)
        {
            isNew = false;
            Init();
        }
        gameObject.SetActive(true);
        this.index = index;
        UpdateSprite();
        UpdateText();
    }
    void UpdateText()
    {
        //获取该骰子面的信息
        var dice = diceManager.DiceRoot.GetChild(index).GetComponent<DiceBase>();
        var points = dice.Points;
        DiceMaterial material = dice.Material;
        Seal seal = dice.Seal;

        string str = "点数:";
        for (int i = 0; i < points.Count; i++)
        {
            if (i == 0)
                str += points[i].ToString();
            else
                str += "." + points[i].ToString();
        }
        pointText.text = str;

        DiceEffect effect;

        if (material != DiceMaterial.None)
        {
            effect = (DiceEffect)System.Enum.Parse(typeof(DiceEffect), material.ToString());
            Debug.Log($"effect:{effect}+{material}");
            materialText.text = effectDescription[effect];
        }
        else
        {
            materialText.text = "无材质";
        }


        if (seal != Seal.None)
        {
            effect = (DiceEffect)System.Enum.Parse(typeof(DiceEffect), seal.ToString());
            Debug.Log($"effect:{effect}+{seal}");
            sealText.text = effectDescription[effect];
        }
        else
        {
            sealText.text = "无印章";
        }
    }
    public void UpdateSprite()
    {
        var dice = diceManager.DiceRoot.GetChild(index).GetComponent<DiceBase>();

        //基础点数
        var point0 = dice.Points[0];
        pointImage[0].sprite = diceManager.pointSprites[point0 - 1];
        //共用点数左
        if (dice.Points.Count > 1)
        {
            var point1 = dice.Points[1];
            pointImage[1].gameObject.SetActive(true);
            pointImage[1].sprite = diceManager.coexistLeftSprites[point1 - 1];
        }
        else
        {
            pointImage[1].gameObject.SetActive(false);
        }
        //共用点数右
        if (dice.Points.Count > 2)
        {
            var point2 = dice.Points[2];
            pointImage[2].gameObject.SetActive(true);
            pointImage[2].sprite = diceManager.coexistLeftSprites[point2 - 1];
        }
        else
        {
            pointImage[2].gameObject.SetActive(false);
        }
        //材质底片
        var material = dice.Material;
        materialImage.sprite = diceManager.materialSprites[(int)material];
        //印章
        var seal = dice.Seal;
        if (seal != Seal.None)
        {
            sealImage.gameObject.SetActive(true);
            sealImage.sprite = diceManager.sealSprites[(int)seal - 1];
        }
        else
        {
            sealImage.gameObject.SetActive(false);
        }
    }
}
