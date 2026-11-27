using UnityEngine;
using UnityEngine.SceneManagement;

public class PuzzleController : MonoBehaviour
{
    public GameObject itemCardUI;

    [Header("Recompensa")]
    public string puzzleId = "PuzzleMaze";
    public int rewardItemID = 1;

    private bool resultadoRegistrado = false;

    void Start()
    {
        itemCardUI.SetActive(false);
    }

    void Update()
    {
        if (MazeGen.completPuzzle)
        {
            if (!resultadoRegistrado)
            {
                // Registra o resultado para a MainScene aplicar a recompensa.
                // Sempre registra (mesmo rejogando) — o PuzzleRewardManager
                // decide se dá item novo ou só atualiza métricas futuras.
                GameManager.resultadoPendente = new PuzzleResult
                {
                    puzzleId = puzzleId,
                    rewardItemID = rewardItemID
                };
                resultadoRegistrado = true;
            }

            itemCardUI.SetActive(true);
        }
    }

    public void BackMainScene()
    {
        // Volta para a cena que originou o minigame (fallback: MainScene)
        string cenaDestino = "MainScene";
        if (!string.IsNullOrEmpty(GameManager.nomeCenaAnterior))
        {
            cenaDestino = GameManager.nomeCenaAnterior;
        }
        SceneManager.LoadScene(cenaDestino);
    }
}
