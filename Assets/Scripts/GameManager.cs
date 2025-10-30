using System;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public bool gameStarted = false;
    public GameObject contador;
    public GameObject startButton;
    public GameObject tittle;
    public GameObject icon;
    public Slider powerSlider;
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
        icon.SetActive(false);
        if(tittle != null) tittle.SetActive(false);
        if(contador != null) contador.SetActive(true);
        if(powerSlider != null) powerSlider.gameObject.SetActive(true);
        if(startButton != null) startButton.SetActive(false);
        gameStarted = true;
        Debug.Log(gameStarted);
    }
}
