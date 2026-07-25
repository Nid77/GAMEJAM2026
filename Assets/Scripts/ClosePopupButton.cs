using UnityEngine;
using UnityEngine.EventSystems;

public class ClosePopupButton : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        PopupSpawn.Instance.gameObject.SetActive(false);
    }
}
