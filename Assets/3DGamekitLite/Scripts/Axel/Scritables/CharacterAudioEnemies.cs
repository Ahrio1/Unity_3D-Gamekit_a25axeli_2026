using UnityEngine;
using FMOD.Studio;
using FMODUnity;

[CreateAssetMenu(fileName = "CharacterAudioEnemies", menuName = "Scriptable Objects/characterAudioEnemies")]
public class CharacterAudioEnemies : ScriptableObject
{
    [Header("Attack range sounds")] 
    [SerializeField]
    public EventReference rangeAttack;

    [Header("Attack melee sounds")] [SerializeField]
    public EventReference meleeAttack;

    [Header("Die Sounds")] 
    [SerializeField]
    public EventReference dieEvent;

    [Header("Land sounds")] 
    [SerializeField]
    public EventReference landEvent;
}

