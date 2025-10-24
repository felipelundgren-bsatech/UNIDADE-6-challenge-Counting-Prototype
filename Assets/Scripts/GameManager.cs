using System;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public bool gameStarted = false;
    public GameObject contador;
    public GameObject startButton;
    public GameObject tittle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void startGame()
    {
        tittle.SetActive(false);
        contador.SetActive(true);
        startButton.SetActive(false);
        gameStarted = true;
        Debug.Log(gameStarted);
    }
}
