using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MegaPlexMania
{
    public enum CinemaState
    {
        WaitingForAudience,
        ShowRunning,
        ShowEnded
    }

    public class CinemaZone : ZoneBase
    {
        [Header("Cinema Settings")]
        private CinemaState currentState = CinemaState.WaitingForAudience;
        
        private float showTimer = 0f;
        private const float SHOW_DURATION = 30f;
        private const float WAIT_DURATION = 30f; // 60s total cycle

        private Queue<CustomerAI> ticketQueue = new Queue<CustomerAI>();

        protected override void Update()
        {
            base.Update();
            
            if (!IsOperational) return;

            showTimer += Time.deltaTime;

            switch (currentState)
            {
                case CinemaState.WaitingForAudience:
                    if (showTimer >= WAIT_DURATION)
                    {
                        // Time to start the show, if tickets were torn
                        currentState = CinemaState.ShowRunning;
                        showTimer = 0f;
                    }
                    break;
                case CinemaState.ShowRunning:
                    if (showTimer >= SHOW_DURATION)
                    {
                        currentState = CinemaState.ShowEnded;
                        showTimer = 0f;
                    }
                    break;
                case CinemaState.ShowEnded:
                    // Kick out customers
                    ClearAudience();
                    currentState = CinemaState.WaitingForAudience;
                    break;
            }
        }

        public override void OnCustomerEnter(CustomerAI customer)
        {
            if (currentState == CinemaState.WaitingForAudience && ticketQueue.Count < Capacity)
            {
                ticketQueue.Enqueue(customer);
            }
        }

        public override void OnCustomerLeave(CustomerAI customer)
        {
            if (currentCustomersList.Contains(customer))
            {
                currentCustomersList.Remove(customer);
            }
        }

        public override string GetServiceType()
        {
            return "Movie";
        }

        protected override int GetCapacityIncreasePerLevel()
        {
            return 4;
        }

        protected override float GetRevenueIncreasePerLevel()
        {
            return 10f;
        }

        public override void Interact(PlayerInteraction player)
        {
            base.Interact(player);
            
            if (!IsOperational) return;

            if (currentState == CinemaState.WaitingForAudience && ticketQueue.Count > 0)
            {
                while (ticketQueue.Count > 0 && currentCustomersList.Count < Capacity)
                {
                    CustomerAI admittedCustomer = ticketQueue.Dequeue();
                    currentCustomersList.Add(admittedCustomer);
                    
                    float revenue = CalculateCurrentRevenue();
                    if (EconomyManager.Instance != null)
                        EconomyManager.Instance.AddMoney(revenue);
                }
                
                if (TaskSystem.Instance != null)
                    TaskSystem.Instance.UpdateTaskProgress(TaskType.ServeCustomers);
            }
        }

        public override string GetInteractionPrompt()
        {
            string basePrompt = base.GetInteractionPrompt();
            if (!string.IsNullOrEmpty(basePrompt)) return basePrompt;

            if (currentState == CinemaState.WaitingForAudience && ticketQueue.Count > 0)
            {
                return "Tear Tickets";
            }
            return "";
        }

        private void ClearAudience()
        {
            // Copy list to avoid modification during iteration
            List<CustomerAI> customersToLeave = new List<CustomerAI>(currentCustomersList);
            foreach (var customer in customersToLeave)
            {
                OnCustomerLeave(customer);
            }
        }
    }
}
