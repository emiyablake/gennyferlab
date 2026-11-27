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
        SceneManager.LoadScene("MainScene");
    }
}
