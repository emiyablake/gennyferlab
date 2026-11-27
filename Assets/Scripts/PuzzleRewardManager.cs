using UnityEngine;

public class PuzzleRewardManager : MonoBehaviour
{
    void Start()
    {
        if (GameManager.Instance == null || GameManager.Instance.resultadoPendente == null)
            return;

        PuzzleResult resultado = GameManager.Instance.resultadoPendente;

        // Puzzle já recompensado antes: não duplicar item
        if (GameManager.Instance.puzzlesConcluidos.Contains(resultado.puzzleId))
        {
            GameManager.Instance.resultadoPendente = null;
            return;
        }

        if (InventoryController.instance != null && InventoryController.instance.AddItem(resultado.rewardItemID))
        {
            GameManager.Instance.puzzlesConcluidos.Add(resultado.puzzleId);
            GameManager.Instance.resultadoPendente = null;

            // Autosave logo após coletar a recompensa
            Object.FindFirstObjectByType<SaveController>()?.SaveGame();
            Debug.Log($"Recompensa do puzzle '{resultado.puzzleId}' coletada e jogo salvo!");
        }
        else
        {
            Debug.LogWarning("Inventário cheio ou indisponível — a recompensa permanece pendente.");
        }
    }
}
