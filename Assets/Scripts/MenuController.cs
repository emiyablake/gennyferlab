using UnityEngine;
using UnityEngine.InputSystem;

public class MenuController : MonoBehaviour
{
    public static MenuController instance;
    public GameObject menuCanvas;
    private InputAction toggleMenuAction;

    void Awake()
    {
        // Singleton por cena: sem DontDestroyOnLoad, pois menuCanvas é um objeto da cena
        instance = this;

        toggleMenuAction = InputSystem.actions.FindAction("Player/ToggleMenu");
        if (toggleMenuAction == null)
        {
            Debug.LogError("Action 'Player/ToggleMenu' não encontrada no Input Actions!");
        }
    }

    void Start()
    {
        menuCanvas.SetActive(false);
    }

    void Update()
    {
        if (toggleMenuAction != null && toggleMenuAction.WasPressedThisFrame())
        {
            menuCanvas.SetActive(!menuCanvas.activeSelf);
        }
    }
}
