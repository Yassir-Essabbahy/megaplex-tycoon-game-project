using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

namespace MegaPlexMania
{
    [System.Serializable]
    public class BuildableItem
    {
        public string itemName = "Attraction";
        public float cost = 200f;
        public Vector2Int sizeInCells = new Vector2Int(1, 1);
        public GameObject prefab;
        public string icon = "🏗️";
    }

    /// <summary>
    /// Interactive Grid Building System for Megaplex Mania.
    /// Toggle with [B] or Build Button. Supports Cinemachine camera transitions.
    /// </summary>
    public class MegaplexGridBuilder : MonoBehaviour
    {
        public static MegaplexGridBuilder Instance { get; private set; }

        [Header("Grid Configuration")]
        [SerializeField] private float cellSize = 2.0f;
        [SerializeField] private int gridRadius = 15;
        [SerializeField] private GameObject gridPlaneVisual;

        [Header("Cinemachine Cameras")]
        [SerializeField] private CinemachineCamera playerCamera;
        [SerializeField] private CinemachineCamera buildCamera;

        [Header("Buildable Catalog")]
        [SerializeField] private List<BuildableItem> catalog = new List<BuildableItem>();

        [Header("Ghost Preview Settings")]
        [SerializeField] private Material validGhostMaterial;
        [SerializeField] private Material invalidGhostMaterial;

        public bool IsInBuildMode { get; private set; } = false;
        public float CellSize => cellSize;
        public List<BuildableItem> Catalog => catalog;

        private BuildableItem currentItem;
        private GameObject ghostObj;
        private MeshRenderer[] ghostRenderers;
        private int currentRotation = 0; // 0, 90, 180, 270
        private HashSet<Vector2Int> occupiedCells = new HashSet<Vector2Int>();
        private Camera mainCamera;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            mainCamera = Camera.main;

            if (gridPlaneVisual != null) gridPlaneVisual.SetActive(false);
        }

        private void Start()
        {
            // Register any pre-placed objects in the scene into occupied cells
            RegisterPreExistingObjects();
        }

        private void Update()
        {
            // Toggle build mode with B key on keyboard
            if (Keyboard.current != null && Keyboard.current.bKey.wasPressedThisFrame)
            {
                ToggleBuildMode();
            }

            if (!IsInBuildMode) return;

            // Rotate preview with R key
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                RotateCurrentItem();
            }

            // Update ghost preview to follow mouse / touch on ground plane
            UpdateGhostPosition();

            // Click to place
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                TryPlaceCurrentItem();
            }
            // Cancel with right-click or Escape
            else if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame || (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame))
            {
                ClearSelectedItem();
            }
        }

        public void ToggleBuildMode()
        {
            if (IsInBuildMode) ExitBuildMode();
            else EnterBuildMode();
        }

        public void EnterBuildMode()
        {
            IsInBuildMode = true;

            // Switch Cinemachine Camera to top-down grid view!
            if (buildCamera != null) buildCamera.Priority.Value = 25;
            if (playerCamera != null) playerCamera.Priority.Value = 10;

            if (gridPlaneVisual != null) gridPlaneVisual.SetActive(true);

            // Notify UI
            var ui = FindAnyObjectByType<BuildMenuUI>();
            if (ui != null) ui.SetMenuVisible(true);

            Debug.Log("<color=#00FF88><b>[Megaplex] Entered Build Mode. Select an item to place on the grid!</b></color>");
        }

        public void ExitBuildMode()
        {
            IsInBuildMode = false;
            ClearSelectedItem();

            // Switch Cinemachine Camera back to player follow!
            if (buildCamera != null) buildCamera.Priority.Value = 0;
            if (playerCamera != null) playerCamera.Priority.Value = 10;

            if (gridPlaneVisual != null) gridPlaneVisual.SetActive(false);

            var ui = FindAnyObjectByType<BuildMenuUI>();
            if (ui != null) ui.SetMenuVisible(false);
        }

        public void SelectItemToBuild(int catalogIndex)
        {
            if (catalogIndex < 0 || catalogIndex >= catalog.Count) return;
            SelectItemToBuild(catalog[catalogIndex]);
        }

        public void SelectItemToBuild(BuildableItem item)
        {
            ClearSelectedItem();
            currentItem = item;

            if (item.prefab != null)
            {
                ghostObj = Instantiate(item.prefab);
                ghostObj.name = "Ghost_" + item.itemName;

                // Disable logic and colliders on ghost
                foreach (var col in ghostObj.GetComponentsInChildren<Collider>()) col.enabled = false;
                foreach (var mb in ghostObj.GetComponentsInChildren<MonoBehaviour>()) mb.enabled = false;

                ghostRenderers = ghostObj.GetComponentsInChildren<MeshRenderer>();
                SetGhostColor(true);
            }
        }

        public void RotateCurrentItem()
        {
            currentRotation = (currentRotation + 90) % 360;
            if (ghostObj != null)
            {
                ghostObj.transform.rotation = Quaternion.Euler(0, currentRotation, 0);
            }
        }

        public void ClearSelectedItem()
        {
            if (ghostObj != null)
            {
                Destroy(ghostObj);
                ghostObj = null;
                ghostRenderers = null;
            }
            currentItem = null;
        }

        private void UpdateGhostPosition()
        {
            if (ghostObj == null || currentItem == null || mainCamera == null) return;

            Vector2 screenPos = Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
            Ray ray = mainCamera.ScreenPointToRay(screenPos);
            Plane groundPlane = new Plane(Vector3.up, Vector3.zero);

            if (groundPlane.Raycast(ray, out float enter))
            {
                Vector3 worldHit = ray.GetPoint(enter);
                Vector2Int cell = WorldToGrid(worldHit);
                Vector3 snappedPos = GridToWorld(cell);

                ghostObj.transform.position = snappedPos;
                ghostObj.transform.rotation = Quaternion.Euler(0, currentRotation, 0);

                bool canAfford = EconomyManager.Instance == null || EconomyManager.Instance.CanAfford(currentItem.cost);
                bool canFit = CanFitAt(cell, currentItem.sizeInCells);

                SetGhostColor(canAfford && canFit);
            }
        }

        private void TryPlaceCurrentItem()
        {
            if (ghostObj == null || currentItem == null || mainCamera == null) return;

            Vector2 screenPos = Mouse.current.position.ReadValue();
            Ray ray = mainCamera.ScreenPointToRay(screenPos);
            Plane groundPlane = new Plane(Vector3.up, Vector3.zero);

            if (groundPlane.Raycast(ray, out float enter))
            {
                Vector3 worldHit = ray.GetPoint(enter);
                Vector2Int cell = WorldToGrid(worldHit);
                Vector3 snappedPos = GridToWorld(cell);

                bool canAfford = EconomyManager.Instance == null || EconomyManager.Instance.CanAfford(currentItem.cost);
                bool canFit = CanFitAt(cell, currentItem.sizeInCells);

                if (canAfford && canFit)
                {
                    // Spend Money
                    if (EconomyManager.Instance != null)
                    {
                        EconomyManager.Instance.SpendMoney(currentItem.cost);
                    }

                    // Instantiate Real Object
                    var placedObj = Instantiate(currentItem.prefab, snappedPos, Quaternion.Euler(0, currentRotation, 0));
                    placedObj.name = currentItem.itemName + "_" + cell.x + "_" + cell.y;

                    // Mark cells as occupied
                    MarkCells(cell, currentItem.sizeInCells, true);

                    Debug.Log($"<color=#00FF88><b>[Build] Successfully placed {currentItem.itemName} at {cell} for ${currentItem.cost}!</b></color>");
                }
            }
        }

        public Vector2Int WorldToGrid(Vector3 worldPos)
        {
            int x = Mathf.RoundToInt(worldPos.x / cellSize);
            int y = Mathf.RoundToInt(worldPos.z / cellSize);
            return new Vector2Int(x, y);
        }

        public Vector3 GridToWorld(Vector2Int gridCell)
        {
            return new Vector3(gridCell.x * cellSize, 0.05f, gridCell.y * cellSize);
        }

        private bool CanFitAt(Vector2Int cell, Vector2Int size)
        {
            for (int dx = 0; dx < size.x; dx++)
            {
                for (int dy = 0; dy < size.y; dy++)
                {
                    var checkCell = new Vector2Int(cell.x + dx, cell.y + dy);
                    if (occupiedCells.Contains(checkCell)) return false;
                }
            }
            return true;
        }

        private void MarkCells(Vector2Int cell, Vector2Int size, bool occupied)
        {
            for (int dx = 0; dx < size.x; dx++)
            {
                for (int dy = 0; dy < size.y; dy++)
                {
                    var c = new Vector2Int(cell.x + dx, cell.y + dy);
                    if (occupied) occupiedCells.Add(c);
                    else occupiedCells.Remove(c);
                }
            }
        }

        private void SetGhostColor(bool isValid)
        {
            Material mat = isValid ? validGhostMaterial : invalidGhostMaterial;
            if (ghostRenderers != null && mat != null)
            {
                foreach (var r in ghostRenderers)
                {
                    r.sharedMaterial = mat;
                }
            }
        }

        private void RegisterPreExistingObjects()
        {
            // Prevent placing directly on top of pre-placed Megaplex or spawn points
            occupiedCells.Add(new Vector2Int(0, -8));
            occupiedCells.Add(new Vector2Int(0, -7));
            occupiedCells.Add(new Vector2Int(0, -9));
        }
    }
}
