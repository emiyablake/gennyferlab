using System.Collections.Generic;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
    public static InventoryController instance;

    [Header("Referências de UI (desta cena)")]
    public GameObject inventoryPanel;
    public GameObject slotPrefab;
    public int slotCount;

    private ItemDictionary itemDictionary;

    // Os dados do inventário vivem no GameManager (estado persistente).
    // Este controller é apenas a visualização em UI, reconstruída a cada cena.
    private List<InventorySaveData> Data => GameManager.Instance.inventoryData;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        itemDictionary = Object.FindFirstObjectByType<ItemDictionary>();
        if (itemDictionary == null)
        {
            Debug.LogError("ItemDictionary não encontrado em cena!");
        }

        RefreshUI();
    }

    public List<InventorySaveData> GetInventoryItems()
    {
        return Data;
    }

    public void SetInventoryItems(List<InventorySaveData> inventorySaveData)
    {
        GameManager.Instance.inventoryData = inventorySaveData ?? new List<InventorySaveData>();
        RefreshUI();
    }

    // Adiciona um item no primeiro slot livre. Retorna false se o inventário estiver cheio.
    public bool AddItem(int itemID)
    {
        if (itemID <= 0)
        {
            Debug.LogError($"AddItem chamado com itemID inválido ({itemID}). Verifique o rewardItemID no Inspector do puzzle.");
            return false;
        }

        int freeSlot = FindFreeSlot();
        if (freeSlot < 0)
        {
            Debug.LogWarning("Inventário cheio! Item não coletado.");
            return false;
        }

        Data.Add(new InventorySaveData { itemID = itemID, slotIndex = freeSlot });
        RefreshUI();
        return true;
    }

    private int FindFreeSlot()
    {
        for (int i = 0; i < slotCount; i++)
        {
            bool ocupado = false;
            foreach (InventorySaveData d in Data)
            {
                if (d.slotIndex == i)
                {
                    ocupado = true;
                    break;
                }
            }
            if (!ocupado) return i;
        }
        return -1;
    }

    // Reconstrói os slots da UI a partir dos dados atuais
    public void RefreshUI()
    {
        foreach (Transform child in inventoryPanel.transform)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < slotCount; i++)
        {
            Instantiate(slotPrefab, inventoryPanel.transform);
        }

        if (itemDictionary == null) return;

        foreach (InventorySaveData data in Data)
        {
            if (data.slotIndex < 0 || data.slotIndex >= slotCount) continue;

            Slot slot = inventoryPanel.transform.GetChild(data.slotIndex).GetComponent<Slot>();
            GameObject itemPrefab = itemDictionary.GetItemPrefabs(data.itemID);
            if (itemPrefab != null)
            {
                GameObject item = Instantiate(itemPrefab, slot.transform);
                item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                slot.currentItem = item;
            }
        }
    }
}
