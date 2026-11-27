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

    // Slots criados por este controller — evita GetChild(), que pode
    // capturar slots antigos aguardando o Destroy() no fim do frame
    private readonly List<Slot> uiSlots = new List<Slot>();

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

        // Garante que a página se redesenha sempre que for aberta,
        // sem precisar editar a cena
        if (inventoryPanel != null && inventoryPanel.GetComponent<InventoryPageRefresher>() == null)
        {
            inventoryPanel.AddComponent<InventoryPageRefresher>();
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
        uiSlots.Clear();

        // Layout manual: o Slot.prefab tem sizeDelta 0x0, então definimos
        // tamanho e posição aqui (uma linha horizontal de slots de 64x64)
        for (int i = 0; i < slotCount; i++)
        {
            GameObject slotGO = Instantiate(slotPrefab, inventoryPanel.transform);
            RectTransform rt = slotGO.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(64f, 64f);
            rt.anchoredPosition = new Vector2((i - (slotCount - 1) / 2f) * 80f, 0f);
            uiSlots.Add(slotGO.GetComponent<Slot>());
        }

        if (itemDictionary == null)
        {
            Debug.LogWarning("RefreshUI sem ItemDictionary — itens não renderizados.");
            return;
        }

        foreach (InventorySaveData data in Data)
        {
            if (data.slotIndex < 0 || data.slotIndex >= uiSlots.Count) continue;

            Slot slot = uiSlots[data.slotIndex];
            GameObject itemPrefab = itemDictionary.GetItemPrefabs(data.itemID);
            if (itemPrefab != null)
            {
                GameObject item = Instantiate(itemPrefab, slot.transform);
                // Estica o item para preencher o slot
                RectTransform irt = item.GetComponent<RectTransform>();
                irt.anchorMin = Vector2.zero;
                irt.anchorMax = Vector2.one;
                irt.offsetMin = new Vector2(6f, 6f);
                irt.offsetMax = new Vector2(-6f, -6f);
                slot.currentItem = item;
            }
        }

        Debug.Log($"Inventário atualizado: {uiSlots.Count} slots, {Data.Count} itens.");
    }
}
