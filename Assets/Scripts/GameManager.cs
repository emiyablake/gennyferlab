using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public string nomeCenaAnterior;
    public string minigameAtual;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject); // Evita duplicação
        }
    }
}
