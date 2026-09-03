using UnityEngine;
using UnityEngine.EventSystems;

namespace MegaPlexMania
{
    /// <summary>
    /// Simple mobile virtual joystick using uGUI.
    /// Feeds normalized directional input to PlayerController.
    /// </summary>
    public class VirtualJoystick : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform handle;
        [SerializeField] private float handleLimit = 50f;
        [SerializeField] private PlayerController playerController;

        private RectTransform baseRect;
        private Vector2 inputVector;

        private void Awake()
        {
            baseRect = GetComponent<RectTransform>();
            if (playerController == null)
            {
                playerController = FindAnyObjectByType<PlayerController>();
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(baseRect, eventData.position, eventData.pressEventCamera, out Vector2 pos))
            {
                pos.x = (pos.x / baseRect.sizeDelta.x);
                pos.y = (pos.y / baseRect.sizeDelta.y);

                inputVector = new Vector2(pos.x * 2f, pos.y * 2f);
                inputVector = inputVector.magnitude > 1f ? inputVector.normalized : inputVector;

                if (handle != null)
                {
                    handle.anchoredPosition = new Vector2(inputVector.x * handleLimit, inputVector.y * handleLimit);
                }

                if (playerController != null)
                {
                    playerController.SetExternalInput(inputVector);
                }
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            inputVector = Vector2.zero;
            if (handle != null)
            {
                handle.anchoredPosition = Vector2.zero;
            }

            if (playerController != null)
            {
                playerController.SetExternalInput(Vector2.zero);
            }
        }
    }
}
