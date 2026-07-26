using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QTEPopupUI : MonoBehaviour
{
    [SerializeField] private QTEMinigame minigame;
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text sequenceText; // affiche les touches ex: "↑ ↓ ← →"
    [SerializeField] private Slider timerSlider;

    private System.Collections.Generic.List<KeyCode> currentSequence;

    private void Awake()
    {
        panel.SetActive(false);
        minigame.OnSequenceGenerated += ShowSequence;
        minigame.OnKeyValidated += HighlightKey;
        minigame.OnSuccess += () => panel.SetActive(false);
        minigame.OnFail += () => panel.SetActive(false);
    }

    private void Update()
    {
        if (panel.activeSelf)
            timerSlider.value = minigame.GetTimeRemainingRatio();
    }

    private void ShowSequence(System.Collections.Generic.List<KeyCode> sequence)
    {
        currentSequence = sequence;
        panel.SetActive(true);
        RefreshDisplay();
    }

    private void HighlightKey(int validatedIndex)
    {
        RefreshDisplay(); // simple : on réaffiche en grisant les touches déjà validées
    }

    private void RefreshDisplay()
    {
        string display = "";
        for (int i = 0; i < currentSequence.Count; i++)
        {
            string arrow = KeyToArrow(currentSequence[i]);
            display += i < minigame.GetCurrentIndex()
                ? $"<color=grey>{arrow}</color> "
                : $"{arrow} ";
        }
        sequenceText.text = display;
    }

    private string KeyToArrow(KeyCode key) => key switch
    {
        KeyCode.UpArrow => "↑",
        KeyCode.DownArrow => "↓",
        KeyCode.LeftArrow => "←",
        KeyCode.RightArrow => "→",
        _ => "?"
    };
}