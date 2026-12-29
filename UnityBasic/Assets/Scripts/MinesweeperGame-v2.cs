using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MinesweeperGame : MonoBehaviour
{
    [Header("UI References")]
    public RectTransform gridBoard;
    public GameObject cellTemplate;
    public Text mineCounterText;
    public Text timerText;
    public Button resetButton;
    public Text resetFaceText;

    [Header("Game Settings")]
    public int width = 16;
    public int height = 16;
    public int mineCount = 40;
    public float autoRestartDelay = 2.0f;

    private MinesweeperCell[,] grid;
    private Sprite closedSprite;
    private Sprite openSprite;
    private bool isFirstClick = true;
    private bool isGameOver = false;
    private int flagsPlaced = 0;
    private int revealedCount = 0;
    private float elapsedTime = 0f;
    private Coroutine autoRestartCoroutine;

    private static readonly Color[] NumberColors = new Color[]
    {
        Color.clear,
        new Color(0.28f, 0.62f, 1.00f), // 1: 파랑
        new Color(0.25f, 0.85f, 0.42f), // 2: 초록
        new Color(0.95f, 0.30f, 0.35f), // 3: 빨강
        new Color(0.65f, 0.45f, 1.00f), // 4: 보라
        new Color(0.95f, 0.55f, 0.20f), // 5: 주황
        new Color(0.20f, 0.85f, 0.85f), // 6: 청록
        new Color(0.90f, 0.90f, 0.90f), // 7: 밝은 회색
        new Color(0.60f, 0.60f, 0.60f)  // 8: 회색
    };

    private void Start()
    {
        closedSprite = CreateBevelSprite(
            new Color(0.42f, 0.45f, 0.48f),
            new Color(0.62f, 0.65f, 0.68f),
            new Color(0.22f, 0.24f, 0.26f)
        );
        openSprite = CreateFlatSprite(
            new Color(0.22f, 0.24f, 0.26f),
            new Color(0.16f, 0.17f, 0.19f)
        );

        if (resetButton != null)
            resetButton.onClick.AddListener(ResetGame);

        ResetGame();
    }

    private void Update()
    {
        if (!isFirstClick && !isGameOver)
        {
            elapsedTime += Time.deltaTime;
            int displayTime = Mathf.Min(999, Mathf.FloorToInt(elapsedTime));
            timerText.text = displayTime.ToString("D3");
        }
    }

    public void ResetGame()
    {
        if (autoRestartCoroutine != null)
        {
            StopCoroutine(autoRestartCoroutine);
            autoRestartCoroutine = null;
        }

        isFirstClick = true;
        isGameOver = false;
        flagsPlaced = 0;
        revealedCount = 0;
        elapsedTime = 0f;

        timerText.text = "000";
        UpdateMineCounter();
        if (resetFaceText != null) resetFaceText.text = ":)";

        for (int i = gridBoard.childCount - 1; i >= 0; i--)
        {
            Transform child = gridBoard.GetChild(i);
            if (child.gameObject != cellTemplate)
                Destroy(child.gameObject);
        }

        grid = new MinesweeperCell[width, height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                GameObject obj = Instantiate(cellTemplate, gridBoard);
                obj.name = $"Cell_{x}_{y}";
                obj.SetActive(true);

                MinesweeperCell cell = obj.GetComponent<MinesweeperCell>();
                if (cell == null) cell = obj.AddComponent<MinesweeperCell>();
                cell.Init(this, x, y, closedSprite, openSprite);
                grid[x, y] = cell;
            }
        }
    }

    private void PlaceMines(int safeX, int safeY)
    {
        List<Vector2Int> candidates = new List<Vector2Int>();
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (Mathf.Abs(x - safeX) <= 1 && Mathf.Abs(y - safeY) <= 1) continue;
                candidates.Add(new Vector2Int(x, y));
            }
        }

        for (int i = 0; i < mineCount && candidates.Count > 0; i++)
        {
            int idx = Random.Range(0, candidates.Count);
            Vector2Int pos = candidates[idx];
            candidates.RemoveAt(idx);
            grid[pos.x, pos.y].isMine = true;
        }

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (grid[x, y].isMine) continue;
                int count = 0;
                ForEachNeighbor(x, y, (nx, ny) => { if (grid[nx, ny].isMine) count++; });
                grid[x, y].adjacentMines = count;
            }
        }
    }

    public void OnCellLeftClick(MinesweeperCell cell)
    {
        if (isGameOver || cell.isRevealed || cell.isFlagged) return;

        if (isFirstClick)
        {
            isFirstClick = false;
            PlaceMines(cell.x, cell.y);
        }

        if (cell.isMine)
        {
            TriggerGameOver(false, cell);
            return;
        }

        RevealCell(cell.x, cell.y);

        if (revealedCount == width * height - mineCount)
            TriggerGameOver(true, null);
    }

    public void OnCellRightClick(MinesweeperCell cell)
    {
        if (isGameOver || cell.isRevealed) return;

        cell.isFlagged = !cell.isFlagged;
        flagsPlaced += cell.isFlagged ? 1 : -1;
        cell.SetFlagVisual(cell.isFlagged);
        UpdateMineCounter();
    }

    private void RevealCell(int x, int y)
    {
        MinesweeperCell cell = grid[x, y];
        if (cell.isRevealed || cell.isFlagged || cell.isMine) return;

        cell.isRevealed = true;
        revealedCount++;
        Color numColor = cell.adjacentMines > 0 ? NumberColors[cell.adjacentMines] : Color.clear;
        cell.SetRevealedVisual(cell.adjacentMines, numColor);

        if (cell.adjacentMines == 0)
            ForEachNeighbor(x, y, RevealCell);
    }

    private void TriggerGameOver(bool isWin, MinesweeperCell explodedCell)
    {
        isGameOver = true;
        if (resetFaceText != null) resetFaceText.text = isWin ? "B)" : "X(";

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                MinesweeperCell c = grid[x, y];
                if (c.isMine && !isWin)
                    c.SetMineVisual(c == explodedCell);
                else if (isWin && c.isMine && !c.isFlagged)
                    c.SetFlagVisual(true);
            }
        }

        if (isWin)
        {
            mineCounterText.text = "000";
        }
        else
        {
            autoRestartCoroutine = StartCoroutine(AutoRestartRoutine());
        }
    }

    private IEnumerator AutoRestartRoutine()
    {
        yield return new WaitForSeconds(autoRestartDelay);
        ResetGame();
    }

    private void UpdateMineCounter()
    {
        int remaining = Mathf.Clamp(mineCount - flagsPlaced, -99, 999);
        mineCounterText.text = remaining < 0 ? remaining.ToString("D2") : remaining.ToString("D3");
    }

    private void ForEachNeighbor(int x, int y, System.Action<int, int> action)
    {
        for (int dy = -1; dy <= 1; dy++)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                if (dx == 0 && dy == 0) continue;
                int nx = x + dx;
                int ny = y + dy;
                if (nx >= 0 && nx < width && ny >= 0 && ny < height)
                    action(nx, ny);
            }
        }
    }

    private Sprite CreateBevelSprite(Color fill, Color lightEdge, Color darkEdge)
    {
        int size = 32;
        int border = 3;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Color c = fill;
                if (x < border || y >= size - border) c = lightEdge;
                if (x >= size - border || y < border) c = darkEdge;
                tex.SetPixel(x, y, c);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    private Sprite CreateFlatSprite(Color fill, Color borderColor)
    {
        int size = 32;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                bool isBorder = x == 0 || y == 0 || x == size - 1 || y == size - 1;
                tex.SetPixel(x, y, isBorder ? borderColor : fill);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }
}

public class MinesweeperCell : MonoBehaviour, IPointerClickHandler
{
    public int x;
    public int y;
    public bool isMine;
    public bool isRevealed;
    public bool isFlagged;
    public int adjacentMines;

    private MinesweeperGame game;
    private Image bgImage;
    private Text label;
    private Sprite closedSprite;
    private Sprite openSprite;

    public void Init(MinesweeperGame gameRef, int posX, int posY, Sprite closedSpr, Sprite openSpr)
    {
        game = gameRef;
        x = posX;
        y = posY;
        closedSprite = closedSpr;
        openSprite = openSpr;

        bgImage = GetComponent<Image>();
        label = GetComponentInChildren<Text>();

        bgImage.sprite = closedSprite;
        bgImage.color = Color.white;
        label.text = "";
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            game.OnCellLeftClick(this);
        else if (eventData.button == PointerEventData.InputButton.Right)
            game.OnCellRightClick(this);
    }

    public void SetRevealedVisual(int count, Color textColor)
    {
        bgImage.sprite = openSprite;
        label.text = count > 0 ? count.ToString() : "";
        label.color = textColor;
    }

    public void SetFlagVisual(bool flagged)
    {
        label.text = flagged ? "F" : "";
        label.color = new Color(1.0f, 0.25f, 0.25f);
    }

    public void SetMineVisual(bool exploded)
    {
        bgImage.sprite = openSprite;
        if (exploded) bgImage.color = new Color(0.85f, 0.2f, 0.2f);
        label.text = "*";
        label.color = Color.white;
    }
}
