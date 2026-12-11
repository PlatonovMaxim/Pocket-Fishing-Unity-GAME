using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System;

[System.Serializable]
public struct TileSprite
{
    public int value;      // Значение: 0, 2, 4, 8, 16, 32...
    public Sprite sprite;  // Спрайт из папки (block 2, block 4 и т.д.)
}

public class Game2048 : MonoBehaviour
{
    public int size = 4;
    int[,] grid;
    int targetValue;
    bool isActive = false;

    [Header("Визуал (UI)")]
    public GameObject boardPanel;     // Наша панель BoardPanel
    public Image[] cellImages;        // 16 клеточек (Cell)
    public List<TileSprite> sprites;  // Список картинок для каждого числа

    private Dictionary<int, Sprite> spriteDict = new Dictionary<int, Sprite>();

    public event Action<bool> OnGameFinished;

    void Awake()
    {
        // Заполняем словарь спрайтов для быстрого поиска
        foreach (var item in sprites)
        {
            if (!spriteDict.ContainsKey(item.value))
                spriteDict.Add(item.value, item.sprite);
        }
        
        if (boardPanel != null) 
            boardPanel.SetActive(false); // Прячем поле на старте
    }

    public void StartGame(int target)
    {
        targetValue = target;
        grid = new int[size, size];
        isActive = true;
        
        boardPanel.SetActive(true); // Показываем поле 2048!
        
        SpawnTile();
        SpawnTile();
        UpdateBoardUI();
    }

    void Update()
    {
        if (!isActive) return;

        Vector2Int dir = Vector2Int.zero;
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) dir = Vector2Int.left;
        else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) dir = Vector2Int.right;
        else if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) dir = Vector2Int.up;
        else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) dir = Vector2Int.down;

        if (dir != Vector2Int.zero) Move(dir);
    }

    void Move(Vector2Int dir)
    {
        int[,] before = (int[,])grid.Clone();

        if (dir == Vector2Int.left) MoveLeft();
        else if (dir == Vector2Int.right) MoveRight();
        else if (dir == Vector2Int.up) MoveUp();
        else if (dir == Vector2Int.down) MoveDown();

        if (!GridsEqual(before, grid))
        {
            SpawnTile();
            UpdateBoardUI();
            CheckWinOrLose();
        }
    }

    // Обновляем картинки на экране!
    void UpdateBoardUI()
    {
        int index = 0;
        for (int r = 0; r < size; r++)
        {
            for (int c = 0; c < size; c++)
            {
                int val = grid[r, c];
                if (index < cellImages.Length)
                {
                    if (val == 0)
                    {
                        // Если клетка пустая и нет спрайта для 0 — делаем полупрозрачной
                        if (spriteDict.ContainsKey(0) && spriteDict[0] != null)
                        {
                            cellImages[index].sprite = spriteDict[0];
                            cellImages[index].color = Color.white;
                        }
                        else
                        {
                            cellImages[index].sprite = null;
                            cellImages[index].color = new Color(1, 1, 1, 0.2f);
                        }
                    }
                    else if (spriteDict.ContainsKey(val))
                    {
                        cellImages[index].sprite = spriteDict[val];
                        cellImages[index].color = Color.white;
                    }
                }
                index++;
            }
        }
    }

    void CheckWinOrLose()
    {
        foreach (var v in grid)
        {
            if (v >= targetValue)
            {
                isActive = false;
                boardPanel.SetActive(false); // Прячем поле
                OnGameFinished?.Invoke(true);
                return;
            }
        }

        // Проверка на проигрыш (если нет пустых клеток и ходов)
        if (!CanMove())
        {
            isActive = false;
            boardPanel.SetActive(false);
            OnGameFinished?.Invoke(false);
        }
    }

    bool CanMove()
    {
        for (int r = 0; r < size; r++)
            for (int c = 0; c < size; c++)
            {
                if (grid[r, c] == 0) return true;
                if (c < size - 1 && grid[r, c] == grid[r, c + 1]) return true;
                if (r < size - 1 && grid[r, c] == grid[r + 1, c]) return true;
            }
        return false;
    }

    // --- Стандартная математика 2048 из твоего кода ---
    void MoveLeft() { for (int r = 0; r < size; r++) SetRow(r, MergeLine(GetRow(r))); }
    void MoveRight() { for (int r = 0; r < size; r++) { var row = GetRow(r); Array.Reverse(row); var merged = MergeLine(row); Array.Reverse(merged); SetRow(r, merged); } }
    void MoveUp() { for (int c = 0; c < size; c++) SetColumn(c, MergeLine(GetColumn(c))); }
    void MoveDown() { for (int c = 0; c < size; c++) { var col = GetColumn(c); Array.Reverse(col); var merged = MergeLine(col); Array.Reverse(merged); SetColumn(c, merged); } }

    int[] MergeLine(int[] line)
    {
        List<int> nums = new List<int>();
        foreach (var v in line) if (v != 0) nums.Add(v);
        for (int i = 0; i < nums.Count - 1; i++)
        {
            if (nums[i] == nums[i + 1]) { nums[i] *= 2; nums.RemoveAt(i + 1); }
        }
        while (nums.Count < size) nums.Add(0);
        return nums.ToArray();
    }

    void SpawnTile()
    {
        List<Vector2Int> empty = new List<Vector2Int>();
        for (int r = 0; r < size; r++)
            for (int c = 0; c < size; c++)
                if (grid[r, c] == 0) empty.Add(new Vector2Int(r, c));

        if (empty.Count == 0) return;
        var pos = empty[UnityEngine.Random.Range(0, empty.Count)];
        grid[pos.x, pos.y] = UnityEngine.Random.value < 0.9f ? 2 : 4;
    }

    int[] GetRow(int r) { int[] row = new int[size]; for (int c = 0; c < size; c++) row[c] = grid[r, c]; return row; }
    void SetRow(int r, int[] values) { for (int c = 0; c < size; c++) grid[r, c] = values[c]; }
    int[] GetColumn(int c) { int[] col = new int[size]; for (int r = 0; r < size; r++) col[r] = grid[r, c]; return col; }
    void SetColumn(int c, int[] values) { for (int r = 0; r < size; r++) grid[r, c] = values[r]; }
    bool GridsEqual(int[,] a, int[,] b) { for (int r = 0; r < size; r++) for (int c = 0; c < size; c++) if (a[r, c] != b[r, c]) return false; return true; }
}