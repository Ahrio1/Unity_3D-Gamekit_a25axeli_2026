using UnityEngine;
using FMOD.Studio;
using FMODUnity;

[CreateAssetMenu(fileName = "CharacterAudio", menuName = "Scriptable Objects/characterAudio")]
public class CharacterAudio : ScriptableObject
{
    [Header("Footstep sounds")] 
    [SerializeField]
    public EventReference footstepEvent;

    [Header("Attack sounds")] [SerializeField]
    public EventReference meleeAttack;

    [Header("Jump sounds")] 
    [SerializeField]
    public EventReference jumpEvent;

    [Header("Land sounds")] 
    [SerializeField]
    public EventReference landEvent;
}

