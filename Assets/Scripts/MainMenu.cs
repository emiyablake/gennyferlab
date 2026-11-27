using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Opcional: botão de Continuar (fica desabilitado sem save)")]
    public Button continueButton;

    void Start()
    {
        if (continueButton != null)
        {
            continueButton.interactable = SaveController.HasSave();
        }
    }

    // Continuar: carrega a MainScene com o save existente
    public void PlayGame()
    {
        SceneManager.LoadSceneAsync(1);
    }

    // Novo Jogo: zera o progresso e começa do zero
    public void NewGame()
    {
        GameManager.ResetState();
        SaveController.DeleteSave();
        SceneManager.LoadSceneAsync(1);
    }
}
