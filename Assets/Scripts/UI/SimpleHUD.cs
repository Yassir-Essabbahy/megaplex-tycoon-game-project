using UnityEngine;
using TMPro;

namespace MegaPlexMania
{
    /// <summary>
    /// Clean Tycoon HUD displaying Cash and Active Goals.
    /// </summary>
    public class SimpleHUD : MonoBehaviour
    {
        [Header("UI Text Displays")]
        [SerializeField] private TextMeshProUGUI moneyText;
        [SerializeField] private TextMeshProUGUI objectiveText;

        private void Start()
        {
            UpdateMoneyUI(EconomyManager.Instance != null ? EconomyManager.Instance.CurrentMoney : 2000f);

            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.OnMoneyChanged += UpdateMoneyUI;
            }
        }

        private void OnDestroy()
        {
            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.OnMoneyChanged -= UpdateMoneyUI;
            }
        }

        private void Update()
        {
            UpdateObjectiveUI();
        }

        private void UpdateMoneyUI(float amount)
        {
            if (moneyText != null)
            {
                moneyText.text = $"<color=#00FF88>$</color>{amount:N0}";
            }
        }

        private void UpdateObjectiveUI()
        {
            if (objectiveText == null) return;

            // Dynamically show the current next major expansion goal
            var ticketStation = TicketStation.Instance;
            if (ticketStation == null || !ticketStation.gameObject.activeInHierarchy)
            {
                var megaplexObj = GameObject.Find("Megaplex_Building");
                if (megaplexObj == null || !megaplexObj.activeInHierarchy)
                {
                    objectiveText.text = "<b>Goal:</b> Step on the pad to <b>Buy Megaplex ($1,500)</b>";
                }
                else
                {
                    objectiveText.text = "<b>Goal:</b> Buy the <b>Ticket Machine ($250)</b>";
                }
            }
            else
            {
                objectiveText.text = "<b>Goal:</b> Megaplex is Open! Earn money & expand!";
            }
        }
    }
}
