using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PuzzleResult
{
    public string puzzleId;
    public int rewardItemID;
    public float tempoSegundos;  // reservado: sistema de qualidade (futuro)
    public float precisao;       // reservado: sistema de qualidade (futuro)
}

// Estado global do jogo em campos ESTÁTICOS: sobrevivem à troca de cenas
// sem DontDestroyOnLoad. (O DDOL arrastava o GameController inteiro — junto
// com InventoryController e SaveController — criando referências mortas
// para objetos da cena descarregada.)
public class GameManager : MonoBehaviour
{
    public static string nomeCenaAnterior;
    public static string minigameAtual;

    public static List<InventorySaveData> inventoryData = new List<InventorySaveData>();
    public static List<string> puzzlesConcluidos = new List<string>();
    public static PuzzleResult resultadoPendente;

    // Zera todo o progresso em memória (usado ao iniciar um Novo Jogo)
    public static void ResetState()
    {
        nomeCenaAnterior = null;
        minigameAtual = null;
        inventoryData = new List<InventorySaveData>();
        puzzlesConcluidos = new List<string>();
        resultadoPendente = null;
    }
}
