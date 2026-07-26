using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameTimer : MonoBehaviour
{
    
    [SerializeField] private int totalCountdown = 300;
    [SerializeField] private TMP_Text timerText;

    [SerializeField] private Slider clockSlider;
    void Start()
    {
        timerText.text = totalCountdown.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        clockSlider.value -=Time.deltaTime;
        if (clockSlider.value <= 0)
        {
            TickDown();
        }   
    }
    public void TickDown()
    {
        totalCountdown--;
        timerText.text = totalCountdown.ToString();
        clockSlider.value = 1f;
        if (totalCountdown <= 0)
        {
            Debug.Log("You win!");
            GameManager.Instance.EndGame();
            return;
        }
    }
}
