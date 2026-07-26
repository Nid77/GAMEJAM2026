using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using TMPro;

public class PopupButton : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        SoundManager.Instance.Play(SoundManager.Instance.clickSound);
        PopupSpawn.Instance.OnAnswerSelected(transform.GetSiblingIndex()+transform.parent.GetSiblingIndex());
    }

    public void OnPointerEnter(PointerEventData eventData)
    {   
        //Debug.Log("Hovering over button " + transform.GetSiblingIndex());
        transform.GetChild(0).GetComponent<TMP_Text>().color = Color.blue;
        PopupSpawn.Instance.OnAnswerHovered(transform.GetSiblingIndex()+transform.parent.GetSiblingIndex());
    }

    public void OnPointerExit(PointerEventData eventData)
    {   
//Debug.Log("Stopped hovering over button " + transform.GetSiblingIndex());
        transform.GetChild(0).GetComponent<TMP_Text>().color = Color.black;
        PopupSpawn.Instance.OnAnswerHovered(-1);
    }
}
