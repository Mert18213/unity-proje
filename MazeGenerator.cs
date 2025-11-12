using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MazeGenerator : MonoBehaviour
{
    public int width = 31;
    public int height = 31;
    public GameObject wallPrefab;
    public GameObject floorPrefab;
    public GameObject exitMarker;
    public GameObject hourglassPrefab; // 🕒 Kum saati prefab
    public Canvas winCanvas;
    public AudioClip winSound;

    private int[,] maze;
    private Vector2Int startPos;
    private Vector2Int exitPos;

    void Start()
    {
        GenerateMaze();
        DrawMaze();
    }

    void GenerateMaze()
    {
        maze = new int[width, height];

        int startX = Random.Range(1, width - 1);
        int startY = Random.Range(1, height - 1);
        if (startX % 2 == 0) startX--;
        if (startY % 2 == 0) startY--;

        maze[startX, startY] = 1;
        startPos = new Vector2Int(startX, startY); // 🎯 Başlangıç pozisyonu kaydet

        List<Vector2Int> frontier = new List<Vector2Int>();
        AddFrontier(startX, startY, frontier);

        while (frontier.Count > 0)
        {
            int randIndex = Random.Range(0, frontier.Count);
            Vector2Int current = frontier[randIndex];
            frontier.RemoveAt(randIndex);

            List<Vector2Int> neighbors = GetVisitedNeighbors(current.x, current.y);
            if (neighbors.Count > 0)
            {
                Vector2Int chosen = neighbors[Random.Range(0, neighbors.Count)];
                int wallX = (current.x + chosen.x) / 2;
                int wallY = (current.y + chosen.y) / 2;

                maze[current.x, current.y] = 1;
                maze[wallX, wallY] = 1;

                AddFrontier(current.x, current.y, frontier);
            }
        }

        CreateExitPoint();
    }

    void CreateExitPoint()
    {
        for (int x = width - 2; x > 0; x--)
        {
            for (int y = height - 2; y > 0; y--)
            {
                if (maze[x, y] == 1 && (x != 1 || y != 1))
                {
                    if (IsValidExitLocation(x, y))
                    {
                        maze[x, y] = 3;
                        exitPos = new Vector2Int(x, y); // 🟢 Çıkış pozisyonu kaydet
                        return;
                    }
                }
            }
        }

        maze[width - 2, height - 2] = 3;
        exitPos = new Vector2Int(width - 2, height - 2);
    }

    bool IsValidExitLocation(int x, int y)
    {
        return (x == 1 || x == width - 2 || y == 1 || y == height - 2);
    }

    void AddFrontier(int x, int y, List<Vector2Int> frontier)
    {
        foreach (Vector2Int dir in new Vector2Int[] {
            new Vector2Int(2, 0),
            new Vector2Int(-2, 0),
            new Vector2Int(0, 2),
            new Vector2Int(0, -2)
        })
        {
            int nx = x + dir.x;
            int ny = y + dir.y;
            if (nx > 0 && ny > 0 && nx < width - 1 && ny < height - 1 && maze[nx, ny] == 0)
            {
                maze[nx, ny] = -1;
                frontier.Add(new Vector2Int(nx, ny));
            }
        }
    }

    List<Vector2Int> GetVisitedNeighbors(int x, int y)
    {
        List<Vector2Int> neighbors = new List<Vector2Int>();
        foreach (Vector2Int dir in new Vector2Int[] {
            new Vector2Int(2, 0),
            new Vector2Int(-2, 0),
            new Vector2Int(0, 2),
            new Vector2Int(0, -2)
        })
        {
            int nx = x + dir.x;
            int ny = y + dir.y;
            if (nx > 0 && ny > 0 && nx < width && ny < height && maze[nx, ny] == 1)
            {
                neighbors.Add(new Vector2Int(nx, ny));
            }
        }
        return neighbors;
    }

    void DrawMaze()
    {
        List<Vector3> floorPositions = new List<Vector3>();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 pos = transform.position + new Vector3(x, 0, y);

                if (maze[x, y] == 0)
                {
                    Instantiate(wallPrefab, pos, Quaternion.identity, transform);
                }
                else if (maze[x, y] == 1)
                {
                    Instantiate(floorPrefab, pos, Quaternion.identity, transform);
                    floorPositions.Add(pos);
                }
                else if (maze[x, y] == 3)
                {
                    Instantiate(floorPrefab, pos, Quaternion.identity, transform);

                    GameObject exitObj;
                    if (exitMarker != null)
                        exitObj = Instantiate(exitMarker, pos + Vector3.up * 0.5f, Quaternion.identity);
                    else
                    {
                        exitObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                        exitObj.transform.position = pos + Vector3.up * 0.5f;
                        exitObj.GetComponent<Renderer>().material.color = Color.red;
                    }

                    exitObj.name = "ExitPoint";
                    var col = exitObj.AddComponent<SphereCollider>();
                    col.isTrigger = true;

                    ExitTrigger trigger = exitObj.AddComponent<ExitTrigger>();
                    trigger.winSound = winSound;
                }
            }
        }

        // 🕒 Kum saati oluşturma: başlangıç ile çıkış arasında bir yerde
        if (hourglassPrefab != null && floorPositions.Count > 0)
        {
            // Ortalama pozisyonu bul
            Vector3 middle = (new Vector3(startPos.x, 0, startPos.y) + new Vector3(exitPos.x, 0, exitPos.y)) / 2f;

            // Bu pozisyona en yakın "zemin" hücreyi bul
            Vector3 bestPos = floorPositions[0];
            float bestDist = float.MaxValue;

            foreach (Vector3 fpos in floorPositions)
            {
                float d = Vector3.Distance(fpos, middle);
                if (d < bestDist &&
                    fpos != new Vector3(exitPos.x, 0, exitPos.y) &&
                    fpos != new Vector3(startPos.x, 0, startPos.y))
                {
                    bestDist = d;
                    bestPos = fpos;
                }
            }

            // Kum saatini oluştur
            GameObject hourglass = Instantiate(hourglassPrefab, bestPos + Vector3.up * 0.5f, Quaternion.identity);
            hourglass.name = "Hourglass";
        }
    }
}
