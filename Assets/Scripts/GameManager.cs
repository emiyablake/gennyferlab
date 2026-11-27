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

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public string nomeCenaAnterior;
    public string minigameAtual;

    [Header("Estado global do jogo")]
    public List<InventorySaveData> inventoryData = new List<InventorySaveData>();
    public List<string> puzzlesConcluidos = new List<string>();
    public PuzzleResult resultadoPendente;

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
