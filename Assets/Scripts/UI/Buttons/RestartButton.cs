using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class RestartButton : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        SoundManager.Instance.Play(SoundManager.Instance.clickSound);
        GameManager.Instance.Restart();
    }
    public void OnPointerEnter(PointerEventData eventData)
    {   
        transform.GetChild(0).GetComponent<TMP_Text>().color = Color.blue;
    }
    public void OnPointerExit(PointerEventData eventData)
    {   
        transform.GetChild(0).GetComponent<TMP_Text>().color = Color.black;
    }
}
