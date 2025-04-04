using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GridGailvCS : MonoBehaviour
{
    public ProcessManager processManager;
    ProcessState nextProcessState;
    GameObject ChooseOne;
    Transform ImgParent;
    Dictionary<GridType, GameObject> NeedCreateObj = new Dictionary<GridType, GameObject>();
    List<GameObject> CreateObj = new List<GameObject>();
    Dictionary<GameObject, GridBase> ObjectToGridMap = new Dictionary<GameObject, GridBase>();
    [SerializeField] private int JianGe;
    private float fillAnimationDuration = 1f;

    int clickCount = 1;
    public TextMeshProUGUI IncreaseCostText;
    public TextMeshProUGUI DecreaseCostText;
    void Start()
    {
        processManager = FindObjectOfType<ProcessManager>();

        NeedCreateObj.Add(GridType.Native, Resources.Load<GameObject>("Prefabs/Img/NativeGailvImg"));
        NeedCreateObj.Add(GridType.HolyMother, Resources.Load<GameObject>("Prefabs/Img/HolyMotherGailvImg"));
        NeedCreateObj.Add(GridType.Partial, Resources.Load<GameObject>("Prefabs/Img/PartialGailvImg"));
        NeedCreateObj.Add(GridType.Devoted, Resources.Load<GameObject>("Prefabs/Img/DevotedGailvImg"));
        NeedCreateObj.Add(GridType.Coin, Resources.Load<GameObject>("Prefabs/Img/CoinGailvImg"));
        NeedCreateObj.Add(GridType.Mechanism_1, Resources.Load<GameObject>("Prefabs/Img/Mechanism_1Img"));
        NeedCreateObj.Add(GridType.Mechanism_2, Resources.Load<GameObject>("Prefabs/Img/Mechanism_2Img"));
        NeedCreateObj.Add(GridType.Mechanism_3, Resources.Load<GameObject>("Prefabs/Img/Mechanism_3Img"));
        ImgParent = transform.Find("Imgs");
        Create();
        Choose();
    }
    public void IdentifyNextProcess(ProcessState state)
    {
        nextProcessState = state;
    }
    float Compute(int count, int i)
    {
        float xOffset = 0;
        if (count % 2 == 0)
        {
            xOffset = (i - count / 2) * JianGe + JianGe / 2;
        }
        else
        {
            int centerIndex = count / 2;
            xOffset = (i - centerIndex) * JianGe;
        }
        return xOffset;
    }

    void Create()
    {
        int count = GridManager.AllActiveGrids.Count;
        if (count == 0) return;
        int i = 0;
        foreach (var kvp in GridManager.AllActiveGrids)
        {
            GridType gridType = kvp.Key;
            GridBase gridBase = kvp.Value;

            if (NeedCreateObj.TryGetValue(gridType, out GameObject prefab))
            {
                GameObject instance = Instantiate(
                    prefab,
                    new Vector3(ImgParent.position.x + Compute(count, i), ImgParent.position.y, ImgParent.position.z),
                    Quaternion.identity,
                    ImgParent
                );

                CreateObj.Add(instance);
                ObjectToGridMap[instance] = gridBase;

                Image img = instance.GetComponent<Image>();
                if (img != null)
                {
                    img.fillAmount = 0f; // 初始化为 0
                }
                i++;
            }
        }
        StartCoroutine(FillAmountAnimation());
    }

    IEnumerator FillAmountAnimation()
    {
        float elapsedTime = 0f;
        Dictionary<GameObject, float> targetFillAmounts = CreateObj.ToDictionary(obj => obj, obj => ObjectToGridMap[obj].probability);

        while (elapsedTime < fillAnimationDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / fillAnimationDuration;

            foreach (GameObject obj in CreateObj)
            {
                if (obj != null)
                {
                    Image img = obj.GetComponent<Image>();
                    if (img != null)
                    {
                        img.fillAmount = Mathf.Lerp(0f, targetFillAmounts[obj], progress);
                    }
                }
            }
            yield return null;
        }

        foreach (GameObject obj in CreateObj)
        {
            if (obj != null)
            {
                Image img = obj.GetComponent<Image>();
                if (img != null)
                {
                    img.fillAmount = targetFillAmounts[obj]; // 确保填充最终达到目标值
                }
            }
        }
    }
    void Choose()
    {
        int a = UnityEngine.Random.Range(0, CreateObj.Count);
        ChooseOne = CreateObj[a];
    }
    public void Decrease()
    {
        if (ChooseOne != null)
        {
            int spendMoney = clickCount * 3 + 1;
            if (!processManager.isEnoughCoins(spendMoney))
            {
                return;
            }
            processManager.ChangeCoinsNumber(-spendMoney);
            spendMoneyAndUpdateText(DecreaseCostText, spendMoney);
            spendMoneyAndUpdateText(IncreaseCostText, spendMoney);
            AdjustFillAmount(ChooseOne, ChooseOne.GetComponent<Image>().fillAmount - 0.04f);
            clickCount++;
        }
    }

    public void Increase()
    {
        if (ChooseOne != null)
        {
            int spendMoney = clickCount * 3 + 1;
            if (!processManager.isEnoughCoins(spendMoney))
            {
                return;
            }
            processManager.ChangeCoinsNumber(-spendMoney);
            spendMoneyAndUpdateText(IncreaseCostText, spendMoney);
            spendMoneyAndUpdateText(DecreaseCostText, spendMoney);
            AdjustFillAmount(ChooseOne, ChooseOne.GetComponent<Image>().fillAmount + 0.04f);
            clickCount++;
        }
    }

    void spendMoneyAndUpdateText(TextMeshProUGUI text, int cost)
    {
        string moneyStr = cost.ToString();
        string moneytext = "<sprite=10>";
        foreach (char c in moneyStr)
        {
            moneytext = moneytext + "<sprite=" + c + ">";

        }
        text.text = moneytext;
    }
    void AdjustFillAmount(GameObject target, float newAmount)
    {
        if (CreateObj.Count <= 1) return;

        float totalFill = CreateObj.Sum(obj => obj.GetComponent<Image>().fillAmount);
        float delta = newAmount - target.GetComponent<Image>().fillAmount;
        float availableShare = -delta;

        target.GetComponent<Image>().fillAmount = Mathf.Clamp(newAmount, 0f, 1f);

        List<GameObject> otherObjects = CreateObj.Where(obj => obj != target).ToList();
        if (otherObjects.Count > 0)
        {
            float sharePerObject = availableShare / otherObjects.Count;

            foreach (GameObject obj in otherObjects)
            {
                float newFill = obj.GetComponent<Image>().fillAmount + sharePerObject;
                obj.GetComponent<Image>().fillAmount = Mathf.Clamp(newFill, 0f, 1f);
            }
        }

        NormalizeFillAmounts();
    }

    void NormalizeFillAmounts()
    {
        float total = CreateObj.Sum(obj => obj.GetComponent<Image>().fillAmount);
        if (total == 0) return;

        foreach (GameObject obj in CreateObj)
        {
            obj.GetComponent<Image>().fillAmount /= total;
            if (ObjectToGridMap.TryGetValue(obj, out GridBase gridBase))
            {
                gridBase.probability = obj.GetComponent<Image>().fillAmount;
            }
        }
    }

    public void Exit()
    {
        AudioManager.Instance.PlaySfx("click");
        gameObject.SetActive(false);
        processManager.changeState(nextProcessState, ProcessState.GameStart);
    }

}