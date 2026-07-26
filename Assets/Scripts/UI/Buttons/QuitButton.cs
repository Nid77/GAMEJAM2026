using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class QuitButton : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        SoundManager.Instance.Play(SoundManager.Instance.clickSound);
        Application.Quit();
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
