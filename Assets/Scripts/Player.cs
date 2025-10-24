using UnityEngine;
using System.Collections;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject ballPrefab;
    private float tempoSegurandoTecla = 0f;
    private float tempoInicioPress = 0f;
    private bool estaPressionado = false;
    public GameManager gameManagerScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManagerScript = FindObjectOfType<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (gameManagerScript.gameStarted)
        {
            if (Input.GetKeyDown("space"))
            {
                tempoInicioPress = Time.time;
                estaPressionado = true;
            }

            if (Input.GetKey("space"))
            {
                tempoSegurandoTecla = Time.time - tempoInicioPress;
            }

            if (Input.GetKeyUp("space"))
            {


                estaPressionado = false;
                Shoot(tempoSegurandoTecla);

                
            }
        }
        

        
    }
    void Shoot(float forca)
    {
        GameObject novaBolaObj = Instantiate(ballPrefab, transform.position, transform.rotation);
        Rigidbody novaBolaRB = novaBolaObj.GetComponent<Rigidbody>();
        novaBolaRB.AddForce(transform.forward * (forca*10), ForceMode.Impulse);
        StartCoroutine(EsperarEDestruir(novaBolaObj.gameObject));
    }
    
    IEnumerator EsperarEDestruir(GameObject objetoParaDestruir)
    {
        yield return new WaitForSeconds(4);
        Destroy(objetoParaDestruir);
    }
}
