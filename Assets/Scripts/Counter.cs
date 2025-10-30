using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Counter : MonoBehaviour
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
            CounterText.text = "Count : " + Count + "/10";
            if (Count >= 10)
            {
                SceneManager.LoadScene(1);
            }
   
        }

    }   
}
