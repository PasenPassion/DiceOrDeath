using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GridEffectCS : MonoBehaviour
{
    List<string>AllGridsType = new List<string>();
    int XianShiNumber = 3;
    List<string> ShuaXinGridsType = new List<string>();
    List<Image> XianShiImageList = new List<Image>();
    List<TextMeshProUGUI> XianShiTextList = new List<TextMeshProUGUI>();
    Image GridImage1;
    Image GridImage2;
    Image GridImage3;
    TextMeshProUGUI GridText1;
    TextMeshProUGUI GridText2;
    TextMeshProUGUI GridText3;
    void Start()
    {
        GridImage1 = transform.Find("Grid1/Grid1Image").gameObject.GetComponent<Image>();
        GridImage2 = transform.Find("Grid2/Grid2Image").gameObject.GetComponent<Image>();
        GridImage3 = transform.Find("Grid3/Grid3Image").gameObject.GetComponent<Image>();
        GridText1 = transform.Find("Grid1/Grid1Text").gameObject.GetComponent<TextMeshProUGUI>();
        GridText2 = transform.Find("Grid2/Grid2Text").gameObject.GetComponent<TextMeshProUGUI>();
        GridText3 = transform.Find("Grid3/Grid3Text").gameObject.GetComponent<TextMeshProUGUI>();
        AllGridsType.Add("Native");
        AllGridsType.Add("HolyMother");
        AllGridsType.Add("Partial");
        AllGridsType.Add("Devoted");
        AllGridsType.Add("Coin");
        AllGridsType.Add("Mechanism_1");
        AllGridsType.Add("Mechanism_2");
        AllGridsType.Add("Mechanism_3");
        XianShiImageList.Add(GridImage1);
        XianShiImageList.Add(GridImage2);
        XianShiImageList.Add(GridImage3);
        XianShiTextList.Add(GridText1);
        XianShiTextList.Add(GridText2);
        XianShiTextList.Add(GridText3);
        Create();
    }
    public void Create()
    {
        while (ShuaXinGridsType.Count < XianShiNumber)
        {
            int a = Random.Range(0, AllGridsType.Count);
            if (!ShuaXinGridsType.Contains(AllGridsType[a]))
            {
                ShuaXinGridsType.Add(AllGridsType[a]);
            }
        }
        for (int i = 0; i < XianShiNumber; i++)
        {
            XianShiImageList[i].sprite = Resources.Load<Sprite>("Arts/"+ ShuaXinGridsType[i]);
            XianShiTextList[i].text = ShuaXinGridsType[i];
        }
        ShuaXinGridsType.Clear();
    }
    
    void Update()
    {
        
    }
}
