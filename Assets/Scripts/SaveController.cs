using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveController : MonoBehaviour
{
    private string saveLocation;

    void Awake()
    {
        // Inicializa no Awake: garante que saveLocation existe antes de
        // qualquer Start() de outros scripts (ex: autosave do PuzzleRewardManager)
        saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json");
    }

    void Start()
    {
        LoadGame();
    }

    public void SaveGame()
    {
        SaveData saveData = new SaveData
        {
            playerPosition = GameObject.FindGameObjectWithTag("Player").transform.position,
            inventorySaveData = GameManager.Instance.inventoryData,
            puzzlesConcluidos = GameManager.Instance.puzzlesConcluidos
        };

        File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData));
        Debug.Log("Jogo salvo em: " + saveLocation);
    }

    public void LoadGame()
    {
        if (File.Exists(saveLocation))
        {
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));

            GameObject.FindGameObjectWithTag("Player").transform.position = saveData.playerPosition;

            // Sanitiza: ignora entradas inválidas de saves antigos (itemID 0)
            GameManager.Instance.inventoryData = (saveData.inventorySaveData ?? new List<InventorySaveData>())
                .FindAll(d => d.itemID > 0);
            GameManager.Instance.puzzlesConcluidos = saveData.puzzlesConcluidos ?? new List<string>();

            Debug.Log($"[Save] Jogo carregado: {GameManager.Instance.inventoryData.Count} itens, posição {saveData.playerPosition}.");

            InventoryController.instance?.RefreshUI();
        }
        else
        {
            SaveGame();
        }
    }
}
