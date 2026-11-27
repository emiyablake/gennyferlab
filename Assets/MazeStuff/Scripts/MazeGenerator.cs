using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject wallPrefab;
    public GameObject goalPrefab;
    public GameObject playerPrefab;
    public int width = 9;
    public int height = 5;
    public float cellSize = 1f;
    public float margin = 0.2f;
    private bool[,] maze;
    
    void Start()
    {
        GenerateMaze();
        RenderMaze();
    }

    void GenerateMaze()
    {
        maze = new bool[width, height];

        // Inicializar tudo como parede
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                maze[x, y] = true;
            }
        }

        // Iniciar a geração a partir da célula [1,1]
        CarvePath(1, 1);

        // Definir início e fim
        maze[1, 1] = false;
        maze[width - 2, height - 2] = false;
    
    }

    void CarvePath(int x, int y)
    {
        // Direções: cima, baixo, esquerda, direita
        int[] dx = { 0, 0, -1, 1 };
        int[] dy = { -1, 1, 0, 0 };

        // Embaralhar direções
        System.Random rand = new System.Random();
        int[] dirs = { 0, 1, 2, 3 };
        for (int i = 0; i < dirs.Length; i++)
        {
            int swapIdx = rand.Next(i, dirs.Length);
            int temp = dirs[i];
            dirs[i] = dirs[swapIdx];
            dirs[swapIdx] = temp;
        }

        // Tentar escavar em cada direção
        foreach (int i in dirs)
        {
            int nx = x + dx[i] * 2;
            int ny = y + dy[i] * 2;

            if (nx > 0 && ny > 0 && nx < width - 1 && ny < height - 1 && maze[nx, ny])
            {
                maze[nx, ny] = false;
                maze[x + dx[i], y + dy[i]] = false; // escavar caminho intermediário
                CarvePath(nx, ny);
            }
        }
    }

    void RenderMaze()
    {
        Vector2 offset = new Vector2(
            -(width * cellSize) / 2f + cellSize / 2f,
            -(height * cellSize) / 2f + cellSize / 2f
        );

        offset += new Vector2(margin, margin);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2 position = new Vector2(x * cellSize, y * cellSize) + offset;
                if (maze[x, y])
                {
                    Instantiate(wallPrefab, position, Quaternion.identity, transform);
                }
            }
        }

        // Instanciar goal e player
        Vector2 playerPos = new Vector2(1 * cellSize, 1 * cellSize) + offset;
        Vector2 goalPos = new Vector2((width - 2) * cellSize, (height - 2) * cellSize) + offset;

        Instantiate(goalPrefab, goalPos, Quaternion.identity);
        Instantiate(playerPrefab, playerPos, Quaternion.identity);
    }

    // Update is called once per frame
        void Update()
    {
        
    }
}
