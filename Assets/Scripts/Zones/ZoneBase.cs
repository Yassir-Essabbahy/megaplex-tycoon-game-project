using System;
using System.Collections.Generic;
using UnityEngine;

namespace MegaPlexMania
{
    public enum ZoneType
    {
        FoodCourt,
        Arcade,
        Cinema
    }

    public abstract class ZoneBase : MonoBehaviour, IInteractable
    {
        [Header("Zone Stats")]
        [SerializeField] protected ZoneType zoneType;
        [SerializeField] protected int level = 1;
        [SerializeField] protected int capacity = 4;
        [SerializeField] protected float condition = 100f;
        [SerializeField] protected float baseRevenue = 15f;

        [Header("Grid Info")]
        [SerializeField] private Vector2Int gridPosition;

        [Header("Transforms")]
        [SerializeField] protected List<Transform> customerSlots = new List<Transform>();
        
        protected List<CustomerAI> currentCustomersList = new List<CustomerAI>();

        public ZoneType Type => zoneType;
        public int Level => level;
        public int Capacity => capacity;
        public int CurrentCustomers => currentCustomersList.Count;
        public float Condition => condition;
        public float BaseRevenue => baseRevenue;
        public bool IsOperational => condition >= 20f;
        public Vector2Int GridPosition => gridPosition;
        public List<Transform> CustomerSlots => customerSlots;

        public event Action<ZoneBase> OnZoneUpgraded;
        public event Action<ZoneBase> OnZoneBroken;
        public event Action<ZoneBase> OnZoneRepaired;

        private bool wasBroken = false;

        protected virtual void Update()
        {
            if (condition > 0)
            {
                condition -= 0.5f * Time.deltaTime;
                condition = Mathf.Clamp(condition, 0f, 100f);

                if (!IsOperational && !wasBroken)
                {
                    wasBroken = true;
                    OnZoneBroken?.Invoke(this);
                }
            }
        }

        public abstract void OnCustomerEnter(CustomerAI customer);
        public abstract void OnCustomerLeave(CustomerAI customer);
        public abstract string GetServiceType();

        public virtual void Repair(float amount)
        {
            condition += amount;
            condition = Mathf.Clamp(condition, 0f, 100f);

            if (IsOperational && wasBroken)
            {
                wasBroken = false;
                OnZoneRepaired?.Invoke(this);
            }
        }

        public virtual void Upgrade()
        {
            if (level < 5)
            {
                level++;
                capacity += GetCapacityIncreasePerLevel();
                baseRevenue += GetRevenueIncreasePerLevel();
                condition = 100f;
                wasBroken = false;
                OnZoneUpgraded?.Invoke(this);
                OnZoneRepaired?.Invoke(this);
            }
        }

        public float CalculateCurrentRevenue()
        {
            return baseRevenue * level * (condition / 100f);
        }

        public virtual void Interact(PlayerInteraction player)
        {
            if (!IsOperational)
            {
                Repair(100f);
            }
        }

        public virtual string GetInteractionPrompt()
        {
            if (!IsOperational)
            {
                return "Repair Zone";
            }
            return "";
        }

        public virtual bool CanInteract()
        {
            return !IsOperational || CurrentCustomers > 0;
        }

        public void Initialize(Vector2Int position)
        {
            gridPosition = position;
        }

        protected abstract int GetCapacityIncreasePerLevel();
        protected abstract float GetRevenueIncreasePerLevel();
    }
}
