using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using UnityEngine.UI;

public class Problem : MonoBehaviour, IPointerClickHandler
{
    public ProblemData data;
    [SerializeField] public float timeForExplosion = 5f;
    [SerializeField] private Slider explosionSlider;
    public float explodeTimer;

    private void Start()
    {   
        timeForExplosion = ProblemSpawner.Instance.explosionTimers[ProblemSpawner.Instance.currentStage];
        explodeTimer = timeForExplosion;
        explosionSlider.maxValue = explodeTimer;
    }

    public void Update()
    {
        explodeTimer -= Time.deltaTime;
        if (PopupSpawn.Instance.currentProblem == this)
        {
            PopupSpawn.Instance.explosionSlider.value = explodeTimer;
        }

        explosionSlider.value = timeForExplosion - explodeTimer;
        if (explodeTimer <= 0f)
        {
            Explode();
        }
    }
    public void OnPointerClick(PointerEventData eventData) // ou un Collider2D + EventTrigger si UI/2D
    {   
        //Debug.Log("Problem clicked");
        //1Debug.Log("Question : " + data.questionText);
        PopupSpawn.Instance.UpdatePopup(this);
    }

    public void Resolve(ProblemAnswer chosenAnswer)
    {   
        foreach (var cost in chosenAnswer.costs) {
            ResourceManager.Instance.Modify(cost.type, -cost.amount);
            Debug.Log("Current " + cost.type + ": " + ResourceManager.Instance.Get(cost.type));
        }

        //foreach (var effect in chosenAnswer.effects)
          //  ResourceManager.Instance.Modify(effect.type, effect.amount);

        ProblemSpawner.Instance.NotifyProblemResolved(this);
        Destroy(transform.parent.gameObject); // destroy the problem prefab
    }

    public void Explode()
    {
        ResourceManager.Instance.Modify(data.explosionCost.type, -data.explosionCost.amount);
        ProblemSpawner.Instance.NotifyProblemResolved(this);
        if (PopupSpawn.Instance.currentProblem == this)
        {
            PopupSpawn.Instance.gameObject.SetActive(false);
        }
        Destroy(transform.parent.gameObject); // destroy the problem prefab
    }
}