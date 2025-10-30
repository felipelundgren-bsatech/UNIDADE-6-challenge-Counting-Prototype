using UnityEngine;

public class TargetFase2 : MonoBehaviour
{
    public float limiteDireita = -9.5f;
    public float limiteEsquerda = -13.5f;
    
    private bool estaMovendoParaEsquerda = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Mover();
    }

    void Mover()
    {
        if (estaMovendoParaEsquerda)
        {
            // Move para a esquerda (diminuindo o valor X)
            transform.Translate(Vector3.forward * 2 * Time.deltaTime);

            // Verifica se atingiu o limite da esquerda
            if (transform.position.x <= limiteEsquerda)
            {
                // Garante que o objeto fique exatamente no limite e inverte a direção
                transform.position = new Vector3(limiteEsquerda, transform.position.y, transform.position.z);
                estaMovendoParaEsquerda = false; // Parar ou começar a ir para a direita
            }
        }
        else
        {
            // Se você quiser que o objeto volte (VAI E VEM):

            // Move para a direita (aumentando o valor X)
            transform.Translate(Vector3.back * 2 * Time.deltaTime);

            // Verifica se atingiu o limite da direita
            if (transform.position.x >= limiteDireita)
            {
                // Garante que o objeto fique exatamente no limite e inverte a direção
                transform.position = new Vector3(limiteDireita, transform.position.y, transform.position.z);
                estaMovendoParaEsquerda = true; // Voltar a ir para a esquerda
            }
        }
    }
}
