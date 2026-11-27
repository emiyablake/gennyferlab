using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public class MazeGen : MonoBehaviour
{

    public static MazeGen Instance;

    public GameObject vWallPrefab;
    public GameObject hWallPrefab;
    public GameObject goalPrefab;
    public GameObject playerPrefab;
    public int width = 9;
    public int height = 5;
    public float cellSize = 1f;
    public float margin = 0.2f;
    public float holeProbability = 0.1f;
    public int difficultyLevel = 0;
    public int regenerateCount = 0;
    public int maxRegenerations = 8;
    public static bool completPuzzle = false;

    private Transform levelParent;
    private Cell[,] cells;
    private Vector2Int goalPosition;
    

    private class Cell
    {
        public bool visited = false;
        public bool up = true;
        public bool bottom = true;
        public bool left = true;
        public bool right = true;
    }

    private void Awake()
    {
        // Verifica se já existe uma instância
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject); // Evita duplicatas
        }
    }

    public void RegenerateMaze()
    {
        if (regenerateCount >= maxRegenerations)
        {
            Debug.Log("Máximo de gerações atingido!");
            completPuzzle = true;
            return;

        }

        regenerateCount++;
        difficultyLevel++;

        // Aumenta conforme a dificuldade
        width = 7 + difficultyLevel * 1;
        height = 3 + difficultyLevel * 1;

        holeProbability = Mathf.Clamp(holeProbability - 0.01f * difficultyLevel, 0f, 0.3f);

        if (levelParent != null) Destroy(levelParent.gameObject);
        levelParent = new GameObject("Level").transform;
        levelParent.parent = transform;

        GenerateMaze();
        RenderMaze();
    }

    void Start()
    {
        if (levelParent != null) Destroy(levelParent.gameObject);
        levelParent = new GameObject("Level").transform;
        levelParent.parent = transform;

        GenerateMaze();
        RenderMaze();
    }

    void GenerateMaze()
    {
        cells = new Cell[width, height];
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                cells[x, y] = new Cell();

        DFS(0, 0);

        goalPosition = FindFurthestOpenCell(0, 0);
    }

    void DFS(int x, int y)
    {
        cells[x, y].visited = true;

        var directions = new List<(int dx, int dy, string dir)>
        {
            (0, 1, "up"),
            (0, -1, "bottom"),
            (-1, 0, "left"),
            (1, 0, "right")
        }.OrderBy(_ => Random.value).ToList();

        foreach (var (dx, dy, dir) in directions)
        {
            int nx = x + dx;
            int ny = y + dy;

            if (nx >= 0 && nx < width && ny >= 0 && ny < height && !cells[nx, ny].visited)
            {
                // Remove paredes entre as células
                switch (dir)
                {
                    case "up":
                        cells[x, y].up = false;
                        cells[nx, ny].bottom = false;
                        break;
                    case "bottom":
                        cells[x, y].bottom = false;
                        cells[nx, ny].up = false;
                        break;
                    case "left":
                        cells[x, y].left = false;
                        cells[nx, ny].right = false;
                        break;
                    case "right":
                        cells[x, y].right = false;
                        cells[nx, ny].left = false;
                        break;
                }
                DFS(nx, ny);
            }
            
        }
    }

    Vector2Int FindFurthestOpenCell(int startX, int startY)
    {
        bool[,] visited = new bool[width, height];
        Queue<(int x, int y, int dist)> queue = new Queue<(int, int, int)>();
        queue.Enqueue((startX, startY, 0));

        int maxDist = -1;
        Vector2Int furthest = new Vector2Int(startX, startY);

        while (queue.Count > 0)
        {
            var (x, y, dist) = queue.Dequeue();
            if (visited[x, y]) continue;
            visited[x, y] = true;

            if (dist > maxDist)
            {
                maxDist = dist;
                furthest = new Vector2Int(x, y);
            }

            var neighbors = new (int nx, int ny, string dir)[]
            {
                (x, y + 1, "up"),
                (x, y - 1, "bottom"),
                (x - 1, y, "left"),
                (x + 1, y, "right")
            };

            foreach (var (nx, ny, dir) in neighbors)
            {
                if (nx >= 0 && nx < width && ny >= 0 && ny < height && !visited[nx, ny])
                {
                    // Se não tem parede na direção entre x,y e nx,ny, pode passar
                    bool wallBetween = dir switch
                    {
                        "up" => cells[x, y].up,
                        "bottom" => cells[x, y].bottom,
                        "left" => cells[x, y].left,
                        "right" => cells[x, y].right,
                        _ => true
                    };

                    if (!wallBetween)
                        queue.Enqueue((nx, ny, dist + 1));
                }
            }
        }

        return furthest;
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
                Vector3 basePos = new Vector3(x * cellSize, y * cellSize, 0) + (Vector3)offset;

                // Renderizar paredes da célula conforme flags

                if (cells[x, y].up)
                    Instantiate(hWallPrefab, basePos + new Vector3(0, cellSize / 2f, 0), Quaternion.Euler(0, 0, 90), levelParent);

                if (cells[x, y].bottom)
                    Instantiate(hWallPrefab, basePos + new Vector3(0, -cellSize / 2f, 0), Quaternion.Euler(0, 0, 90), levelParent);

                if (cells[x, y].left)
                    Instantiate(vWallPrefab, basePos + new Vector3(-cellSize / 2f, 0, 0), Quaternion.identity, levelParent);

                if (cells[x, y].right)
                    Instantiate(vWallPrefab, basePos + new Vector3(cellSize / 2f, 0, 0), Quaternion.identity, levelParent);
            }
        }

        // Instanciar player na posição inicial (0,0)
        Vector3 playerPos = new Vector3(0, 0, 0) * cellSize + (Vector3)offset;
        Instantiate(playerPrefab, playerPos, Quaternion.identity, levelParent);

        // Instanciar goal na posição mais distante encontrada
        Vector3 goalPos = new Vector3(goalPosition.x, goalPosition.y, 0) * cellSize + (Vector3)offset;
        Instantiate(goalPrefab, goalPos, Quaternion.identity, levelParent);

        
    }
}