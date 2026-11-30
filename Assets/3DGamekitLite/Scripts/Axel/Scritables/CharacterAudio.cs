using UnityEngine;
using FMOD.Studio;
using FMODUnity;

[CreateAssetMenu(fileName = "CharacterAudio", menuName = "Scriptable Objects/characterAudio")]
public class CharacterAudio : ScriptableObject
{
    [Header("Footstep sounds")] 
    [SerializeField]
    private EventReference footstepEvent;

    [Header("Attack sounds")] [SerializeField]
    private EventReference meleeAttack;

    [Header("Jump sounds")] 
    [SerializeField]
    private EventReference jumpEvent;

    [Header("Land sounds")] 
    [SerializeField]
    private EventReference landEvent;
}

