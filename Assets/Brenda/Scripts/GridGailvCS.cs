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
    Transform ImgParent;
    public static Dictionary<GridType, GameObject> NeedCreateObj = new Dictionary<GridType, GameObject>();
    List<GameObject> CreateObj = new List<GameObject>();
    Dictionary<GameObject, GridSO> ObjectToGridMap = new Dictionary<GameObject, GridSO>();
    [SerializeField] private float JianGe;
    private float fillAnimationDuration = 1f;
    int spendMoney;
    int clickCount = 1;
    public TextMeshProUGUI IncreaseCostText;
    public TextMeshProUGUI DecreaseCostText;
    void Start()
    {
        processManager = ProcessManager.Instance;
        if (processManager.isNewGame)
        {
            NeedCreateObj.Add(GridType.XuTai, Resources.Load<GameObject>("Prefabs/UI/XuTai"));
            NeedCreateObj.Add(GridType.HolyMother, Resources.Load<GameObject>("Prefabs/UI/HolyMother"));
            NeedCreateObj.Add(GridType.QiQi, Resources.Load<GameObject>("Prefabs/UI/QiQi"));
            NeedCreateObj.Add(GridType.XueMeng, Resources.Load<GameObject>("Prefabs/UI/XueMeng"));
            NeedCreateObj.Add(GridType.TaiYi, Resources.Load<GameObject>("Prefabs/UI/TaiYi"));
            NeedCreateObj.Add(GridType.LingShu, Resources.Load<GameObject>("Prefabs/UI/LingShu"));
            NeedCreateObj.Add(GridType.YiShu, Resources.Load<GameObject>("Prefabs/UI/YiShu"));
            NeedCreateObj.Add(GridType.YongDao, Resources.Load<GameObject>("Prefabs/UI/YongDao"));
            NeedCreateObj.Add(GridType.ChuJia, Resources.Load<GameObject>("Prefabs/UI/ChuJia"));
            NeedCreateObj.Add(GridType.TaiQi, Resources.Load<GameObject>("Prefabs/UI/TaiQi"));
        }
        ImgParent = transform.Find("Imgs");
        targetToHide = FindObjectOfType<GridGailvCS>().gameObject;
        Create();
        spendMoney = clickCount * 3 + 1;
        spendMoneyAndUpdateText(DecreaseCostText, spendMoney);
        spendMoneyAndUpdateText(IncreaseCostText, spendMoney);
        Choose();
    }
    public void IdentifyNextProcess(ProcessState state)
    {
        nextProcessState = state;
    }
    void Create()
    {
        int count = GridEffectCS.AllActiveGrids.Count;
        if (count == 0) return;

        int i = 0;
        foreach (var kvp in GridEffectCS.AllActiveGrids)
        {
            GridType gridType = kvp.Key;
            GridSO GridSO = kvp.Value;

            if (NeedCreateObj.TryGetValue(gridType, out GameObject prefab))
            {
                Vector3 spawnPosition = ImgParent.position - new Vector3(0f, i * JianGe, 0f);
                GameObject instance = Instantiate(prefab, spawnPosition, Quaternion.identity, ImgParent);

                CreateObj.Add(instance);
                ObjectToGridMap[instance] = GridSO;

                Image img = instance.transform.Find("FillAmount").gameObject.GetComponent<Image>();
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
        int a = UnityEngine.Random.Range(0, CreateObj.Count);
        ChooseOne = CreateObj[a];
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
            if (!processManager.isEnoughCoins(spendMoney))
            {
                return;
            }
            processManager.ChangeCoinsNumber(-spendMoney);
            AudioManager.Instance.PlaySfx("minus_gailv");
            clickCount++;
            spendMoney = clickCount * 3 + 1;
            spendMoneyAndUpdateText(DecreaseCostText, spendMoney);
            spendMoneyAndUpdateText(IncreaseCostText, spendMoney);
            AdjustFillAmount(ChooseOne, ChooseOne.transform.Find("FillAmount").gameObject.GetComponent<Image>().fillAmount - 0.04f);
        }
    }

    public void Increase()
    {
        if (ChooseOne != null)
        {
            if (!processManager.isEnoughCoins(spendMoney))
            {
                return;
            }
            processManager.ChangeCoinsNumber(-spendMoney);
            AudioManager.Instance.PlaySfx("add_gailv");
            clickCount++;
            spendMoney = clickCount * 3 + 1;
            spendMoneyAndUpdateText(IncreaseCostText, spendMoney);
            spendMoneyAndUpdateText(DecreaseCostText, spendMoney);
            AdjustFillAmount(ChooseOne, ChooseOne.transform.Find("FillAmount").gameObject.GetComponent<Image>().fillAmount + 0.04f);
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

        float totalFill = CreateObj.Sum(obj => obj.transform.Find("FillAmount").gameObject.GetComponent<Image>().fillAmount);
        float delta = newAmount - target.transform.Find("FillAmount").gameObject.GetComponent<Image>().fillAmount;
        float availableShare = -delta;

        target.transform.Find("FillAmount").gameObject.GetComponent<Image>().fillAmount = Mathf.Clamp(newAmount, 0f, 1f);

        List<GameObject> otherObjects = CreateObj.Where(obj => obj != target).ToList();
        if (otherObjects.Count > 0)
        {
            float sharePerObject = availableShare / otherObjects.Count;

            foreach (GameObject obj in otherObjects)
            {
                float newFill = obj.transform.Find("FillAmount").gameObject.GetComponent<Image>().fillAmount + sharePerObject;
                obj.transform.Find("FillAmount").gameObject.GetComponent<Image>().fillAmount = Mathf.Clamp(newFill, 0f, 1f);
            }
        }

        NormalizeFillAmounts();
    }

    void NormalizeFillAmounts()
    {
        float total = CreateObj.Sum(obj => obj.transform.Find("FillAmount").gameObject.GetComponent<Image>().fillAmount);
        if (total == 0) return;

        foreach (GameObject obj in CreateObj)
        {
            obj.transform.Find("FillAmount").gameObject.GetComponent<Image>().fillAmount /= total;
            if (ObjectToGridMap.TryGetValue(obj, out GridSO GridSO))
            {
                GridSO.probability = obj.transform.Find("FillAmount").gameObject.GetComponent<Image>().fillAmount;
            }
        }
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // 鼠标左键
        {
            if (!IsPointerOverTargetUI())
            {
                if (targetToHide != null)
                {
                    targetToHide.SetActive(false);
                    processManager.changeState(nextProcessState, ProcessState.None);
                }
            }
        }
    }
    bool IsPointerOverTargetUI()
    {
        PointerEventData pointerData = new PointerEventData(EventSystem.current)
        {
            position = Input.mousePosition
        };

        var raycastResults = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, raycastResults);

        foreach (var result in raycastResults)
        {
            if (result.gameObject.transform.IsChildOf(targetToHide.transform))
            {
                return true; // 点击到目标UI本身或其子物体
            }
        }
        return false; // 没点到
    }
    
}