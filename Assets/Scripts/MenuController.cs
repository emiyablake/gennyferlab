using UnityEngine;
using UnityEngine.InputSystem;

public class MenuController : MonoBehaviour
{
    public static MenuController instance;
    public GameObject menuCanvas;
    private InputAction toggleMenuAction;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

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
