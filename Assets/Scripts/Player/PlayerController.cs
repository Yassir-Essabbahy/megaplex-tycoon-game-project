using UnityEngine;
using UnityEngine.InputSystem;

namespace MegaPlexMania
{
    /// <summary>
    /// Handles player movement, gravity, and camera follow for the mobile character.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float movementSpeed = 5f;
        [SerializeField] private float rotationSpeed = 10f;
        [SerializeField] private float gravity = -9.81f;
        
        [Header("Input")]
        [SerializeField] private InputActionReference moveAction;
        
        [Header("Camera")]
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Vector3 cameraOffset = new Vector3(0, 5, -5);
        [SerializeField] private float cameraSmoothSpeed = 5f;
        
        [Header("Animation")]
        [SerializeField] private Animator animator;
        [SerializeField] private string speedAnimParam = "Speed";
        
        private CharacterController characterController;
        private Vector3 velocity;
        private Vector2 externalInput;

        /// <summary>
        /// Allows mobile virtual joysticks to pass directional input directly.
        /// </summary>
        public void SetExternalInput(Vector2 input)
        {
            externalInput = Vector2.ClampMagnitude(input, 1f);
        }
        
        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
        }
        
        private void OnEnable()
        {
            if (moveAction != null && moveAction.action != null) moveAction.action.Enable();
        }
        
        private void OnDisable()
        {
            if (moveAction != null && moveAction.action != null) moveAction.action.Disable();
        }
        
        private void Update()
        {
            // Disable movement in build mode
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.BuildMode)
            {
                if (animator != null) animator.SetFloat(speedAnimParam, 0f);
                return;
            }
            
            HandleMovement();
            ApplyGravity();
        }
        
        private void LateUpdate()
        {
            HandleCameraFollow();
        }
        
        private void HandleMovement()
        {
            Vector2 input = Vector2.zero;
            if (moveAction != null && moveAction.action != null)
            {
                input = moveAction.action.ReadValue<Vector2>();
            }

            // Fallback for keyboard in editor or standalone
            if (input == Vector2.zero && Keyboard.current != null)
            {
                var kb = Keyboard.current;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) input.y += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) input.y -= 1f;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) input.x -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) input.x += 1f;
                input = Vector2.ClampMagnitude(input, 1f);
            }

            if (input == Vector2.zero && externalInput != Vector2.zero)
            {
                input = externalInput;
            }
            
            Vector3 direction = new Vector3(input.x, 0f, input.y).normalized;
            
            if (direction.magnitude >= 0.1f)
            {
                // Move character
                characterController.Move(direction * movementSpeed * Time.deltaTime);
                
                // Smooth rotation to face movement direction
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
            
            // Update animation speed parameter
            if (animator != null)
            {
                animator.SetFloat(speedAnimParam, direction.magnitude * movementSpeed);
            }
        }
        
        private void ApplyGravity()
        {
            if (characterController.isGrounded && velocity.y < 0)
            {
                velocity.y = -2f; // Keep character grounded
            }
            
            velocity.y += gravity * Time.deltaTime;
            characterController.Move(velocity * Time.deltaTime);
        }
        
        private void HandleCameraFollow()
        {
            if (cameraTransform == null) return;
            
            Vector3 targetPosition = transform.position + cameraOffset;
            cameraTransform.position = Vector3.Lerp(cameraTransform.position, targetPosition, cameraSmoothSpeed * Time.deltaTime);
            cameraTransform.LookAt(transform.position);
        }
    }
}
