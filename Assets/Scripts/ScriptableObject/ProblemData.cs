using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using Newtonsoft.Json;

[CreateAssetMenu(fileName = "ProblemData", menuName = "Game/ProblemData")]
public class ProblemData : ScriptableObject
{
    public string title;
    [TextArea] public string questionText;
    public ResourceCost explosionCost; // ce que ça coûte si on ne résout pas le problème
    public Image image;
    public List<ProblemAnswer> answers;
}

[System.Serializable]
public class ProblemAnswer
{
    public string answerText;
    public List<ResourceCost> costs;      // ce que ça coûte
    public List<ResourceCost> effects;    // ce que ça rapporte (peut être négatif)
}

[System.Serializable]
public class ResourceCost
{
    [JsonProperty("resource")]
    public ResourceType type;
    public float amount;
}