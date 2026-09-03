using UnityEngine;

namespace MegaPlexMania
{
    /// <summary>
    /// Handles the visual preview (ghost) of a zone during placement in build mode.
    /// </summary>
    public class ZonePlacer : MonoBehaviour
    {
        [Header("Materials")]
        [SerializeField] private Material _validPlacementMaterial;
        [SerializeField] private Material _invalidPlacementMaterial;
        
        [Header("Zone Prefabs")]
        [SerializeField] private GameObject _foodCourtPrefab;
        [SerializeField] private GameObject _arcadePrefab;
        [SerializeField] private GameObject _cinemaPrefab;

        public bool IsPlacing { get; private set; }
        
        private ZoneType _currentZoneType;
        private GameObject _ghostPreview;
        private MeshRenderer[] _ghostRenderers;

        /// <summary>
        /// Begins the placement process, creating the ghost preview.
        /// </summary>
        public void StartPlacement(ZoneType type)
        {
            CancelPlacement();

            IsPlacing = true;
            _currentZoneType = type;
            
            GameObject prefabToSpawn = GetPrefabForZone(type);
            if (prefabToSpawn != null)
            {
                _ghostPreview = Instantiate(prefabToSpawn);
                
                // Disable collisions and logic on the ghost
                Collider[] colliders = _ghostPreview.GetComponentsInChildren<Collider>();
                foreach (var col in colliders) col.enabled = false;
                
                MonoBehaviour[] scripts = _ghostPreview.GetComponentsInChildren<MonoBehaviour>();
                foreach (var script in scripts) script.enabled = false;

                _ghostRenderers = _ghostPreview.GetComponentsInChildren<MeshRenderer>();
            }
        }

        /// <summary>
        /// Attempts to move the preview and place if valid.
        /// Called by BuildModeController when user clicks/taps.
        /// </summary>
        public void TryPlaceAt(Vector2Int gridPos)
        {
            if (!IsPlacing || _ghostPreview == null) return;

            UpdateGhostPosition(gridPos);

            bool isValid = GridSystem.Instance.CanPlaceZone(_currentZoneType, gridPos);
            UpdateGhostMaterial(isValid);

            if (isValid)
            {
                ConfirmPlacement(gridPos);
            }
        }

        private void UpdateGhostPosition(Vector2Int gridPos)
        {
            Vector3 worldPos = GridSystem.Instance.GetZoneCenterWorldPosition(_currentZoneType, gridPos);
            _ghostPreview.transform.position = worldPos;
        }

        private void UpdateGhostMaterial(bool isValid)
        {
            Material targetMat = isValid ? _validPlacementMaterial : _invalidPlacementMaterial;

            if (_ghostRenderers != null && targetMat != null)
            {
                foreach (var renderer in _ghostRenderers)
                {
                    renderer.sharedMaterial = targetMat;
                }
            }
        }

        private void ConfirmPlacement(Vector2Int gridPos)
        {
            float cost = GetZoneCost(_currentZoneType);
            BuildModeController.Instance.ConfirmPlacement(_currentZoneType, gridPos, cost);
            
            CancelPlacement(); 
        }
        
        private float GetZoneCost(ZoneType type)
        {
            switch (type)
            {
                case ZoneType.FoodCourt: return 200f;
                case ZoneType.Arcade: return 500f;
                case ZoneType.Cinema: return 2000f;
                default: return 100f;
            }
        }

        public void CancelPlacement()
        {
            if (!IsPlacing) return;
            IsPlacing = false;
            
            if (_ghostPreview != null)
            {
                Destroy(_ghostPreview);
                _ghostPreview = null;
                _ghostRenderers = null;
            }
        }

        private GameObject GetPrefabForZone(ZoneType type)
        {
            switch (type)
            {
                case ZoneType.FoodCourt: return _foodCourtPrefab;
                case ZoneType.Arcade: return _arcadePrefab;
                case ZoneType.Cinema: return _cinemaPrefab;
                default: return null;
            }
        }
    }
}
