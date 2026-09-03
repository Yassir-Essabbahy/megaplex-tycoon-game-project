using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MegaPlexMania
{
    /// <summary>
    /// Spawns customers once the Ticket Machine is purchased.
    /// Starts at a low rate and scales with expansions.
    /// </summary>
    public class CustomerSpawner : MonoBehaviour
    {
        public static CustomerSpawner Instance { get; private set; }

        [Header("References")]
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private CustomerAI customerPrefab;

        [Header("Spawn Settings")]
        [SerializeField] private float baseSpawnInterval = 6.5f;
        [SerializeField] private int maxCustomers = 15;

        private List<CustomerAI> activeCustomers = new List<CustomerAI>();
        private Coroutine spawnCoroutine;
        private float spawnRateMultiplier = 1f;

        public int CustomerCount => activeCustomers.Count;

        private void Awake()
        {
            if (Instance == null) Instance = this;
        }

        private void Start()
        {
            CustomerAI.OnCustomerLeft += HandleCustomerLeft;
            spawnCoroutine = StartCoroutine(SpawnLoop());
        }

        private void OnDestroy()
        {
            CustomerAI.OnCustomerLeft -= HandleCustomerLeft;
            if (spawnCoroutine != null) StopCoroutine(spawnCoroutine);
        }

        private IEnumerator SpawnLoop()
        {
            while (true)
            {
                // Only spawn if Ticket Machine has been bought and is active!
                bool canSpawn = TicketStation.Instance != null && TicketStation.Instance.gameObject.activeInHierarchy;

                if (canSpawn && activeCustomers.Count < maxCustomers)
                {
                    SpawnOneCustomer();
                }

                float waitTime = Mathf.Max(2.5f, baseSpawnInterval / spawnRateMultiplier);
                yield return new WaitForSeconds(waitTime);
            }
        }

        private void SpawnOneCustomer()
        {
            if (customerPrefab == null || spawnPoint == null) return;

            var customer = Instantiate(customerPrefab, spawnPoint.position, spawnPoint.rotation);
            activeCustomers.Add(customer);
            customer.Initialize(spawnPoint.position);
        }

        private void HandleCustomerLeft(CustomerAI customer)
        {
            if (activeCustomers.Contains(customer))
            {
                activeCustomers.Remove(customer);
            }
        }

        /// <summary>
        /// Call to increase customer arrival frequency when unlocking expansions or upgrades.
        /// </summary>
        public void IncreaseSpawnRate(float multiplierBonus)
        {
            spawnRateMultiplier += multiplierBonus;
        }
    }
}
