using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MegaPlexMania
{
    public interface IInteractable
    {
        void Interact(PlayerInteraction player);
        string GetInteractionPrompt();
        bool CanInteract();
    }

    /// <summary>
    /// Handles player interactions with world objects and carrying items.
    /// </summary>
    public class PlayerInteraction : MonoBehaviour
    {
        [Header("Interaction Settings")]
        [SerializeField] private float interactionRange = 2.5f;
        [SerializeField] private float checkInterval = 0.2f;
        [SerializeField] private LayerMask interactableLayer;
        
        [Header("Holding Settings")]
        [SerializeField] private Transform holdPosition;
        
        [Header("Input")]
        [SerializeField] private InputActionReference interactAction;

        public event Action<IInteractable> OnInteractableChanged;

        private IInteractable currentInteractable;
        private float checkTimer;

        // Held Item Properties
        public GameObject HeldItem { get; private set; }
        public bool IsCarrying => HeldItem != null;

        private void OnEnable()
        {
            if (interactAction != null)
            {
                interactAction.action.Enable();
                interactAction.action.performed += OnInteractInput;
            }
        }

        private void OnDisable()
        {
            if (interactAction != null)
            {
                interactAction.action.performed -= OnInteractInput;
                interactAction.action.Disable();
            }
        }

        public IInteractable CurrentInteractable => currentInteractable;

        private void Update()
        {
            checkTimer -= Time.deltaTime;
            if (checkTimer <= 0f)
            {
                CheckForInteractables();
                checkTimer = checkInterval;
            }

            // Fallback for keyboard interaction (E or Space)
            if (Keyboard.current != null && (Keyboard.current.eKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame))
            {
                TriggerInteract();
            }
        }

        private void CheckForInteractables()
        {
            int mask = interactableLayer.value == 0 ? ~0 : interactableLayer.value;
            Collider[] colliders = Physics.OverlapSphere(transform.position, interactionRange, mask);
            IInteractable closestInteractable = null;
            float closestDistance = float.MaxValue;

            foreach (var col in colliders)
            {
                // Don't interact with player itself
                if (col.transform == transform || col.transform.IsChildOf(transform)) continue;

                IInteractable interactable = col.GetComponentInParent<IInteractable>();
                if (interactable != null && interactable.CanInteract())
                {
                    float distance = Vector3.Distance(transform.position, col.transform.position);
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestInteractable = interactable;
                    }
                }
            }

            if (currentInteractable != closestInteractable)
            {
                currentInteractable = closestInteractable;
                OnInteractableChanged?.Invoke(currentInteractable);
            }
        }

        private void OnInteractInput(InputAction.CallbackContext context)
        {
            TriggerInteract();
        }

        /// <summary>
        /// Triggers interaction with the currently focused interactable object.
        /// Can be called directly by mobile UI buttons.
        /// </summary>
        public void TriggerInteract()
        {
            if (currentInteractable != null && currentInteractable.CanInteract())
            {
                currentInteractable.Interact(this);
            }
        }

        /// <summary>
        /// Picks up an item and attaches it to the player's hold position.
        /// </summary>
        public void PickUp(GameObject item)
        {
            if (IsCarrying) return;
            
            HeldItem = item;
            Transform targetParent = holdPosition != null ? holdPosition : transform;
            HeldItem.transform.SetParent(targetParent);
            HeldItem.transform.localPosition = Vector3.zero;
            HeldItem.transform.localRotation = Quaternion.identity;
            
            // Optionally disable physics on the held item so it stays attached
            var rb = HeldItem.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = true;
            
            var col = HeldItem.GetComponent<Collider>();
            if (col != null) col.enabled = false;
        }

        /// <summary>
        /// Drops the currently held item.
        /// </summary>
        public void Drop()
        {
            if (!IsCarrying) return;
            
            HeldItem.transform.SetParent(null);
            
            // Re-enable physics
            var rb = HeldItem.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = false;
            
            var col = HeldItem.GetComponent<Collider>();
            if (col != null) col.enabled = true;
            
            HeldItem = null;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, interactionRange);
        }
    }
}
