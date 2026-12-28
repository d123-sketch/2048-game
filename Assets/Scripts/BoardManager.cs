
using System;
using System.Collections.Generic;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    private const int SIZE = 4;
    private const float CELL_SIZE = 100f;
    private const float CELL_SPACING = 12f;
    private const float BOARD_PADDING = 16f;

    private readonly struct LineMergeResult
    {
        public readonly int[] Values;
        public readonly int[] SourceIndices;
        public readonly int[] MergedIndices;

        public LineMergeResult(int[] values, int[] sourceIndices, int[] mergedIndices)
        {
            Values = values;
            SourceIndices = sourceIndices;
            MergedIndices = mergedIndices;
        }
    }

    private readonly int[,] board = new int[SIZE, SIZE];
    private readonly Tile[,] tileViews = new Tile[SIZE, SIZE];

    [SerializeField] private GameObject tilePrefab;
    [SerializeField] private RectTransform boardRect;
    [SerializeField] private RectTransform tilesParent;
    [SerializeField] private int winningTileValue = 2048;

    public RectTransform BoardRect => boardRect;
    public int WinningTileValue => winningTileValue;

    private void Start()
    {
        SpawnTile();
        SpawnTile();
    }

    public bool Move(Vector2Int direction)
    {
        if (Mathf.Abs(direction.x) + Mathf.Abs(direction.y) != 1)
        {
            throw new ArgumentException("Direction must be one cardinal step.", nameof(direction));
        }

        bool boardChanged = false;

        for (int line = 0; line < SIZE; line++)
        {
            boardChanged |= MoveLine(line, direction);
        }

        if (boardChanged)
        {
            SpawnTile();
        }

        return boardChanged;
    }

    public bool HasWinningTile()
    {
        for (int x = 0; x < SIZE; x++)
        {
            for (int y = 0; y < SIZE; y++)
            {
                if (board[x, y] >= WinningTileValue)
                {
                    return true;
                }
            }
        }

        return false;
    }

    public bool HasAvailableMoves()
    {
        for (int x = 0; x < SIZE; x++)
        {
            for (int y = 0; y < SIZE; y++)
            {
                if (board[x, y] == 0)
                {
                    return true;
                }

                Vector2Int position = new Vector2Int(x, y);
                if (HasMatchingTile(position, Vector2Int.right) ||
                    HasMatchingTile(position, Vector2Int.up))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private bool HasMatchingTile(Vector2Int position, Vector2Int direction)
    {
        Vector2Int adjacentPosition = position + direction;
        if (!IsInsideBoard(adjacentPosition))
        {
            return false;
        }

        return board[position.x, position.y] == board[adjacentPosition.x, adjacentPosition.y];
    }

    private static bool IsInsideBoard(Vector2Int position)
    {
        return position.x >= 0 && position.x < SIZE &&
            position.y >= 0 && position.y < SIZE;
    }

    public void ResetBoard()
    {
        for (int x = 0; x < SIZE; x++)
        {
            for (int y = 0; y < SIZE; y++)
            {
                if (tileViews[x, y] != null)
                {
                    Destroy(tileViews[x, y].gameObject);
                }

                tileViews[x, y] = null;
                board[x, y] = 0;
            }
        }

        SpawnTile();
        SpawnTile();
    }

    private bool MoveLine(int line, Vector2Int direction)
    {
        List<Vector2Int> positions = new List<Vector2Int>(SIZE);
        List<Tile> sourceTiles = new List<Tile>(SIZE);

        for (int index = 0; index < SIZE; index++)
        {
            Vector2Int position = GetPositionInLine(line, index, direction);
            positions.Add(position);

            if (board[position.x, position.y] == 0)
            {
                continue;
            }

            Tile tile = tileViews[position.x, position.y];
            if (tile == null)
            {
                throw new InvalidOperationException(
                    $"Board cell ({position.x}, {position.y}) has a value but no tile view.");
            }

            sourceTiles.Add(tile);
        }

        int[] sourceValues = new int[sourceTiles.Count];
        for (int index = 0; index < sourceTiles.Count; index++)
        {
            sourceValues[index] = sourceTiles[index].Value;
        }

        LineMergeResult mergeResult = MergeLine(sourceValues);
        List<Tile> destinationTiles = new List<Tile>(SIZE);
        for (int index = 0; index < mergeResult.Values.Length; index++)
        {
            Tile tile = sourceTiles[mergeResult.SourceIndices[index]];
            tile.SetValue(mergeResult.Values[index]);
            destinationTiles.Add(tile);
        }

        foreach (int mergedIndex in mergeResult.MergedIndices)
        {
            Destroy(sourceTiles[mergedIndex].gameObject);
        }

        bool lineChanged = false;
        for (int index = 0; index < SIZE; index++)
        {
            Vector2Int position = positions[index];
            Tile destinationTile = index < destinationTiles.Count ? destinationTiles[index] : null;
            int destinationValue = destinationTile != null ? destinationTile.Value : 0;

            if (board[position.x, position.y] != destinationValue ||
                tileViews[position.x, position.y] != destinationTile)
            {
                lineChanged = true;
            }

            board[position.x, position.y] = destinationValue;
            tileViews[position.x, position.y] = destinationTile;

            if (destinationTile != null)
            {
                SetTilePosition(destinationTile.GetComponent<RectTransform>(), position);
            }
        }

        return lineChanged;
    }

    private static LineMergeResult MergeLine(int[] sourceValues)
    {
        List<int> values = new List<int>(sourceValues.Length);
        List<int> sourceIndices = new List<int>(sourceValues.Length);
        List<int> mergedIndices = new List<int>(sourceValues.Length / 2);

        for (int index = 0; index < sourceValues.Length;)
        {
            int value = sourceValues[index];
            sourceIndices.Add(index);

            if (index + 1 < sourceValues.Length && value == sourceValues[index + 1])
            {
                values.Add(value * 2);
                mergedIndices.Add(index + 1);
                index += 2;
            }
            else
            {
                values.Add(value);
                index++;
            }
        }

        return new LineMergeResult(values.ToArray(), sourceIndices.ToArray(), mergedIndices.ToArray());
    }

    private static Vector2Int GetPositionInLine(int line, int index, Vector2Int direction)
    {
        if (direction.x < 0)
        {
            return new Vector2Int(index, line);
        }

        if (direction.x > 0)
        {
            return new Vector2Int(SIZE - 1 - index, line);
        }

        if (direction.y > 0)
        {
            return new Vector2Int(line, index);
        }

        return new Vector2Int(line, SIZE - 1 - index);
    }

    private void SpawnTile()
    {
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

        if (emptyPositions.Count == 0)
        {
            return;
        }

        Vector2Int position = emptyPositions[
            UnityEngine.Random.Range(0, emptyPositions.Count)
        ];

        int value = UnityEngine.Random.value < 0.9f ? 2 : 4;

        RectTransform tileRect = Instantiate(
            tilePrefab,
            tilesParent
        ).GetComponent<RectTransform>();

        tileRect.anchorMin = new Vector2(0.5f, 0.5f);
        tileRect.anchorMax = new Vector2(0.5f, 0.5f);
        tileRect.pivot = new Vector2(0.5f, 0.5f);
        tileRect.sizeDelta = new Vector2(CELL_SIZE, CELL_SIZE);
        SetTilePosition(tileRect, position);

        Tile tile = tileRect.GetComponent<Tile>();
        tile.SetValue(value);
        board[position.x, position.y] = value;
        tileViews[position.x, position.y] = tile;

        Debug.Log($"Spawned {value} at ({position.x}, {position.y})");
    }

    private void SetTilePosition(RectTransform tileRect, Vector2Int position)
    {
        float step = CELL_SIZE + CELL_SPACING;
        float startX = -boardRect.rect.width / 2f + BOARD_PADDING + CELL_SIZE / 2f;
        float startY = boardRect.rect.height / 2f - BOARD_PADDING - CELL_SIZE / 2f;

        float tileX = startX + position.x * step;
        float tileY = startY - position.y * step;

        tileRect.localPosition = new Vector3(tileX, tileY, 0f);
    }
}
