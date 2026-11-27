using UnityEngine;
using UnityEngine.SceneManagement;

public class QuitMainMenu : MonoBehaviour
{
    public void QuitToMainMenu()
    {
        GameObject menuExistente = GameObject.Find("Menu");
        if (menuExistente != null)
        {
            menuExistente.SetActive(false);
        }
        SceneManager.LoadScene("MainMenu");
    }
}
