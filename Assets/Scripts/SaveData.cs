using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public Vector3 playerPosition; //Player position by coordenates
    public string mapBoundary;  //The boundary of the map
    public List<InventorySaveData> inventorySaveData; //The inventory
    public List<string> puzzlesConcluidos; //Puzzles já recompensados (evita duplicar itens)
}
