using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "EventData", menuName = "Game/RandomEventData")]
public class RandomEventData : ScriptableObject
{
    [TextArea] public string questionText;
    public List<ResourceCost> yesEffects; // bonus/malus si "oui"
    // "non" = rien ne se passe, pas besoin de champ
}