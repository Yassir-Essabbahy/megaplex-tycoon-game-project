using System;
using UnityEngine;

namespace MegaPlexMania
{
    public enum CellState
    {
        Empty,
        Walkway,
        Occupied
    }

    /// <summary>
    /// Manages the 2D grid for building placement.
    /// </summary>
    public class GridSystem : MonoBehaviour
    {
        public static GridSystem Instance { get; private set; }

        [SerializeField] private int _gridWidth = 20;
        [SerializeField] private int _gridHeight = 20;
        [SerializeField] private float _cellSize = 4f;
        [SerializeField] private bool _showDebugGrid = true;

        private CellState[,] _grid;

        private readonly Vector2Int _foodCourtSize = new Vector2Int(3, 3);
        private readonly Vector2Int _arcadeSize = new Vector2Int(3, 2);
        private readonly Vector2Int _cinemaSize = new Vector2Int(4, 3);

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                InitializeGrid();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void InitializeGrid()
        {
            _grid = new CellState[_gridWidth, _gridHeight];

            // Initialize border cells and entrance area (example logic)
            for (int x = 0; x < _gridWidth; x++)
            {
                for (int y = 0; y < _gridHeight; y++)
                {
                    if (x == 0 || x == _gridWidth - 1 || y == 0 || y == _gridHeight - 1)
                    {
                        // Example: outer border could be walkway or just occupied to prevent building
                        _grid[x, y] = CellState.Empty;
                    }
                    else
                    {
                        _grid[x, y] = CellState.Empty;
                    }
                }
            }

            // Set up entrance area (e.g., bottom middle)
            int entranceWidth = 4;
            int startX = (_gridWidth - entranceWidth) / 2;
            for (int x = startX; x < startX + entranceWidth; x++)
            {
                _grid[x, 0] = CellState.Walkway;
                _grid[x, 1] = CellState.Walkway;
            }
        }

        /// <summary>
        /// Checks if a zone can be placed at the given grid position (bottom-left corner).
        /// </summary>
        public bool CanPlaceZone(ZoneType type, Vector2Int position)
        {
            Vector2Int size = GetZoneSize(type);

            for (int x = 0; x < size.x; x++)
            {
                for (int y = 0; y < size.y; y++)
                {
                    Vector2Int checkPos = new Vector2Int(position.x + x, position.y + y);
                    if (!IsValidPosition(checkPos) || _grid[checkPos.x, checkPos.y] != CellState.Empty)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// Marks the cells occupied by the zone.
        /// </summary>
        public void PlaceZone(ZoneType type, Vector2Int position)
        {
            if (!CanPlaceZone(type, position)) return;

            Vector2Int size = GetZoneSize(type);
            for (int x = 0; x < size.x; x++)
            {
                for (int y = 0; y < size.y; y++)
                {
                    _grid[position.x + x, position.y + y] = CellState.Occupied;
                }
            }
        }

        /// <summary>
        /// Clears the cells occupied by the zone.
        /// </summary>
        public void RemoveZone(ZoneType type, Vector2Int position)
        {
            Vector2Int size = GetZoneSize(type);
            for (int x = 0; x < size.x; x++)
            {
                for (int y = 0; y < size.y; y++)
                {
                    Vector2Int checkPos = new Vector2Int(position.x + x, position.y + y);
                    if (IsValidPosition(checkPos))
                    {
                        _grid[checkPos.x, checkPos.y] = CellState.Empty;
                    }
                }
            }
        }

        /// <summary>
        /// Converts a grid coordinate to world position (bottom-left corner of the cell).
        /// To get center of zone, offset by size / 2.
        /// </summary>
        public Vector3 GridToWorld(Vector2Int gridPos)
        {
            // Center of the grid is roughly at world origin, or bottom-left at origin
            // Let's assume bottom-left is at origin (0, 0, 0)
            return new Vector3(gridPos.x * _cellSize, 0, gridPos.y * _cellSize);
        }

        /// <summary>
        /// Returns the world position for the center of a zone placed at gridPos.
        /// </summary>
        public Vector3 GetZoneCenterWorldPosition(ZoneType type, Vector2Int gridPos)
        {
            Vector2Int size = GetZoneSize(type);
            Vector3 basePos = GridToWorld(gridPos);
            basePos.x += (size.x * _cellSize) / 2f;
            basePos.z += (size.y * _cellSize) / 2f;
            return basePos;
        }

        /// <summary>
        /// Converts a world position to grid coordinates.
        /// </summary>
        public Vector2Int WorldToGrid(Vector3 worldPos)
        {
            int x = Mathf.FloorToInt(worldPos.x / _cellSize);
            int y = Mathf.FloorToInt(worldPos.z / _cellSize);
            return new Vector2Int(x, y);
        }

        /// <summary>
        /// Returns the dimensions of a zone in grid cells.
        /// </summary>
        public Vector2Int GetZoneSize(ZoneType type)
        {
            switch (type)
            {
                case ZoneType.FoodCourt: return _foodCourtSize;
                case ZoneType.Arcade: return _arcadeSize;
                case ZoneType.Cinema: return _cinemaSize;
                default: return Vector2Int.one;
            }
        }

        /// <summary>
        /// Checks if the grid position is within bounds.
        /// </summary>
        public bool IsValidPosition(Vector2Int pos)
        {
            return pos.x >= 0 && pos.x < _gridWidth && pos.y >= 0 && pos.y < _gridHeight;
        }

        /// <summary>
        /// Returns the current grid state for saving.
        /// </summary>
        public CellState[] GetGridState()
        {
            CellState[] state = new CellState[_gridWidth * _gridHeight];
            for (int x = 0; x < _gridWidth; x++)
            {
                for (int y = 0; y < _gridHeight; y++)
                {
                    state[x + y * _gridWidth] = _grid[x, y];
                }
            }
            return state;
        }

        /// <summary>
        /// Restores the grid state from loaded data.
        /// </summary>
        public void SetGridState(CellState[] state)
        {
            if (state == null || state.Length != _gridWidth * _gridHeight) return;

            for (int x = 0; x < _gridWidth; x++)
            {
                for (int y = 0; y < _gridHeight; y++)
                {
                    _grid[x, y] = state[x + y * _gridWidth];
                }
            }
        }

        private void OnDrawGizmos()
        {
            if (!_showDebugGrid) return;

            Gizmos.color = Color.gray;
            for (int x = 0; x <= _gridWidth; x++)
            {
                Gizmos.DrawLine(new Vector3(x * _cellSize, 0, 0), new Vector3(x * _cellSize, 0, _gridHeight * _cellSize));
            }
            for (int y = 0; y <= _gridHeight; y++)
            {
                Gizmos.DrawLine(new Vector3(0, 0, y * _cellSize), new Vector3(_gridWidth * _cellSize, 0, y * _cellSize));
            }

            if (Application.isPlaying && _grid != null)
            {
                for (int x = 0; x < _gridWidth; x++)
                {
                    for (int y = 0; y < _gridHeight; y++)
                    {
                        if (_grid[x, y] == CellState.Occupied)
                        {
                            Gizmos.color = new Color(1, 0, 0, 0.3f);
                            Vector3 center = new Vector3(x * _cellSize + _cellSize / 2, 0, y * _cellSize + _cellSize / 2);
                            Gizmos.DrawCube(center, new Vector3(_cellSize, 0.1f, _cellSize));
                        }
                        else if (_grid[x, y] == CellState.Walkway)
                        {
                            Gizmos.color = new Color(0, 0, 1, 0.3f);
                            Vector3 center = new Vector3(x * _cellSize + _cellSize / 2, 0, y * _cellSize + _cellSize / 2);
                            Gizmos.DrawCube(center, new Vector3(_cellSize, 0.1f, _cellSize));
                        }
                    }
                }
            }
        }
    }
}
