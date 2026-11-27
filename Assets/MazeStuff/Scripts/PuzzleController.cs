using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PuzzleController : MonoBehaviour
{
    
    public GameObject itemCardUI;
    //public Button collectItem;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        itemCardUI.SetActive(false);
        //collectItem.onClick.AddListener(ColetarItem);
    }

    // Update is called once per frame
    void Update()
    {
        if (MazeGen.completPuzzle)
        {
            itemCardUI.SetActive(true);
        }
    }

    public void BackMainScene()
    {
        // Volta para a cena que originou o minigame (fallback: MainScene)
        string cenaDestino = "MainScene";
        if (GameManager.Instance != null && !string.IsNullOrEmpty(GameManager.Instance.nomeCenaAnterior))
        {
            cenaDestino = GameManager.Instance.nomeCenaAnterior;
        }
        SceneManager.LoadScene(cenaDestino);
    }
}
