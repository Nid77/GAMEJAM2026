using UnityEngine;
using System.Collections.Generic;
using System;


public class RandomEventManager : MonoBehaviour
{
    public static RandomEventManager Instance { get; private set; }

    [SerializeField] private List<RandomEventData> eventPool;
    [SerializeField] public float cooldownDuration = 15f;

    private float cooldownTimer;
    private float timeWhenQuestionAppeared;
    private RandomEventData currentEvent;

    public event Action<RandomEventData> OnNewEvent;

    private void Awake() { Instance = this; }

    private void Update()
    {
        if (GameManager.Instance.IsGameOver) return;
        cooldownTimer -= Time.deltaTime;
        if (cooldownTimer <= 0f) TriggerNewEvent();
    }

    private void TriggerNewEvent()
    {
        Debug.Log("RandomEventManager: Triggering new event");
        currentEvent = eventPool[UnityEngine.Random.Range(0, eventPool.Count)];
        cooldownTimer = cooldownDuration;
        timeWhenQuestionAppeared = Time.time;
        OnNewEvent?.Invoke(currentEvent);
    }

    // Appelé par l'UI quand le joueur répond
    public void Answer(bool yes)
    {
        float elapsed = Time.time - timeWhenQuestionAppeared;
        float penalty = cooldownDuration - elapsed; // "temps total max - temps mis"
        
        if(penalty <=0f) { penalty = cooldownDuration; } // si le joueur répond après le temps imparti, on applique la pénalité maximale

        GameManager.Instance.SubtractTime(penalty);

        if (yes)
        {
            foreach (var effect in currentEvent.yesEffects){
                Debug.Log($"RandomEventManager: Applying YES effect {effect.type} {effect.amount}");
                ResourceManager.Instance.Modify(effect.type, effect.amount);
            }
                
        }
        // "non" → rien

        currentEvent = null;
    }
}