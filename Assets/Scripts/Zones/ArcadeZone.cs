using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MegaPlexMania
{
    public class ArcadeZone : ZoneBase
    {
        [System.Serializable]
        public class ArcadeMachine
        {
            public Transform slot;
            public bool isBroken;
            public CustomerAI currentCustomer;
        }

        [Header("Arcade References")]
        [SerializeField] private List<ArcadeMachine> machines = new List<ArcadeMachine>();

        private float breakCheckTimer = 0f;
        private const float BREAK_CHECK_INTERVAL = 60f; // 1 minute
        private const float BREAK_CHANCE = 0.05f; // 5%

        protected virtual void Awake()
        {
            zoneType = ZoneType.Arcade;
            if (capacity <= 0) capacity = 2;
            if (baseRevenue <= 0) baseRevenue = 10f;

            if (machines.Count == 0)
            {
                // Auto-discover child cabinets or create slots
                for (int i = 0; i < capacity; i++)
                {
                    machines.Add(new ArcadeMachine
                    {
                        slot = transform,
                        isBroken = false,
                        currentCustomer = null
                    });
                }
            }
        }

        protected override void Update()
        {
            base.Update();

            if (!IsOperational) return;

            breakCheckTimer += Time.deltaTime;
            if (breakCheckTimer >= BREAK_CHECK_INTERVAL)
            {
                breakCheckTimer = 0f;
                CheckMachineBreakages();
            }
        }

        private void CheckMachineBreakages()
        {
            foreach (var machine in machines)
            {
                if (!machine.isBroken && Random.value <= BREAK_CHANCE)
                {
                    machine.isBroken = true;
                    // In a full game, show wrench icon here
                    if (machine.currentCustomer != null)
                    {
                        // Kick out customer if machine breaks
                        OnCustomerLeave(machine.currentCustomer);
                    }
                }
            }
        }

        public override void OnCustomerEnter(CustomerAI customer)
        {
            if (CurrentCustomers < Capacity)
            {
                ArcadeMachine availableMachine = machines.Find(m => !m.isBroken && m.currentCustomer == null);
                if (availableMachine != null)
                {
                    currentCustomersList.Add(customer);
                    availableMachine.currentCustomer = customer;
                    StartCoroutine(PlayRoutine(availableMachine, customer));
                }
            }
        }

        public override void OnCustomerLeave(CustomerAI customer)
        {
            if (currentCustomersList.Contains(customer))
            {
                currentCustomersList.Remove(customer);
            }

            ArcadeMachine machine = machines.Find(m => m.currentCustomer == customer);
            if (machine != null)
            {
                machine.currentCustomer = null;
            }
        }

        public override string GetServiceType()
        {
            return "Arcade Play";
        }

        protected override int GetCapacityIncreasePerLevel()
        {
            return 1;
        }

        protected override float GetRevenueIncreasePerLevel()
        {
            return 2.5f;
        }

        private IEnumerator PlayRoutine(ArcadeMachine machine, CustomerAI customer)
        {
            float playDuration = Random.Range(5f, 15f);
            yield return new WaitForSeconds(playDuration);
            
            if (machine.currentCustomer == customer && !machine.isBroken)
            {
                float revenue = CalculateCurrentRevenue();
                if (EconomyManager.Instance != null)
                    EconomyManager.Instance.AddMoney(revenue);
                
                OnCustomerLeave(customer);
                if (customer != null)
                {
                    customer.ReceiveService();
                }
            }
        }

        private float repairInteractionTimer = 0f;
        
        public override void Interact(PlayerInteraction player)
        {
            base.Interact(player);
            
            if (!IsOperational) return;

            ArcadeMachine brokenMachine = machines.Find(m => m.isBroken);
            if (brokenMachine != null)
            {
                brokenMachine.isBroken = false;
                
                if (TaskSystem.Instance != null)
                    TaskSystem.Instance.UpdateTaskProgress(TaskType.FixMachines);
            }
        }

        public override string GetInteractionPrompt()
        {
            string basePrompt = base.GetInteractionPrompt();
            if (!string.IsNullOrEmpty(basePrompt)) return basePrompt;

            if (machines.Exists(m => m.isBroken))
            {
                return "Repair Machine";
            }
            return "";
        }
    }
}
