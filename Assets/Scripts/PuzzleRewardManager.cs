using UnityEngine;

public class PuzzleRewardManager : MonoBehaviour
{
    void Start()
    {
        // Nota: Unity serializa classes [Serializable] como instâncias "vazias",
        // então resultadoPendente pode não ser null — validamos pelo puzzleId.
        if (GameManager.Instance == null
            || GameManager.Instance.resultadoPendente == null
            || string.IsNullOrEmpty(GameManager.Instance.resultadoPendente.puzzleId))
        {
            Debug.Log("[Reward] Nenhum resultado de puzzle pendente.");
            return;
        }

        PuzzleResult resultado = GameManager.Instance.resultadoPendente;

        // Puzzle já recompensado antes: não duplicar item
        if (GameManager.Instance.puzzlesConcluidos.Contains(resultado.puzzleId))
        {
            Debug.Log($"[Reward] Puzzle '{resultado.puzzleId}' já foi recompensado antes — sem duplicar item.");
            GameManager.Instance.resultadoPendente = null;
            return;
        }

        if (InventoryController.instance != null && InventoryController.instance.AddItem(resultado.rewardItemID))
        {
            GameManager.Instance.puzzlesConcluidos.Add(resultado.puzzleId);
            GameManager.Instance.resultadoPendente = null;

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
