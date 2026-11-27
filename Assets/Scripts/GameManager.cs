using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public string nomeCenaAnterior;
    public string minigameAtual;
   // public List<string> itensColetados = new List<string>();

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
/*
    public void AdicionarItem(string item)
    {
        if (!itensColetados.Contains(item))
        {
            itensColetados.Add(item);
        }
    }

    public bool TemItem(string item)
    {
        return itensColetados.Contains(item);
    }
*/
}
