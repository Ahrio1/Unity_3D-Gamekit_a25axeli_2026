using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class EllenAudio : MonoBehaviour

{
    [SerializeField] private CharacterAudio ellenAudioData; 
    
    private EventInstance meleeInstance;
    private EventInstance jumpInstance;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MeleeAudioPlay(int comboValue, GameObject meleeObj)
    {
        //Initializes the meleeInstance with reference to the MeleeAttack EventReference that is held by ellenAudioData
        meleeInstance = RuntimeManager.CreateInstance(ellenAudioData.meleeAttack);
        
        //attaches the newly created EventInstance to a unique GameObject that is received to the method
        RuntimeManager.AttachInstanceToGameObject(meleeInstance, meleeObj);
        
        //Sets teh FMOD Parameter by reference to this name, and sets it with the unique value from each animation
        meleeInstance.setParameterByName("Player_Melee_Combo", comboValue);
        
        //Starts/playes the EventInstance
        meleeInstance.start();
        
        //Releases all the resources connected to this EventInstance
        meleeInstance.release();
        meleeInstance.clearHandle();
        
    }

    public void FootstepAudioPlay(string tag, GameObject footObj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(ellenAudioData.footstepEvent);
        RuntimeManager.AttachInstanceToGameObject(eventInstance,footObj);
        switch (tag)
        {
            case "Grass":
                eventInstance.setParameterByNameWithLabel("SurfaceType", "Grass");
                break;
            case "Dirt":
                eventInstance.setParameterByNameWithLabel("SurfaceType", "Dirt");
                break;
            default:
                eventInstance.setParameterByNameWithLabel("SurfaceType", "Grass");
                break;
        }
//SurfaceType
        eventInstance.start();
        eventInstance.release();
        eventInstance.clearHandle();

    }

  //  public void JumpAudioPlay( jumpEvent, GameObject jumpObj)
  //  {
        //jumpInstance = RuntimeManager.CreateInstance(ellenAudioData.jumpEvent);
    //    RuntimeManager.PlayOneShot(jumpEvent);
    //}
}
