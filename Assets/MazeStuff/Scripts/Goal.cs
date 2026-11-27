using UnityEngine;

public class Goal : MonoBehaviour
{
    public MazeGen mazeGen;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Você venceu!");

            MazeGen.Instance.RegenerateMaze();
        }
    }
}
