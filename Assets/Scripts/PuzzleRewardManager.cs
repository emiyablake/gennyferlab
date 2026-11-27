using UnityEngine;

public class PuzzleRewardManager : MonoBehaviour
{
    void Start()
    {
        // Nota: Unity serializa classes [Serializable] como instâncias "vazias",
        // então resultadoPendente pode não ser null — validamos pelo puzzleId.
        if (GameManager.resultadoPendente == null
            || string.IsNullOrEmpty(GameManager.resultadoPendente.puzzleId))
        {
            Debug.Log("[Reward] Nenhum resultado de puzzle pendente.");
            return;
        }

        PuzzleResult resultado = GameManager.resultadoPendente;

        // Puzzle já recompensado antes: não duplicar item
        if (GameManager.puzzlesConcluidos.Contains(resultado.puzzleId))
        {
            Debug.Log($"[Reward] Puzzle '{resultado.puzzleId}' já foi recompensado antes — sem duplicar item.");
            GameManager.resultadoPendente = null;
            return;
        }

        if (InventoryController.instance != null && InventoryController.instance.AddItem(resultado.rewardItemID))
        {
            GameManager.puzzlesConcluidos.Add(resultado.puzzleId);
            GameManager.resultadoPendente = null;

            // Autosave logo após coletar a recompensa
            Object.FindFirstObjectByType<SaveController>()?.SaveGame();
            Debug.Log($"[Reward] Recompensa do puzzle '{resultado.puzzleId}' coletada e jogo salvo!");
        }
        else
        {
            Debug.LogWarning("[Reward] Inventário cheio ou indisponível — a recompensa permanece pendente.");
        }
    }
}
