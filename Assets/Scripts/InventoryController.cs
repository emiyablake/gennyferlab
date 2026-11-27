using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InventoryController : MonoBehaviour
{
    public static InventoryController instance;
    private ItemDictionary itemDictionary;
    public GameObject inventoryPanel;
    public GameObject slotPrefab;
    public int slotCount;
    public GameObject[] itemPrefabs;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   
        
        itemDictionary = Object.FindFirstObjectByType<ItemDictionary>();

        if (itemDictionary == null)
        {
            itemDictionary = Object.FindFirstObjectByType<ItemDictionary>();
            if (itemDictionary == null)
            {
            Debug.LogError("IemDictionary não encontrado em cena!");
            }  
        }    

    }

    void Awake()
    {
        Debug.Log("InventoryController inicializado em cena: " + SceneManager.GetActiveScene().name);
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Debug.Log("Destruindo clone do InventoryController.");
            Destroy(gameObject);
        }
    }

    public List<InventorySaveData> GetIventoryItems()
    {
        List<InventorySaveData> invData = new List<InventorySaveData>();
        
        foreach (Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>();
                invData.Add(new InventorySaveData { itemID = item.ID,
                slotIndex = slotTransform.GetSiblingIndex() });

            }
        }
        return invData;
    }

    public void SetInventoryItems(List<InventorySaveData> inventorySaveData)
    {
        //Clear inventory panel - avoid duplicates
        foreach (Transform child in inventoryPanel.transform)
        {
            Destroy(child.gameObject);
        }

        //Create new slots
        for (int i = 0; i < slotCount; i++)
        {
            Instantiate(slotPrefab, inventoryPanel.transform);
        }

        //Populate slots with saved items
        foreach (InventorySaveData data in inventorySaveData)
        {
            if (data.slotIndex < slotCount)
            {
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
}
