using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CounterFase2 : MonoBehaviour
{
    
    public Text CounterText;

    public int Count = 0;

    private void Start()
    {
        Count = 0;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Ball")
        {
            Count += 1;
            CounterText.text = "Count : " + Count + "/5";
            
   
        }

    }   
}
