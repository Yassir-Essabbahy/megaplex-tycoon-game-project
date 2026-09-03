using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MegaPlexMania
{
    public class FoodCourtZone : ZoneBase
    {
        [Header("Food Court References")]
        [SerializeField] private Transform kitchenCounter;

        private Queue<CustomerAI> waitingForFood = new Queue<CustomerAI>();
        private List<CustomerAI> eatingCustomers = new List<CustomerAI>();
        
        private const float EATING_TIME = 3f;

        protected virtual void Awake()
        {
            zoneType = ZoneType.FoodCourt;
            if (capacity <= 0) capacity = 4;
            if (baseRevenue <= 0) baseRevenue = 15f;
        }

        public override void OnCustomerEnter(CustomerAI customer)
        {
            if (CurrentCustomers < Capacity)
            {
                currentCustomersList.Add(customer);
                waitingForFood.Enqueue(customer);
                
                // Assign to seat logic would go here
            }
        }

        public override void OnCustomerLeave(CustomerAI customer)
        {
            if (currentCustomersList.Contains(customer))
            {
                currentCustomersList.Remove(customer);
            }
            if (eatingCustomers.Contains(customer))
            {
                eatingCustomers.Remove(customer);
            }
        }

        public override string GetServiceType()
        {
            return "Food";
        }

        protected override int GetCapacityIncreasePerLevel()
        {
            return 2;
        }

        protected override float GetRevenueIncreasePerLevel()
        {
            return 5f; // Arbitrary scaling for revenue
        }

        public override void Interact(PlayerInteraction player)
        {
            base.Interact(player);
            
            if (IsOperational && waitingForFood.Count > 0)
            {
                // Player delivers food
                CustomerAI servedCustomer = waitingForFood.Dequeue();
                StartCoroutine(EatRoutine(servedCustomer));
                
                // Add revenue
                float revenue = CalculateCurrentRevenue();
                if (EconomyManager.Instance != null)
                    EconomyManager.Instance.AddMoney(revenue);
                
                if (TaskSystem.Instance != null)
                    TaskSystem.Instance.UpdateTaskProgress(TaskType.ServeCustomers);
            }
        }

        public override string GetInteractionPrompt()
        {
            string basePrompt = base.GetInteractionPrompt();
            if (!string.IsNullOrEmpty(basePrompt)) return basePrompt;

            if (waitingForFood.Count > 0)
            {
                return "Serve food!";
            }
            return "";
        }

        private IEnumerator EatRoutine(CustomerAI customer)
        {
            eatingCustomers.Add(customer);
            
            yield return new WaitForSeconds(EATING_TIME);
            
            eatingCustomers.Remove(customer);
            if (customer != null)
            {
                customer.ReceiveService();
            }
        }
    }
}
