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
    GameObject targetToHide;
    GameObject ChooseOne;
    public GameObject Frame;
    public Transform ImgParent;
    List<GameObject> CreateObj = new List<GameObject>();
    Dictionary<GameObject, GridSO> ObjectToGridMap = new Dictionary<GameObject, GridSO>();
    [SerializeField] private float JianGe;
    private float fillAnimationDuration = 1f;
    int spendMoney;
    int clickCount = 1;
    public TextMeshProUGUI IncreaseCostText;
    public TextMeshProUGUI DecreaseCostText;
    GameObject ZuiYeObject = null;
    void Start()
    {
        processManager = ProcessManager.Instance;
        targetToHide = FindObjectOfType<GridGailvCS>().gameObject;
        spendMoney = clickCount + 2;
        spendMoneyAndUpdateText(DecreaseCostText, spendMoney);
        spendMoneyAndUpdateText(IncreaseCostText, spendMoney);
    }
    public void IdentifyNextProcess(ProcessState state)  //在需要概率构筑时调用这个函数
    {
        nextProcessState = state;
        Create();
        Choose();
    }
    void Create()
    {
        CreateObj.Clear();
        ObjectToGridMap.Clear();
        ZuiYeObject = null;

        var activeGrids = GridManager.AllActiveGrids.ToList();
        if (activeGrids.Count == 0) return;

        // 将ZuiYe分离出来
        var normalGrids = activeGrids.Where(kvp => kvp.Key != GridType.ZuiYe).ToList();
        var zuiYeGrid = activeGrids.FirstOrDefault(kvp => kvp.Key == GridType.ZuiYe);

        int i = 0;

        // 普通格子先实例化
        foreach (var kvp in normalGrids)
        {
            GridSO gridSO = kvp.Value;
            GameObject instance = Instantiate(GridManager.prefab, ImgParent);
            RectTransform rect = instance.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(0f, -i * JianGe);
            instance.transform.Find("GridImg").GetComponent<Image>().sprite = gridSO.sprite;
            CreateObj.Add(instance);
            ObjectToGridMap[instance] = gridSO;

            var img = instance.transform.Find("FillAmount").GetComponent<Image>();
            img.fillAmount = 0f;

            i++;
        }

        // 如果有醉夜格子，最后一个再实例化它
        if (!zuiYeGrid.Equals(default(KeyValuePair<GridType, GridSO>)))
        {
            GridSO gridSO = zuiYeGrid.Value;
            GameObject instance = Instantiate(GridManager.prefab, ImgParent);
            RectTransform rect = instance.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(0f, -i * JianGe);
            instance.transform.Find("GridImg").GetComponent<Image>().sprite = gridSO.sprite;
            CreateObj.Add(instance);
            ObjectToGridMap[instance] = gridSO;
            ZuiYeObject = instance; // 标记为醉夜对象

            var img = instance.transform.Find("FillAmount").GetComponent<Image>();
            img.fillAmount = 0f; // 永远为0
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
                    Image img = obj.transform.Find("FillAmount").gameObject.GetComponent<Image>();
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
                Image img = obj.transform.Find("FillAmount").gameObject.GetComponent<Image>();
                if (img != null)
                {
                    img.fillAmount = targetFillAmounts[obj]; // 确保填充最终达到目标值
                }
            }
        }
    }
    void Choose()
    {
        List<GameObject> selectable = CreateObj.Where(obj => obj != ZuiYeObject).ToList();
        if (selectable.Count == 0) return;

        int a = UnityEngine.Random.Range(0, selectable.Count);
        ChooseOne = selectable[a];
        StartRollAnimation(3, 0.05f, 0.3f);
    }

    public void StartRollAnimation(int loops, float initialStayTime, float finalStayTime)
    {
        StartCoroutine(RollToChooseOne(loops, initialStayTime, finalStayTime));
    }

    IEnumerator RollToChooseOne(int loops, float initialStayTime, float finalStayTime)
    {
        if (CreateObj.Count == 0 || ChooseOne == null || Frame == null) yield break;

        int totalSteps = loops * CreateObj.Count;
        int currentIndex = 0;

        int finalIndex = CreateObj.IndexOf(ChooseOne);
        totalSteps += finalIndex; // 多走到目标

        for (int step = 0; step <= totalSteps; step++)
        {
            GameObject targetObj = CreateObj[currentIndex];
            Frame.transform.position = targetObj.transform.position;

            // 计算当前停顿时间
            float t = (float)step / totalSteps; // 0到1
            float currentStayTime = Mathf.Lerp(initialStayTime, finalStayTime, t); // 线性增加，也可以改成其他插值，比如 Mathf.SmoothStep

            yield return new WaitForSeconds(currentStayTime);

            currentIndex = (currentIndex + 1) % CreateObj.Count;
        }

        // 最后确保停在目标
        Frame.transform.position = ChooseOne.transform.position;
    }

    public void Decrease()
    {
        if (ChooseOne != null)
        {
            if (CreateObj.Count<=1||!processManager.isEnoughCoins(spendMoney)|| ChooseOne.transform.Find("FillAmount").gameObject.GetComponent<Image>().fillAmount<=0.0001f)
            {
                return;
            }
            processManager.ChangeCoinsNumber(-spendMoney);
            AudioManager.Instance.PlaySfx("minus_gailv");
            clickCount++;
            spendMoney = clickCount +2;
            spendMoneyAndUpdateText(DecreaseCostText, spendMoney);
            spendMoneyAndUpdateText(IncreaseCostText, spendMoney);
            AdjustFillAmount(ChooseOne, ChooseOne.transform.Find("FillAmount").gameObject.GetComponent<Image>().fillAmount - 0.03f);
        }
    }

    public void Increase()
    {
        if (ChooseOne != null)
        {
            if (CreateObj.Count <= 1 || !processManager.isEnoughCoins(spendMoney)||ChooseOne.transform.Find("FillAmount").gameObject.GetComponent<Image>().fillAmount >=1)
            {
                return;
            }
            processManager.ChangeCoinsNumber(-spendMoney);
            AudioManager.Instance.PlaySfx("add_gailv");
            clickCount++;
            spendMoney = clickCount +2;
            spendMoneyAndUpdateText(IncreaseCostText, spendMoney);
            spendMoneyAndUpdateText(DecreaseCostText, spendMoney);
            AdjustFillAmount(ChooseOne, ChooseOne.transform.Find("FillAmount").gameObject.GetComponent<Image>().fillAmount + 0.03f);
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

        float delta = newAmount - target.transform.Find("FillAmount").GetComponent<Image>().fillAmount;
        float availableShare = -delta;

        target.transform.Find("FillAmount").GetComponent<Image>().fillAmount = Mathf.Clamp(newAmount, 0f, 1f);

        // 排除 ZuiYe
        List<GameObject> otherObjects = CreateObj.Where(obj => obj != target && obj != ZuiYeObject).ToList();
        if (otherObjects.Count > 0)
        {
            float sharePerObject = availableShare / otherObjects.Count;

            foreach (GameObject obj in otherObjects)
            {
                float newFill = obj.transform.Find("FillAmount").GetComponent<Image>().fillAmount + sharePerObject;
                obj.transform.Find("FillAmount").GetComponent<Image>().fillAmount = Mathf.Clamp(newFill, 0f, 1f);
            }
        }

        NormalizeFillAmounts();
    }
    void NormalizeFillAmounts()
    {
        float total = CreateObj
            .Where(obj => obj != ZuiYeObject)
            .Sum(obj => obj.transform.Find("FillAmount").GetComponent<Image>().fillAmount);

        if (total == 0) return;

        foreach (GameObject obj in CreateObj)
        {
            if (obj == ZuiYeObject)
            {
                obj.transform.Find("FillAmount").GetComponent<Image>().fillAmount = 0f;
                if (ObjectToGridMap.TryGetValue(obj, out GridSO zuiyeGrid))
                    zuiyeGrid.probability = 0f;
                continue;
            }

            var fillImg = obj.transform.Find("FillAmount").GetComponent<Image>();
            fillImg.fillAmount /= total;

            if (ObjectToGridMap.TryGetValue(obj, out GridSO gridSO))
            {
                gridSO.probability = fillImg.fillAmount;
            }
        }
    }

    public void NextState()
    {
        processManager.changeState(nextProcessState, ProcessState.None);
    }
   
}