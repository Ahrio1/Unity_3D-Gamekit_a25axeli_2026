using System;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public enum AmbianceType
{
    None, Jungle, Cave
}
public class AmbianceManger : MonoBehaviour
{
    public static AmbianceManger Instance { get; private set; }
    
    public AmbianceType currentAmbianceType = AmbianceType.None;

    private void Awake()
    {
        //Singleton pattern setup, makes sure that there are only one instance of this class
        if (Instance == null && Instance != this)
        {
            Destroy(obj: this);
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
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayAmbaince(AmbianceType ambType)
    {
        currentAmbianceType = ambType;
        Debug.Log(message: "Current ambiance type: " + ambType);
    }
}
