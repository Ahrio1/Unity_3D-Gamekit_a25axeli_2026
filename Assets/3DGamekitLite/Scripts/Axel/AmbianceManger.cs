using System;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;
using UnityEngine.ProBuilder.MeshOperations;

public enum AmbianceType
{
    None, Jungle, Cave
}
public class AmbianceManger : MonoBehaviour
{
    public static AmbianceManger Instance { get; private set; }
    
    //[SerializeField] private AmbianceType currentAmbianceType = AmbianceType.None;
    [SerializeField] private StudioEventEmitter windEmitter, jungleEmitter, caveEmitter;
    [SerializeField]private StudioEventEmitter currentEmitter;

    private GameObject playerObject;

    private void Awake()
    {
        //Singleton pattern setup, makes sure that there are only one instance of this class
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
        DontDestroyOnLoad(this);
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //playerObject = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = GameObject.FindWithTag("Player").transform.position;
    }

    public void GetEmitter(AmbianceType ambianceType)
    {

        switch (ambianceType)
        {
            case AmbianceType.None:
                break;
            case AmbianceType.Jungle:
                currentEmitter = jungleEmitter;
                break;
            case AmbianceType.Cave:
                currentEmitter = caveEmitter;
                break;
            
        }
    }

    public void PlayAmbaince(AmbianceType ambType)
    {
        
        GetEmitter(ambType);
        
        if (ambType == AmbianceType.Jungle)
        {
            currentEmitter.Play();

        }
        else
        {
            currentEmitter.Stop();
        }
        //currentEmitter.Play();
        //currentAmbianceType = ambType; 
        //Debug.Log(message: "Current ambiance type: " + ambType);

        
    }
}
