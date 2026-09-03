using System.Collections.Generic;
using UnityEngine;

namespace MegaPlexMania
{
    /// <summary>
    /// Automated Ticket Machine. Customers arrive, pay for admission, and receive movie tickets.
    /// </summary>
    public class TicketStation : MonoBehaviour
    {
        public static TicketStation Instance { get; private set; }

        [Header("Settings")]
        [SerializeField] private float ticketPrice = 25f;
        [SerializeField] private float processingTime = 1.2f;

        [Header("Transforms")]
        [SerializeField] private Transform customerQueuePoint;

        public float TicketPrice => ticketPrice;
        public Transform QueuePoint => customerQueuePoint != null ? customerQueuePoint : transform;

        private void Awake()
        {
            if (Instance == null) Instance = this;
        }

        /// <summary>
        /// Processes a customer purchasing a ticket and collects revenue.
        /// </summary>
        public float ProcessTicketPurchase()
        {
            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.AddMoney(ticketPrice);
            }

            return ticketPrice;
        }
    }
}
