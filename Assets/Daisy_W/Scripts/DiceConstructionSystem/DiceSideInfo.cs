using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DiceSideInfo : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    DiceManager diceManager;
    public Image detailImage;
    public Vector2 offset;
    TextMeshProUGUI detailText;
    //UI与非UI物体的区分
    RectTransform rectTransform;
    //子物体序号
    int index;
    void Start()
    {
        diceManager = FindObjectOfType<DiceManager>();
        detailText = detailImage.GetComponentInChildren<TextMeshProUGUI>();

        rectTransform = GetComponent<RectTransform>();
        index = transform.GetSiblingIndex();
        if (rectTransform != null)
            UpdateSprite();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        detailImage.gameObject.SetActive(true);
        if (rectTransform != null)
            detailImage.rectTransform.position = (Vector2)rectTransform.position + offset;

        //获取该骰子面的信息
        var dice = diceManager.DiceRoot.GetChild(index).GetComponent<DiceBase>();
        var points = dice.Points;
        PointAddMode addMode = dice.AddMode;
        Seal seal = dice.Seal;
        DiceMaterial material = dice.Material;

        string str = "当前点数:";
        for (int i = 0; i < points.Count; i++)
        {
            if (i == 0)
                str += points[i].ToString();
            else
                str += "." + points[i].ToString();
        }
        str += "\n加点方式:" + addMode.ToString();
        str += "\n印章:" + seal.ToString();
        str += "\n材质:" + material.ToString();

        detailText.text = str;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        detailImage.gameObject.SetActive(false);
    }
    public void UpdateSprite()
    {
        var dice = diceManager.DiceRoot.GetChild(index).GetComponent<DiceBase>();
        var point = dice.Points[0];
        GetComponent<Image>().sprite = diceManager.pointSprites[point - 1];
    }
}
