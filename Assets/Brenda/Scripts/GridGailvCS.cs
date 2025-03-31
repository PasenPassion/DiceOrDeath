using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GridGailvCS : MonoBehaviour
{
    GameObject ChooseOne;
    Dictionary<GridType, GameObject> NeedCreateObj = new Dictionary<GridType, GameObject>();
    List<GameObject> CreateObj = new List<GameObject>();
    Dictionary<GameObject, GridBase> ObjectToGridMap = new Dictionary<GameObject, GridBase>();

    void Start()
    {
        NeedCreateObj.Add(GridType.Native, Resources.Load<GameObject>("Prefabs/NativeGailvImg"));
        NeedCreateObj.Add(GridType.HolyMother, Resources.Load<GameObject>("Prefabs/HolyMotherGailvImg"));
        NeedCreateObj.Add(GridType.Partial, Resources.Load<GameObject>("Prefabs/PartialGailvImg"));
        NeedCreateObj.Add(GridType.Devoted, Resources.Load<GameObject>("Prefabs/DevotedGailvImg"));
        NeedCreateObj.Add(GridType.Coin, Resources.Load<GameObject>("Prefabs/CoinGailvImg"));
        NeedCreateObj.Add(GridType.Mechanism_1, Resources.Load<GameObject>("Prefabs/Mechanism_1Img"));
        NeedCreateObj.Add(GridType.Mechanism_2, Resources.Load<GameObject>("Prefabs/Mechanism_2Img"));
        NeedCreateObj.Add(GridType.Mechanism_3, Resources.Load<GameObject>("Prefabs/Mechanism_3Img"));
        Create();
    }

    void Create()
    {
        foreach (var kvp in GridManager.AllActiveGrids)
        {
            GridType gridType = kvp.Key;
            GridBase gridBase = kvp.Value;

            if (NeedCreateObj.TryGetValue(gridType, out GameObject prefab))
            {
                GameObject instance = Instantiate(prefab, transform.Find("Imgs"));
                CreateObj.Add(instance);
                ObjectToGridMap[instance] = gridBase;
                Image img = instance.GetComponent<Image>();
                if (img != null)
                {
                    img.fillAmount = gridBase.probability;
                }
            }
        }
    }

    public void Add()
    {
        if (ChooseOne != null)
        {
            float newAmount = ChooseOne.GetComponent<Image>().fillAmount + 0.04f;
            AdjustFillAmount(ChooseOne, newAmount);
        }
    }

    public void Decrease()
    {
        if (ChooseOne != null)
        {
            ChooseOne.GetComponent<Image>().fillAmount -= 0.04f;
            UpdateProbability();
        }
    }

    void AdjustFillAmount(GameObject target, float newAmount)
    {
        if (CreateObj.Count <= 1) { return; }
            float currentTotal = CreateObj.Sum(obj => obj.GetComponent<Image>().fillAmount);

            target.GetComponent<Image>().fillAmount = newAmount;

            float newTotal = CreateObj.Sum(obj => obj.GetComponent<Image>().fillAmount);
            float excess = newTotal - 1.0f;  // 计算超出的部分
            if (excess > 0)  // 需要调整
            {
                List<GameObject> otherObjects = CreateObj.Where(obj => obj != target).ToList();
                if (otherObjects.Count > 0)
                {
                    float share = excess / otherObjects.Count;
                    foreach (GameObject obj in otherObjects)
                    {
                        obj.GetComponent<Image>().fillAmount -= share;
                    }
                }
            }
            UpdateProbability();
    }

    void UpdateProbability()
    {
        foreach (var obj in CreateObj)
        {
            if (ObjectToGridMap.TryGetValue(obj, out GridBase gridBase))
            {
                gridBase.probability = obj.GetComponent<Image>().fillAmount;
            }
        }
    }

    void DetectClick()
    {
        PointerEventData eventData = new PointerEventData(EventSystem.current)
        {
            position = Input.mousePosition
        };

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        foreach (RaycastResult result in results)
        {
            if (CreateObj.Contains(result.gameObject))
            {
                ChooseOne = result.gameObject;
                Debug.Log($"点击了 {ChooseOne.name}");
                break;
            }
        }
    }

    public void Exit()
    {
        this.gameObject.SetActive(false);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            DetectClick();
        }
    }
}

