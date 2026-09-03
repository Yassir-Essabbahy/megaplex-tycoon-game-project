using UnityEngine;

namespace MegaPlexMania
{
    /// <summary>
    /// Concession Stand (Popcorn, Soda, Snacks).
    /// Customers stop here on their way to the cinema and spend extra money!
    /// </summary>
    public class ConcessionStand : MonoBehaviour
    {
        public static ConcessionStand Instance { get; private set; }

        [Header("Settings")]
        [SerializeField] private float snackPrice = 15f;
        [SerializeField] private Transform counterSpot;

        public float SnackPrice => snackPrice;
        public Transform CounterSpot => counterSpot != null ? counterSpot : transform;

        private void Awake()
        {
            if (Instance == null) Instance = this;
        }

        public float PurchaseSnack()
        {
            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.AddMoney(snackPrice);
            }
            return snackPrice;
        }
    }
}
