using UnityEngine;
using System.Collections.Generic;

public class ItemDictionary : MonoBehaviour
{
    [Tooltip("Cada prefab de item deve ter um ID único e estável no componente Item. Nunca reutilize ou mude um ID já publicado em saves.")]
    public List<Item> itemPrefabs;
    private static Dictionary<int, GameObject> itemDictionary;

    private void Awake()
    {
        itemDictionary = new Dictionary<int, GameObject>();

        foreach (Item item in itemPrefabs)
        {
            if (item == null) continue;

            if (item.ID <= 0)
            {
                Debug.LogError($"Item '{item.name}' está sem ID! Defina um ID único no prefab.");
                continue;
            }

            if (itemDictionary.ContainsKey(item.ID))
            {
                Debug.LogError($"ID {item.ID} duplicado entre '{item.name}' e '{itemDictionary[item.ID].name}'!");
                continue;
            }

            itemDictionary[item.ID] = item.gameObject;
        }

        DontDestroyOnLoad(gameObject);
    }

    public GameObject GetItemPrefabs(int itemID)
    {
        itemDictionary.TryGetValue(itemID, out GameObject prefab);
        if (prefab == null)
        {
            Debug.LogWarning($"Item with ID {itemID} not found in dictionary");
        }
        return prefab;
    }
}
