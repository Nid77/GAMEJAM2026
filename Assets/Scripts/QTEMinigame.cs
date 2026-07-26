using System;
using System.Collections.Generic;
using UnityEngine;

public class QTEMinigame : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private KeyCode[] possibleKeys = {
        KeyCode.UpArrow, KeyCode.DownArrow, KeyCode.LeftArrow, KeyCode.RightArrow
    };
    [SerializeField] private int sequenceLength = 5;
    [SerializeField] private float timeLimit = 3f; // temps total pour toute la séquence

    private List<KeyCode> sequence;
    private int currentIndex;
    private float timeRemaining;
    private bool isRunning;

    // Events pour brancher l'UI dessus
    public event Action<List<KeyCode>> OnSequenceGenerated; // pour afficher la séquence
    public event Action<int> OnKeyValidated;                // index de la touche réussie (pour highlight)
    public event Action OnSuccess;
    public event Action OnFail;

    public void StartMinigame()
    {
        sequence = GenerateSequence();
        currentIndex = 0;
        timeRemaining = timeLimit;
        isRunning = true;

        OnSequenceGenerated?.Invoke(sequence);
    }

    private List<KeyCode> GenerateSequence()
    {
        var result = new List<KeyCode>();
        for (int i = 0; i < sequenceLength; i++)
            result.Add(possibleKeys[UnityEngine.Random.Range(0, possibleKeys.Length)]);
        return result;
    }

    private void Update()
    {
        if (!isRunning) return;

        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f)
        {
            Fail();
            return;
        }

        CheckInput();
    }

    private void CheckInput()
    {
        KeyCode expectedKey = sequence[currentIndex];

        // Si la bonne touche est pressée -> on avance
        if (Input.GetKeyDown(expectedKey))
        {
            OnKeyValidated?.Invoke(currentIndex);
            currentIndex++;

            if (currentIndex >= sequence.Count)
                Success();
            return;
        }

        // Si une AUTRE touche (parmi celles utilisées par le QTE) est pressée -> échec direct
        foreach (var key in possibleKeys)
        {
            if (key != expectedKey && Input.GetKeyDown(key))
            {
                Fail();
                return;
            }
        }
    }

    private void Success()
    {
        isRunning = false;
        OnSuccess?.Invoke();
    }

    private void Fail()
    {
        isRunning = false;
        OnFail?.Invoke();
    }

    public float GetTimeRemainingRatio() => Mathf.Clamp01(timeRemaining / timeLimit);
    public int GetCurrentIndex() => currentIndex;
}