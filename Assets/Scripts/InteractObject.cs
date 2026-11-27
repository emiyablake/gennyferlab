using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class InteractObject : MonoBehaviour
{
    public string nomeCenaMinigame;
    private bool jogadorPerto = false;
    private InputAction interactAction;

    void Awake()
    {
        interactAction = InputSystem.actions.FindAction("Player/Interact");
        if (interactAction == null)
        {
            Debug.LogError("Action 'Player/Interact' não encontrada no Input Actions!");
        }
    }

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

    void Update()
    {
        if (jogadorPerto && interactAction != null && interactAction.WasPressedThisFrame())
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
