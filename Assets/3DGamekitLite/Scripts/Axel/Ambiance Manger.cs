using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class AmbianceManger : MonoBehaviour
{
    public static AmbianceManger Instance { get; private set; }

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
}
