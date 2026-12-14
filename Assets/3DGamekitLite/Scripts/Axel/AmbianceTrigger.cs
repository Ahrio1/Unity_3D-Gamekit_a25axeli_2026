using System;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class AmbianceTrigger : MonoBehaviour
{
    [SerializeField] private AmbianceType enterAmbiance;
    
    private AmbianceManger ambManger;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ambManger = AmbianceManger.Instance;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            AmbianceManger.Instance.PlayAmbaince(enterAmbiance);
            
        }
    }
}
