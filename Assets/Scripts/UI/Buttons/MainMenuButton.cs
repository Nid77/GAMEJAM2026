using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class MainMenuButton : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        GameManager.Instance.MainMenu();
    }
}
