using UnityEngine;
using System.Collections.Generic;
using TMPro;


public class ProblemSpawner : MonoBehaviour
{
    public static ProblemSpawner Instance { get; private set; }

    [SerializeField] private GameObject problemPrefab;

    [SerializeField] private float stageInterval = 60f;
    [SerializeField] private TMP_Text StageText;
    [SerializeField] private int startingStage = 0;
    public int currentStage = 0;
    [SerializeField] private int maxActiveProblems = 8;
    [SerializeField] public List<float> spawnIntervals = new List<float> { 15f, 12f, 10f, 8f, 6f };
    [SerializeField] public List<float> doubleEventChances = new List<float> { 0f, 0f, 0.05f, 0.1f, 0.25f };
    [SerializeField] public List<float> explosionTimers = new List<float> { 10f, 8f, 7f, 6f, 5f };
    private Transform problemParent;

    private List<Problem> activeProblems = new();
    private float problemTimer;
    private float stageTimer;

    private void Awake() { 
        Instance = this; 
        problemParent = this.transform;
        currentStage = startingStage;
    }

    private void Update()
    {
        if (GameManager.Instance.IsGameOver) return;
        stageTimer += Time.deltaTime;
        problemTimer += Time.deltaTime;
        if (problemTimer >= spawnIntervals[currentStage] && activeProblems.Count < maxActiveProblems)
        {
            problemTimer = 0f;
            SpawnProblem();
            var doubleEventRoll = UnityEngine.Random.Range(0f, 1f);
            if (doubleEventRoll < doubleEventChances[currentStage])
            {
                SpawnProblem();
            }
        }

        if (stageTimer >= stageInterval && currentStage < spawnIntervals.Count - 1)
        {
            stageTimer = 0f;
            currentStage++;
            StageText.text = "Stage " + (currentStage + 1)+":";
        }
    }

    public void SpawnProblem()
    {
        var zone = ZoneManager.Instance.GetRandomZone();
        var pos = zone.GetRandomPoint();
        var data = zone.problemPool[UnityEngine.Random.Range(0, zone.problemPool.Count)];

        var go = Instantiate(problemPrefab, pos, Quaternion.identity, problemParent);
        var problem = go.transform.GetChild(1).gameObject.GetComponent<Problem>();
        problem.data = data;
        activeProblems.Add(problem);
    }

    public void NotifyProblemResolved(Problem p) => activeProblems.Remove(p);
}