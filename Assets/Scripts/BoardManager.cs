
using System.Collections.Generic;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    private const int SIZE = 4;

    private int[,] board = new int[SIZE, SIZE];

    [SerializeField] private GameObject tilePrefab;
    [SerializeField] private RectTransform boardRect;
    [SerializeField] private RectTransform tilesParent;

    private void Start()
    {
        SpawnTile();
        SpawnTile();
    }

    private void SpawnTile()
    {
        // Find all empty positions.
        List<Vector2Int> emptyPositions = new List<Vector2Int>();

        for (int x = 0; x < SIZE; x++)
        {
            for (int y = 0; y < SIZE; y++)
            {
                if (board[x, y] == 0)
                {
                    emptyPositions.Add(new Vector2Int(x, y));
                }
            }
        }

        // Stop if the board is full.
        if (emptyPositions.Count == 0)
            return;

        // Choose a random empty position.
        Vector2Int position = emptyPositions[
            Random.Range(0, emptyPositions.Count)
        ];

        // Generate a 2 (90%) or 4 (10%).
        int value = Random.value < 0.9f ? 2 : 4;

        // Update the board data.
        board[position.x, position.y] = value;

        // Create the visual tile as a child of Board.
        RectTransform tileRect = Instantiate(
            tilePrefab,
            tilesParent
        ).GetComponent<RectTransform>();

        // Calculate cell positions.
        float cellSize = 100f;
        float spacing = 12f;
        float padding = 16f;

        float step = cellSize + spacing;

        float startX = -boardRect.rect.width / 2f
                       + padding + cellSize / 2f;

        float startY = boardRect.rect.height / 2f
                       - padding - cellSize / 2f;

        float tileX = startX + position.x * step;
        float tileY = startY - position.y * step;

        // Set tile dimensions and position.
        tileRect.anchorMin = new Vector2(0.5f, 0.5f);
        tileRect.anchorMax = new Vector2(0.5f, 0.5f);
        tileRect.pivot = new Vector2(0.5f, 0.5f);

        tileRect.sizeDelta = new Vector2(cellSize, cellSize);
        tileRect.localPosition = new Vector3(tileX, tileY, 0f);

        // Assign the tile's numerical value.
        Tile tile = tileRect.GetComponent<Tile>();
        tile.SetValue(value);

        Debug.Log($"Spawned {value} at ({position.x}, {position.y})");
        Debug.Log($"Tile local position: {tileRect.localPosition}");
    }
}
