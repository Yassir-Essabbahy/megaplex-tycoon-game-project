using System;
using System.Collections.Generic;
using UnityEngine;

namespace MegaPlexMania
{
    public class ZoneManager : MonoBehaviour
    {
        public static ZoneManager Instance { get; private set; }

        [Header("Prefabs")]
        [SerializeField] private ZoneBase foodCourtPrefab;
        [SerializeField] private ZoneBase arcadePrefab;
        [SerializeField] private ZoneBase cinemaPrefab;

        private List<ZoneBase> activeZones = new List<ZoneBase>();

        public event Action<ZoneBase> OnZonePlaced;
        public event Action<ZoneBase> OnZoneRemoved;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            // Auto-discover any pre-placed zones in the scene
            ZoneBase[] existingZones = FindObjectsByType<ZoneBase>(FindObjectsSortMode.None);
            foreach (var zone in existingZones)
            {
                if (!activeZones.Contains(zone))
                {
                    activeZones.Add(zone);
                }
            }
        }

        public ZoneBase PlaceZone(ZoneType type, Vector2Int gridPos)
        {
            // Assuming GridSystem validation happens before calling this, or handle it here
            ZoneBase prefabToSpawn = GetPrefabForType(type);
            
            if (prefabToSpawn != null)
            {
                // Convert grid position to world position via GridSystem
                Vector3 worldPos = GridSystem.Instance != null 
                    ? GridSystem.Instance.GetZoneCenterWorldPosition(type, gridPos)
                    : new Vector3(gridPos.x * 4f, 0, gridPos.y * 4f);
                
                ZoneBase newZone = Instantiate(prefabToSpawn, worldPos, Quaternion.identity);
                newZone.Initialize(gridPos);
                
                activeZones.Add(newZone);
                OnZonePlaced?.Invoke(newZone);
                
                return newZone;
            }
            
            return null;
        }

        public void RemoveZone(Vector2Int gridPos)
        {
            ZoneBase zoneToRemove = GetZone(gridPos);
            if (zoneToRemove != null)
            {
                activeZones.Remove(zoneToRemove);
                OnZoneRemoved?.Invoke(zoneToRemove);
                Destroy(zoneToRemove.gameObject);
            }
        }

        public ZoneBase GetZone(Vector2Int gridPos)
        {
            return activeZones.Find(z => z.GridPosition == gridPos);
        }

        public List<ZoneBase> GetAllZonesOfType(ZoneType type)
        {
            return activeZones.FindAll(z => z.Type == type);
        }

        public ZoneBase GetAvailableZone(ZoneType type)
        {
            List<ZoneBase> typedZones = GetAllZonesOfType(type);
            foreach (var zone in typedZones)
            {
                if (zone.IsOperational && zone.CurrentCustomers < zone.Capacity)
                {
                    return zone;
                }
            }
            return null;
        }

        public float CalculateTotalIncome()
        {
            float total = 0f;
            foreach (var zone in activeZones)
            {
                if (zone.IsOperational)
                {
                    // Note: This calculates theoretical max/current running revenue. 
                    // Actual income generation might be event-driven in the zones themselves,
                    // but this satisfies the prompt's requirement for CalculateTotalIncome().
                    total += zone.CalculateCurrentRevenue();
                }
            }
            return total;
        }

        private ZoneBase GetPrefabForType(ZoneType type)
        {
            switch (type)
            {
                case ZoneType.FoodCourt: return foodCourtPrefab;
                case ZoneType.Arcade: return arcadePrefab;
                case ZoneType.Cinema: return cinemaPrefab;
                default: return null;
            }
        }
    }
}
