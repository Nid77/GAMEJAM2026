using UnityEngine;
using UnityEngine.EventSystems;

public class ClosePopupButton : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        SoundManager.Instance.Play(SoundManager.Instance.clickSound);
        PopupSpawn.Instance.gameObject.SetActive(false);
    }
}
