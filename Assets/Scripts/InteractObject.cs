using UnityEngine;
using UnityEngine.SceneManagement;

public class InteractObject : MonoBehaviour
{
    public string nomeCenaMinigame; 
    private bool jogadorPerto = false;

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Player"))
        {
            jogadorPerto = true;
        }
    }

    void OnTriggerExit2D(Collider2D outro)
    {
        if (outro.CompareTag("Player"))
        {
            jogadorPerto = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (jogadorPerto && Input.GetKeyDown(KeyCode.E))
        {
            // Salva o nome da cena atual
            GameManager.Instance.nomeCenaAnterior = SceneManager.GetActiveScene().name;

            // Salva qual minigame está sendo iniciado (opcional)
            GameManager.Instance.minigameAtual = nomeCenaMinigame;

            // Vai para o minigame
            SceneManager.LoadScene(nomeCenaMinigame);
        }
    }
    
}
