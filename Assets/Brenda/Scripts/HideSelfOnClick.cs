using UnityEngine;
using UnityEngine.EventSystems;

public class HideSelfOnClick : MonoBehaviour, IPointerClickHandler
{
    GridGailvCS gridGailvCS;
    public void OnPointerClick(PointerEventData eventData)
    {
        gridGailvCS=FindObjectOfType<GridGailvCS>();
        gridGailvCS.NextState();
        gameObject.transform.parent.gameObject.SetActive(false);
    }
}
