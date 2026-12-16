using UnityEngine;
using FMOD.Studio;
using FMODUnity;

[CreateAssetMenu(fileName = "CharacterAudioGunner", menuName = "Scriptable Objects/CharacterAudioGunner")]
public class CharacterAudioGunner : ScriptableObject
{
    //Grenade sound 
    [Header("Attack range sounds")] 
    [SerializeField]
    public EventReference rangeAttack;
    
    //punch sound
    [Header("Attack melee sounds")] [SerializeField]
    public EventReference meleeAttack;
    
    //gunner gets deafeted sound 
    [Header("Die Sounds")] 
    [SerializeField]
    public EventReference dieEvent;
    
    //gunner takes damage.
    [Header("Hit sounds")] 
    [SerializeField]
    public EventReference hitEvent;
    
    //gunner footsteps sounds 
    [Header("Footsteps sounds")] 
    [SerializeField]
    public EventReference footstepsEvent;
    
    
}

