using UnityEngine;
using UnityEngine.EventSystems;

public class GridDetailHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public int ButtonID; // 给每个挂这个脚本的UI物体设置自己的id
    private GridDetail gridDetail;

    private void Start()
    {
        gridDetail = FindObjectOfType<GridDetail>(); // 找到场景里的GridDetail
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (gridDetail != null)
        {
            gridDetail.ShowDetail(ButtonID);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (gridDetail != null)
        {
            gridDetail.HideDetail();
        }
    }
}
