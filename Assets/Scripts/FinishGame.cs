using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishGame : MonoBehaviour
{
    public CounterFase2 counterScript;
    public GameObject mensagemGameOver;
    public GameObject butaoVoltar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GameOver();
    }
    void GameOver()
    {
        if (counterScript.Count >= 5)
        {
            mensagemGameOver.SetActive(true);
            butaoVoltar.SetActive(true);
        }
        
    }

    public void VoltarAoMenu()
    {
        SceneManager.LoadScene(0);
    }
    
}
