using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MegaPlexMania
{
    /// <summary>
    /// Manages the build mode UI, camera, and placement flow.
    /// </summary>
    public class BuildModeController : MonoBehaviour
    {
        public static BuildModeController Instance { get; private set; }

        public event Action OnBuildModeEnter;
        public event Action OnBuildModeExit;

        [Header("Camera Settings")]
        [SerializeField] private Camera _mainCamera;
        [SerializeField] private Transform _playModeCameraPosition;
        [SerializeField] private Transform _buildModeCameraPosition;
        [SerializeField] private float _cameraLerpSpeed = 5f;
        [SerializeField] private float _panSpeed = 0.5f;
        [SerializeField] private float _zoomSpeed = 0.1f;
        [SerializeField] private Vector2 _zoomLimits = new Vector2(5f, 30f);

        [Header("Visuals")]
        [SerializeField] private GameObject _gridPlaneVisual;
        
        [Header("Dependencies")]
        [SerializeField] private ZonePlacer _zonePlacer;
        // Mock references that would be implemented in their respective scripts
        // [SerializeField] private BuildMenuUI _buildMenuUI;
        // [SerializeField] private ZoneManager _zoneManager;
        // [SerializeField] private EconomyManager _economyManager;

        public bool IsInBuildMode { get; private set; }
        private bool _isTransitioningCamera = false;
        private Vector3 _targetCameraPos;
        private Quaternion _targetCameraRot;

        // Input state
        private Vector2 _lastTouchPos;
        private bool _isDragging = false;
        private float _currentOrthoSize = 15f;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);

            if (_gridPlaneVisual != null) _gridPlaneVisual.SetActive(false);
            if (_mainCamera != null && _mainCamera.orthographic) _currentOrthoSize = _mainCamera.orthographicSize;
        }

        private void Update()
        {
            if (_isTransitioningCamera)
            {
                LerpCamera();
            }
            else if (IsInBuildMode)
            {
                HandleBuildModeInput();
            }
        }

        public void ToggleBuildMode()
        {
            if (IsInBuildMode) ExitBuildMode();
            else EnterBuildMode();
        }

        public void EnterBuildMode()
        {
            if (IsInBuildMode) return;
            IsInBuildMode = true;

            if (_gridPlaneVisual != null) _gridPlaneVisual.SetActive(true);
            // _buildMenuUI?.Show();

            _targetCameraPos = _buildModeCameraPosition.position;
            _targetCameraRot = _buildModeCameraPosition.rotation;
            _isTransitioningCamera = true;

            OnBuildModeEnter?.Invoke();
        }

        public void ExitBuildMode()
        {
            if (!IsInBuildMode) return;
            IsInBuildMode = false;

            if (_gridPlaneVisual != null) _gridPlaneVisual.SetActive(false);
            // _buildMenuUI?.Hide();
            _zonePlacer.CancelPlacement();

            _targetCameraPos = _playModeCameraPosition.position;
            _targetCameraRot = _playModeCameraPosition.rotation;
            _isTransitioningCamera = true;

            OnBuildModeExit?.Invoke();
        }

        private void LerpCamera()
        {
            if (_mainCamera == null) return;

            _mainCamera.transform.position = Vector3.Lerp(_mainCamera.transform.position, _targetCameraPos, Time.deltaTime * _cameraLerpSpeed);
            _mainCamera.transform.rotation = Quaternion.Lerp(_mainCamera.transform.rotation, _targetCameraRot, Time.deltaTime * _cameraLerpSpeed);

            if (Vector3.Distance(_mainCamera.transform.position, _targetCameraPos) < 0.1f && 
                Quaternion.Angle(_mainCamera.transform.rotation, _targetCameraRot) < 1f)
            {
                _isTransitioningCamera = false;
            }
        }

        private void HandleBuildModeInput()
        {
            if (Touchscreen.current != null && Touchscreen.current.touches.Count > 0)
            {
                HandleTouchInput();
            }
            else if (Mouse.current != null)
            {
                HandleMouseInput();
            }
        }

        private void HandleTouchInput()
        {
            var touchCount = Touchscreen.current.touches.Count;

            // Pan
            if (touchCount == 1)
            {
                var touch = Touchscreen.current.touches[0];
                if (touch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Began)
                {
                    _lastTouchPos = touch.position.ReadValue();
                    _isDragging = false;
                }
                else if (touch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Moved)
                {
                    Vector2 delta = touch.position.ReadValue() - _lastTouchPos;
                    if (delta.sqrMagnitude > 10f) _isDragging = true;
                    
                    if (_isDragging)
                    {
                        PanCamera(delta);
                        _lastTouchPos = touch.position.ReadValue();
                    }
                }
                else if (touch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Ended && !_isDragging)
                {
                    HandleGridClick(touch.position.ReadValue());
                }
            }
            // Pinch to zoom
            else if (touchCount == 2)
            {
                var t0 = Touchscreen.current.touches[0];
                var t1 = Touchscreen.current.touches[1];

                if (t0.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Moved || t1.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Moved)
                {
                    Vector2 t0Prev = t0.position.ReadValue() - t0.delta.ReadValue();
                    Vector2 t1Prev = t1.position.ReadValue() - t1.delta.ReadValue();

                    float prevDist = Vector2.Distance(t0Prev, t1Prev);
                    float curDist = Vector2.Distance(t0.position.ReadValue(), t1.position.ReadValue());
                    float diff = prevDist - curDist;

                    ZoomCamera(diff * _zoomSpeed);
                }
            }
        }

        private void HandleMouseInput()
        {
            var mouse = Mouse.current;
            
            if (mouse.rightButton.wasPressedThisFrame)
            {
                _lastTouchPos = mouse.position.ReadValue();
            }
            else if (mouse.rightButton.isPressed)
            {
                Vector2 delta = mouse.position.ReadValue() - _lastTouchPos;
                PanCamera(delta);
                _lastTouchPos = mouse.position.ReadValue();
            }
            
            if (mouse.leftButton.wasPressedThisFrame)
            {
                HandleGridClick(mouse.position.ReadValue());
            }

            var scroll = mouse.scroll.ReadValue();
            if (scroll.y != 0)
            {
                ZoomCamera(-scroll.y * _zoomSpeed * 0.01f);
            }
        }

        private void PanCamera(Vector2 delta)
        {
            // Simple panning in XZ plane based on screen delta
            Vector3 pan = new Vector3(-delta.x, 0, -delta.y) * _panSpeed * Time.deltaTime;
            _mainCamera.transform.Translate(pan, Space.World);
            _targetCameraPos = _mainCamera.transform.position; // update target so it doesn't snap back
        }

        private void ZoomCamera(float zoomDelta)
        {
            if (_mainCamera.orthographic)
            {
                _mainCamera.orthographicSize = Mathf.Clamp(_mainCamera.orthographicSize + zoomDelta, _zoomLimits.x, _zoomLimits.y);
            }
            else
            {
                Vector3 move = _mainCamera.transform.forward * -zoomDelta;
                _mainCamera.transform.position += move;
                _targetCameraPos = _mainCamera.transform.position;
            }
        }

        private void HandleGridClick(Vector2 screenPos)
        {
            Ray ray = _mainCamera.ScreenPointToRay(screenPos);
            Plane groundPlane = new Plane(Vector3.up, Vector3.zero);

            if (groundPlane.Raycast(ray, out float enter))
            {
                Vector3 worldPos = ray.GetPoint(enter);
                Vector2Int gridPos = GridSystem.Instance.WorldToGrid(worldPos);

                if (_zonePlacer.IsPlacing)
                {
                    _zonePlacer.TryPlaceAt(gridPos);
                }
            }
        }

        // Called by BuildMenuUI
        public void SelectZoneToPlace(ZoneType type)
        {
            _zonePlacer.StartPlacement(type);
        }

        public void ConfirmPlacement(ZoneType type, Vector2Int gridPos, float cost)
        {
            if (EconomyManager.Instance != null && EconomyManager.Instance.CanAfford(cost))
            {
                EconomyManager.Instance.SpendMoney(cost);
                GridSystem.Instance.PlaceZone(type, gridPos);
                
                if (ZoneManager.Instance != null)
                    ZoneManager.Instance.PlaceZone(type, gridPos);
                
                if (TaskSystem.Instance != null)
                    TaskSystem.Instance.UpdateTaskProgress(TaskType.BuildZone);
            }
        }
    }
}
