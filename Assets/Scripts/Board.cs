using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class Board : MonoBehaviour
{
    [SerializeField] private Tiles tilePrefab;
    [SerializeField] private Transform tileContainer;
    [SerializeField] private GameObject gameOver;
    [SerializeField] private GameObject winScreen;

    private Cells[,] cells;

    private TileMovements movements;
    private bool moved = false;
    private bool isMoving = false;

    private void Awake()
    {
        cells = new Cells[4,4];

        foreach (Cells cell in GetComponentsInChildren<Cells>())
        {

            Vector2Int pos = cell.cellCoords;
            cells[pos.x, pos.y] = cell;
        }

        movements = new TileMovements();
    }

    private Cells GetRandomEmptyCell()
    {
        List<Cells> emptyCells = new();

        foreach (Cells cell in cells)
        {
            if (!cell.isOccupied)
            {
                emptyCells.Add(cell);
            }
        }

        if (emptyCells.Count == 0)
        {
            return null;
        }

        return emptyCells[Random.Range(0, emptyCells.Count)];
    }

    public void SpawnTile()
    {
        Cells cell = GetRandomEmptyCell();

        if (cell == null)
        {
            return;
        }

        Tiles tile = Instantiate(tilePrefab, tileContainer);

        RectTransform tileRect = tile.GetComponent<RectTransform>();
        RectTransform cellRect = cell.GetComponent<RectTransform>();

        tileRect.position = cellRect.position;

        cell.SetTile(tile);

        // 80% chance of 2, 10% chance of 4
        int state = Random.value < 0.80f ? 0 : 1;

        tile.SetState(state);
    }

    void Start()
    {
        Canvas.ForceUpdateCanvases();

        SpawnTile();
        SpawnTile();
    }

    // ============ INPUT HANDLING ============
    private void OnEnable()
    {
        Debug.Log($"OnEnable - movements is {(movements == null ? "NULL" : "NOT NULL")}");

        if (movements == null)
        {
            movements = new TileMovements();
        }

        movements.Enable();
        movements.MoveTiles.Move.performed += OnMove;
    }
    private void OnDisable()
    {
        if (movements == null)
            return;

        movements.MoveTiles.Move.performed -= OnMove;
        movements.Disable();
    }

    // ============ MOVEMENT LOGIC ============
    private void OnMove(InputAction.CallbackContext context)
    {
        if (isMoving)
            return;

    Vector2 direction = context.ReadValue<Vector2>();
        foreach(Cells cell in cells)
        {
            if(cell.isOccupied)
            {
                cell.tile.mergedThisTurn = false;
            }
        }

        StartCoroutine(MoveRoutine(direction));
    }

    private IEnumerator MergeTiles(Cells from, Cells to)
    {
        Tiles fromTile = from.tile;
        Tiles toTile = to.tile;

        from.ClearTile();

        yield return StartCoroutine(
            fromTile.AnimateMove(to.transform.position)
        );

        toTile.Merge();

        Destroy(fromTile.gameObject);

        if (toTile.number >= 2048)
        {
            WinGame();
        }
    }

    // =========== MOVEMENT ROUTINE ============
    private IEnumerator MoveRoutine(Vector2 direction)
    {
        isMoving = true;
        moved = false;

        foreach (Cells cell in cells)
        {
            if (cell.isOccupied)
            {
                cell.tile.mergedThisTurn = false;
            }
        }

        if (direction == Vector2.up)
            MoveUp();

        else if (direction == Vector2.down)
            MoveDown();

        else if (direction == Vector2.left)
            MoveLeft();

        else if (direction == Vector2.right)
            MoveRight();

        yield return new WaitForSeconds(0.12f);

        if (moved)
        {
            SpawnTile();

            if (!CanMove())
            {
                GameOver();
            }
        }

        isMoving = false;
    }

    private bool MoveTile(Cells from, Cells to)
    {
        if (from == to)
            return false;

        Tiles tile = from.tile;

        from.ClearTile();
        to.SetTile(tile);

        StartCoroutine(tile.AnimateMove(to.GetComponent<RectTransform>().position));

        return true;
    }

    private void MoveUp()
    {
        for (int x = 0; x < cells.GetLength(0); x++)
        {
            for (int y = cells.GetLength(1) - 2; y >= 0; y--)
            {
                Cells current = cells[x, y];

                if (!current.isOccupied)
                    continue;

                int targetY = y;

                while (targetY < cells.GetLength(1) - 1 && !cells[x, targetY + 1].isOccupied)
                {
                    targetY++;
                }

                if (targetY < cells.GetLength(1) - 1)
                {
                    Cells mergeCell = cells[x, targetY + 1];

                    if (CanMerge(current, mergeCell))
                    {
                        current.tile.mergedThisTurn = true;
                        mergeCell.tile.mergedThisTurn = true;

                        moved = true;
                        StartCoroutine(MergeTiles(current, mergeCell));
                        continue;
                    }
                }

                if (targetY != y)
                {
                    moved |= MoveTile(current, cells[x, targetY]);
                }
            }
        }
    }
    private void MoveDown()
    {
        for (int x = 0; x < cells.GetLength(0); x++)
        {
            for (int y = 1; y < cells.GetLength(1); y++)
            {
                Cells current = cells[x, y];

                if (!current.isOccupied)
                    continue;

                int targetY = y;

                while (targetY > 0 && !cells[x, targetY - 1].isOccupied)
                {
                    targetY--;
                }
                
                if (targetY > 0)
                {
                    Cells mergeCell = cells[x, targetY - 1];

                    if (CanMerge(current, mergeCell))
                    {
                        current.tile.mergedThisTurn = true;
                        mergeCell.tile.mergedThisTurn = true;

                        moved = true;
                        StartCoroutine(MergeTiles(current, mergeCell));
                        continue;
                    }
                }

                if (targetY != y)
                {
                    moved |= MoveTile(current, cells[x, targetY]);
                }
            }
        }
    }
    private void MoveLeft()
    {
        for (int y = 0; y < cells.GetLength(1); y++)
        {
            for (int x = 1; x < cells.GetLength(0); x++)
            {
                Cells current = cells[x, y];

                if (!current.isOccupied)
                    continue;

                int targetX = x;

                while (targetX > 0 && !cells[targetX - 1, y].isOccupied)
                {
                    targetX--;
                }

                if (targetX > 0)
                {
                    Cells mergeCell = cells[targetX - 1, y];
                    if (CanMerge(current, mergeCell))
                    {
                        current.tile.mergedThisTurn = true;
                        mergeCell.tile.mergedThisTurn = true;

                        moved = true;
                        StartCoroutine(MergeTiles(current, mergeCell));
                        continue;
                    }
                }
                
                if (targetX != x)
                {
                    moved |= MoveTile(current, cells[targetX, y]);
                }
            }
        }
    }
    private void MoveRight()
    {
        for (int y = 0; y < cells.GetLength(1); y++)
        {
            for (int x = cells.GetLength(0) - 2; x >= 0; x--)
            {
                Cells current = cells[x, y];

                if (!current.isOccupied)
                    continue;

                int targetX = x;

                while (targetX < cells.GetLength(0) - 1 && !cells[targetX + 1, y].isOccupied)
                {
                    targetX++;
                }

                if (targetX < cells.GetLength(0) - 1)
                {
                    Cells mergeCell = cells[targetX + 1, y];

                    if (CanMerge(current, mergeCell))
                    {
                        current.tile.mergedThisTurn = true;
                        mergeCell.tile.mergedThisTurn = true;

                        moved = true;
                        StartCoroutine(MergeTiles(current, mergeCell));
                        continue;
                    }
                }

                if (targetX != x)
                {
                    moved |= MoveTile(current, cells[targetX, y]);
                }
            }
        }
    }

    private bool CanMerge(Cells from, Cells to)
    {
        if (from == to || !from.isOccupied || !to.isOccupied)
            return false;

        if (from.tile.typeIndex != to.tile.typeIndex)
            return false;

        if (from.tile.mergedThisTurn ||
            to.tile.mergedThisTurn)
            return false;

        return true;
    }

    private bool CanMove()
    {
        // Empty cell exists?
        foreach (Cells cell in cells)
        {
            if (!cell.isOccupied)
                return true;
        }

        // Check horizontal and vertical neighbors
        for (int x = 0; x < cells.GetLength(0); x++)
        {
            for (int y = 0; y < cells.GetLength(1); y++)
            {
                Tiles tile = cells[x, y].tile;

                // Right neighbor
                if (x < cells.GetLength(0) - 1)
                {
                    Tiles right = cells[x + 1, y].tile;

                    if (tile.typeIndex == right.typeIndex)
                        return true;
                }

                // Up neighbor
                if (y < cells.GetLength(1) - 1)
                {
                    Tiles up = cells[x, y + 1].tile;

                    if (tile.typeIndex == up.typeIndex)
                        return true;
                }
            }
        }

        return false;
    }
    private void GameOver()
    {
        gameOver.SetActive(true);
        movements.Disable();
    }

    public void WinGame()
    {
        winScreen.SetActive(true);
        movements.Disable();
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
