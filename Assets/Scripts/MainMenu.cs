using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private AudioClip mainMenuMusic; // Assign the main menu music clip in the inspector
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SoundManager.Instance.PlayMusic(mainMenuMusic);
    }

}
