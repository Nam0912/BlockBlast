using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Game
{
    public class Board : MonoBehaviour
    {
        public const int Size = 8;
        [SerializeField] private Cell cellPrefab;
        [SerializeField] private Transform cellsTransform;
        [Space(8.0f)]
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text bestScoreText;

        private readonly Cell[,] cells = new Cell[Size, Size];
        private readonly int[,] data = new int[Size, Size];
        private readonly List<Vector2Int> hoverPoints = new();
        private readonly List<int> highlightPolyominoColumns = new();
        private readonly List<int> highlightPolyominoRows = new();
        private readonly List<int> fullLineColumns = new();
        private readonly List<int> fullLineRows = new();

        private Vector2Int previousHoverPoint;
        private readonly List<Vector2Int> previousHoverPoints = new();
        private int score;
        private int bestScore;
        private void Start()
        {
            for (var r = 0; r < Size; r++)
            {
                for (var c = 0; c < Size; c++)
                {
                    cells[r, c] = Instantiate(cellPrefab, cellsTransform);
                    cells[r, c].transform.position = new(c + 0.5f, r + 0.5f, 0.0f);
                    cells[r, c].Hide();
                }
            }
            score = 0;
            bestScore = PlayerPrefs.GetInt("BestScore", 0);
            scoreText.text = score.ToString();
            bestScoreText.text = bestScore.ToString();

            var blockCellWidth = (float)Size / (Block.Size * 3 + 4);
            var offset = new Vector2(0.25f + 0.5f, 0.25f + blockCellWidth*8);
            var gameCamera = Camera.main.GetComponent<GameCamera>();
            gameCamera.View(new Rect(-offset.x, -offset.y, Size + offset.x * 2.0f, Size + offset.y + 0.25f), new (Size, Size));
        }

        public void Hover(Vector2Int point, int polyominoIndex)
        {
            var polyomino = Polyominos.Get(polyominoIndex);
            var polyominoRows = polyomino.GetLength(0);
            var polyominoColumns = polyomino.GetLength(1);

            UnHover();
            UnHighlight();

            highlightPolyominoColumns.Clear();
            highlightPolyominoRows.Clear();

            HoverPoints(point, polyominoRows, polyominoColumns, polyomino);
            if (hoverPoints.Count > 0)
            {
                Hover();
                Highlight(point, polyominoColumns, polyominoRows);

                foreach (var fullLineColumn in fullLineColumns)
                {
                    highlightPolyominoColumns.Add(fullLineColumn - point.x);
                }
                foreach (var fullLineRow in fullLineRows)
                {
                    highlightPolyominoRows.Add(fullLineRow - point.y);
                }
            }
        }
        public void HoverPoints(Vector2Int point, int polyominoRows, int polyominoColumns, int[,] polyomino)
        {
            for (var r = 0; r < polyominoRows; r++)
            {
                for (var c = 0; c < polyominoColumns; c++)
                {
                    if (polyomino[r, c] > 0)
                    {
                        var hoverPoint = point + new Vector2Int(c, r);
                        if (IsValidPoint(hoverPoint) == false)
                        {
                            hoverPoints.Clear();
                            return;
                        }
                        hoverPoints.Add(hoverPoint);
                    }
                }
            }
        }
        public bool IsValidPoint(Vector2Int point)
        {
            if (point.x < 0 || point.x >= Size || point.y < 0 || point.y >= Size)
            {
                return false;
            }
            if (data[point.y, point.x] > 0)
            {
                return false;
            }
            return true;
        }
        public void Hover()
        {
            foreach (var hoverPoint in hoverPoints)
            {
                data[hoverPoint.y, hoverPoint.x] = 1;
                cells[hoverPoint.y, hoverPoint.x].Hover();
            }
        }
        public void UnHover()
        {
            foreach (var hoverPoint in hoverPoints)
            {
                data[hoverPoint.y, hoverPoint.x] = 0;
                cells[hoverPoint.y, hoverPoint.x].Hide();
            }
            hoverPoints.Clear();
        }
        public bool Place(Vector2Int point, int polyominoIndex)
        {
            var polyomino = Polyominos.Get(polyominoIndex);
            var polyominoRows = polyomino.GetLength(0);
            var polyominoColumns = polyomino.GetLength(1);

            UnHover();
            HoverPoints(point, polyominoRows, polyominoColumns, polyomino);
            if (hoverPoints.Count > 0)
            {
                Place(point, polyominoColumns, polyominoRows);
                return true;
            }
            return false;
        }
        private void Place(Vector2Int point, int polyominoColumns, int polyominoRows)
        {
            foreach (var hoverPoint in hoverPoints)
            {
                data[hoverPoint.y, hoverPoint.x] = 2;
                cells[hoverPoint.y, hoverPoint.x].Normal();
            }

            ClearFullLines(point, polyominoColumns, polyominoRows);

            hoverPoints.Clear();
        }

        private void ClearFullLines(Vector2Int point, int polyominoColumns, int polyominoRows)
        {
            FullLineColumns(point.x, point.x + polyominoColumns);
            FullLineRows(point.y, point.y + polyominoRows);

            AddScore(fullLineColumns.Count * Size + fullLineRows.Count * Size);

            ClearFullLinesColumns();
            ClearFullLinesRows();
        }

        private void FullLineColumns(int fromColumn, int toColumnExclusive)
        {
            fullLineColumns.Clear();
            var from = Mathf.Max(0, fromColumn);
            var to = Mathf.Min(Size, toColumnExclusive);
            if (from >= to) return;
            for (var c = from; c < to; c++)
            {
                var isFullLine = true;
                for (var r = 0; r < Size; r++)
                {
                    if (data[r, c] != 2)
                    {
                        isFullLine = false;
                        break;
                    }
                }
                if (isFullLine)
                {
                    fullLineColumns.Add(c);
                }
            }
        }
        private void FullLineRows(int fromRow, int toRowExclusive)
        {
            fullLineRows.Clear();
            var from = Mathf.Max(0, fromRow);
            var to = Mathf.Min(Size, toRowExclusive);
            if (from >= to) return;
            for (var r = from; r < to; r++)
            {
                var isFullLine = true;
                for (var c = 0; c < Size; c++)
                {
                    if (data[r, c] != 2)
                    {
                        isFullLine = false;
                        break;
                    }
                }
                if (isFullLine)
                {
                    fullLineRows.Add(r);
                }
            }
        }
        private void ClearFullLinesColumns()
        {
            foreach (var c in fullLineColumns)
            {
                for (var r = 0; r < Size; r++)
                {
                    data[r, c] = 0;
                    cells[r, c].Hide();
                }
            }
        }
        private void ClearFullLinesRows()
        {
            foreach (var r in fullLineRows)
            {
                for (var c = 0; c < Size; c++)
                {
                    data[r, c] = 0;
                    cells[r, c].Hide();
                }
            }
        }
        private void Highlight(Vector2Int point, int polyominoColumns, int polyominoRows)
        {
            PredictFullLineColumns(point.x, point.x + polyominoColumns);
            PredictFullLineRows(point.y, point.y + polyominoRows);

            HighlightFullLinesColumns();
            HighlightFullLinesRows();
        }
        private void UnHighlight()
        {
            UnHighlightFullLinesColumns();
            UnHighlightFullLinesRows();
        }
        private void PredictFullLineColumns(int fromColumn, int toColumnExclusive)
        {
            fullLineColumns.Clear();
            var from = Mathf.Max(0, fromColumn);
            var to = Mathf.Min(Size, toColumnExclusive);
            if (from >= to) return;
            for (var c = from; c < to; c++)
            {
                var isFullLine = true;
                for (var r = 0; r < Size; r++)
                {
                    if (data[r, c] != 1 && data[r, c] != 2)
                    {
                        isFullLine = false;
                        break;
                    }
                }
                if (isFullLine)
                {
                    fullLineColumns.Add(c);
                }
            }
        }
        private void PredictFullLineRows(int fromRow, int toRowExclusive)
        {
            fullLineRows.Clear();
            var from = Mathf.Max(0, fromRow);
            var to = Mathf.Min(Size, toRowExclusive);
            if (from >= to) return;
            for (var r = from; r < to; ++r)
            {
                var isFullLine = true;
                for (var c = 0; c < Size; ++c)
                {
                    if (data[r, c] != 1 && data[r, c] != 2)
                    {
                        isFullLine = false;
                        break;
                    }
                }
                if (isFullLine)
                {
                    fullLineRows.Add(r);
                }
            }
        }
        private void HighlightFullLinesColumns()
        {
            foreach (var c in fullLineColumns)
            {
                for (var r = 0; r < Size; r++)
                {
                    if (data[r, c] == 2)
                    {
                        cells[r, c].Highlight();
                    }
                }
            }
        }
        private void HighlightFullLinesRows()
        {
            foreach (var r in fullLineRows)
            {
                for (var c = 0; c < Size; c++)
                {
                    if (data[r, c] == 2)
                    {
                        cells[r, c].Highlight();
                    }
                }
            }
        }
        private void UnHighlightFullLinesColumns()
        {
            foreach (var c in fullLineColumns)
            {
                for (var r = 0; r < Size; r++)
                {
                    if (data[r, c] == 2)
                    {
                        cells[r, c].Normal();
                    }
                }
            }
        }
        private void UnHighlightFullLinesRows()
        {
            foreach (var r in fullLineRows)
            {
                for (var c = 0; c < Size; c++)
                {
                    if (data[r, c] == 2)
                    {
                        cells[r, c].Normal();
                    }
                }
            }
        }
        public bool CheckPlace(int polyominoIndex)
        {
            var polyomino = Polyominos.Get(polyominoIndex);
            var polyominoRows = polyomino.GetLength(0);
            var polyominoColumns = polyomino.GetLength(1);

            for (var r = 0; r <= Size - polyominoRows; r++)
            {
                for (var c = 0; c <= Size - polyominoColumns; c++)
                {
                    if (CheckPlace(c, r, polyominoColumns, polyominoRows, polyomino) == true)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private bool CheckPlace(int column, int row, int polyominoColumns, int polyominoRows, int[,] polyomino)
        {
            for (var r = 0; r < polyominoRows; r++)
            {
                for (var c = 0; c < polyominoColumns; c++)
                {
                    if (polyomino[r, c] > 0 && data[row + r, column + c] == 2)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
        public void AddScore(int amount)
        {
            score += amount;
            if (score > bestScore)
            {
                bestScore = score;
                PlayerPrefs.SetInt("BestScore", bestScore);
            }
            scoreText.text = score.ToString();
            bestScoreText.text = bestScore.ToString();
        }
        public List<int> HighlightPolyominoColumns => highlightPolyominoColumns;
        public List<int> HighlightPolyominoRows => highlightPolyominoRows;
    }
}
