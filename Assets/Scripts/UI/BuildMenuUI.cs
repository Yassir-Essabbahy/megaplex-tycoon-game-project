using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MegaPlexMania
{
    /// <summary>
    /// UI Controller for Build Mode catalog, item buttons, and mode toggle.
    /// </summary>
    public class BuildMenuUI : MonoBehaviour
    {
        [Header("UI Panels")]
        [SerializeField] private GameObject buildMenuPanel;
        [SerializeField] private Button buildModeToggleButton;
        [SerializeField] private Button closeBuildModeButton;
        [SerializeField] private Button rotateButton;

        [Header("Catalog Container")]
        [SerializeField] private Transform itemContainer;
        [SerializeField] private GameObject itemButtonPrefab;

        private void Start()
        {
            if (buildModeToggleButton != null)
            {
                buildModeToggleButton.onClick.AddListener(() =>
                {
                    if (MegaplexGridBuilder.Instance != null)
                    {
                        MegaplexGridBuilder.Instance.ToggleBuildMode();
                    }
                });
            }

            if (closeBuildModeButton != null)
            {
                closeBuildModeButton.onClick.AddListener(() =>
                {
                    if (MegaplexGridBuilder.Instance != null)
                    {
                        MegaplexGridBuilder.Instance.ExitBuildMode();
                    }
                });
            }

            if (rotateButton != null)
            {
                rotateButton.onClick.AddListener(() =>
                {
                    if (MegaplexGridBuilder.Instance != null)
                    {
                        MegaplexGridBuilder.Instance.RotateCurrentItem();
                    }
                });
            }

            PopulateCatalogButtons();
            SetMenuVisible(false);
        }

        public void SetMenuVisible(bool visible)
        {
            if (buildMenuPanel != null)
            {
                buildMenuPanel.SetActive(visible);
            }
        }

        private void PopulateCatalogButtons()
        {
            if (MegaplexGridBuilder.Instance == null || itemContainer == null) return;

            var catalog = MegaplexGridBuilder.Instance.Catalog;
            for (int i = 0; i < catalog.Count; i++)
            {
                int index = i;
                var item = catalog[i];

                var btnObj = new GameObject("Btn_" + item.itemName);
                btnObj.transform.parent = itemContainer;
                btnObj.transform.localScale = Vector3.one;

                var btnRect = btnObj.AddComponent<RectTransform>();
                btnRect.sizeDelta = new Vector2(170, 95);

                var img = btnObj.AddComponent<Image>();
                img.color = new Color(0.18f, 0.22f, 0.3f, 0.95f);

                var btn = btnObj.AddComponent<Button>();
                btn.onClick.AddListener(() =>
                {
                    MegaplexGridBuilder.Instance.SelectItemToBuild(index);
                });

                // Text
                var textObj = new GameObject("Text");
                textObj.transform.parent = btnObj.transform;
                var textRect = textObj.AddComponent<RectTransform>();
                textRect.anchorMin = Vector2.zero;
                textRect.anchorMax = Vector2.one;
                textRect.sizeDelta = Vector2.zero;

                var tmp = textObj.AddComponent<TextMeshProUGUI>();
                tmp.fontSize = 20;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.text = $"{item.icon} <b>{item.itemName}</b>\n<color=#00FF88>${item.cost:N0}</color>";
            }
        }
    }
}
