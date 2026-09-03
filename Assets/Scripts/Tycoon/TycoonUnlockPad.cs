using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using TMPro;

namespace MegaPlexMania
{
    /// <summary>
    /// Configurable Tycoon Unlock / Expansion Pad.
    /// Step on the pad to spend cash and unlock rooms, machines, and attractions!
    /// Uses both distance checking and triggers for 100% reliable detection.
    /// </summary>
    public class TycoonUnlockPad : MonoBehaviour
    {
        [Header("Expansion Info")]
        [SerializeField] private string padName = "New Expansion";
        [SerializeField] private float cost = 500f;
        [SerializeField] private string icon = "✨";

        [Header("What Gets Unlocked")]
        [Tooltip("The GameObject/Building/Machine to activate when bought.")]
        [SerializeField] private GameObject targetToUnlock;

        [Header("Progression Flow")]
        [Tooltip("Optional: This pad will stay hidden until the prerequisite pad is bought.")]
        [SerializeField] private TycoonUnlockPad prerequisitePad;
        [Tooltip("Pads to reveal once this pad is purchased.")]
        [SerializeField] private List<TycoonUnlockPad> nextPadsToEnable = new List<TycoonUnlockPad>();

        [Header("Detection Settings")]
        [SerializeField] private float detectionRadius = 1.8f;
        [SerializeField] private float purchaseDelay = 0.15f;

        [Header("Visual References")]
        [SerializeField] private TextMeshPro labelText;
        [SerializeField] private Renderer padRenderer;
        [SerializeField] private Color normalColor = new Color(0f, 0.85f, 0.4f, 0.85f);
        [SerializeField] private Color cantAffordColor = new Color(0.85f, 0.2f, 0.2f, 0.85f);

        [Header("Custom Events")]
        public UnityEvent OnUnlocked;

        public bool IsUnlocked { get; private set; } = false;

        private float purchaseTimer = 0f;
        private bool isPlayerStandingOnPad = false;
        private Transform playerTransform;

        public string PadName => padName;
        public float Cost => cost;

        private void Start()
        {
            // If there is a prerequisite pad that is not yet unlocked, hide this pad
            if (prerequisitePad != null && !prerequisitePad.IsUnlocked)
            {
                gameObject.SetActive(false);
            }
            else
            {
                if (targetToUnlock != null && IsUnlocked)
                {
                    targetToUnlock.SetActive(true);
                    gameObject.SetActive(false);
                }
                else if (targetToUnlock != null)
                {
                    targetToUnlock.SetActive(false);
                }
            }

            UpdateLabel();
        }

        private void Update()
        {
            if (IsUnlocked) return;

            UpdateLabel();
            CheckPlayerProximity();

            if (isPlayerStandingOnPad)
            {
                purchaseTimer += Time.deltaTime;
                if (purchaseTimer >= purchaseDelay)
                {
                    TryPurchase();
                    purchaseTimer = 0f;
                }
            }
            else
            {
                purchaseTimer = 0f;
            }
        }

        private void CheckPlayerProximity()
        {
            if (playerTransform == null)
            {
                var player = FindAnyObjectByType<PlayerController>();
                if (player != null) playerTransform = player.transform;
            }

            if (playerTransform != null)
            {
                Vector3 playerPosFlat = new Vector3(playerTransform.position.x, 0, playerTransform.position.z);
                Vector3 padPosFlat = new Vector3(transform.position.x, 0, transform.position.z);

                if (Vector3.Distance(playerPosFlat, padPosFlat) <= detectionRadius)
                {
                    isPlayerStandingOnPad = true;
                    return;
                }
            }

            // If not within distance, let trigger stay as secondary check
        }

        private void OnTriggerEnter(Collider other)
        {
            if (IsUnlocked) return;
            if (other.CompareTag("Player") || other.GetComponent<PlayerController>() != null)
            {
                isPlayerStandingOnPad = true;
            }
        }

        private void OnTriggerStay(Collider other)
        {
            if (IsUnlocked) return;
            if (other.CompareTag("Player") || other.GetComponent<PlayerController>() != null)
            {
                isPlayerStandingOnPad = true;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player") || other.GetComponent<PlayerController>() != null)
            {
                isPlayerStandingOnPad = false;
                purchaseTimer = 0f;
            }
        }

        /// <summary>
        /// Attempts to purchase the expansion with current money.
        /// </summary>
        public bool TryPurchase()
        {
            if (IsUnlocked) return false;

            if (EconomyManager.Instance != null && EconomyManager.Instance.CanAfford(cost))
            {
                EconomyManager.Instance.SpendMoney(cost);
                Unlock();
                return true;
            }

            return false;
        }

        /// <summary>
        /// Unlocks the target object and enables the next pads in sequence.
        /// </summary>
        public void Unlock()
        {
            IsUnlocked = true;

            // Enable the unlocked building / attraction
            if (targetToUnlock != null)
            {
                targetToUnlock.SetActive(true);
            }

            // Reveal next pads in the tycoon progression line
            foreach (var nextPad in nextPadsToEnable)
            {
                if (nextPad != null && !nextPad.IsUnlocked)
                {
                    nextPad.gameObject.SetActive(true);
                }
            }

            OnUnlocked?.Invoke();

            // Hide this pad now that it is bought
            gameObject.SetActive(false);

            Debug.Log($"<color=#00FF88><b>[Tycoon] Unlocked: {padName} for ${cost:N0}!</b></color>");
        }

        private void UpdateLabel()
        {
            if (labelText == null) return;

            bool canAfford = EconomyManager.Instance == null || EconomyManager.Instance.CanAfford(cost);
            string colorHex = canAfford ? "#00FF88" : "#FF5555";

            labelText.text = $"{icon} <b>{padName}</b>\n<color={colorHex}>${cost:N0}</color>";

            if (padRenderer != null)
            {
                padRenderer.material.color = canAfford ? normalColor : cantAffordColor;
            }
        }
    }
}
