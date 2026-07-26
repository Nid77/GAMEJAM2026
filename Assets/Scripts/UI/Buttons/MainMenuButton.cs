using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class MainMenuButton : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        SoundManager.Instance.Play(SoundManager.Instance.clickSound);
        GameManager.Instance.MainMenu();
    }
}
