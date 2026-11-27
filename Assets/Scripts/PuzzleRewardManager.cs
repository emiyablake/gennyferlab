using UnityEngine;
using UnityEngine.SceneManagement;
public class PuzzleRewardManager : MonoBehaviour
{
    public InventoryController inventoryController;
    public ItemDictionary itemDictionary;
    public int rewardItemID;

    void Start()
    {
        if (MazeGen.completPuzzle)
        {
            inventoryController = InventoryController.instance;
            if (inventoryController != null)
            {
                CollectReward();
                MazeGen.completPuzzle = false;
            }
            else
            {
                Debug.LogError("InventoryController.instance é nulo!");
            }
        }
    }

    //Collect Reward 
    public void CollectReward()
    {
        //Search for the first empty slot
        foreach (Transform slotTransform in inventoryController.inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot.currentItem == null)
            {
                GameObject itemPrefab = itemDictionary.GetItemPrefabs(rewardItemID);
                if (itemPrefab != null)
                {
                    GameObject newItem = Instantiate(itemPrefab, slot.transform);
                    newItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                    slot.currentItem = newItem;

                    Debug.LogWarning("Item coletado com sucesso e adicionado ao inventario com sucesso!");
                }
                else
                {
                    Debug.LogWarning("Item não encontrado no dicionario!");
                }
                break;
            }
        }
    }
}
