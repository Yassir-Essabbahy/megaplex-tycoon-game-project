using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

namespace MegaPlexMania
{
    [Serializable]
    public class ZoneSaveData
    {
        public ZoneType zoneType;
        public int gridX;
        public int gridZ;
        public int level;
        public float condition;
    }

    [Serializable]
    public class SaveData
    {
        public float money;
        public float totalEarned;
        public List<ZoneSaveData> placedZones = new List<ZoneSaveData>();
        public List<ZoneType> unlockedZones = new List<ZoneType>();
        public float reputation;
        public int gameDay;
    }

    public class SaveManager : MonoBehaviour
    {
        public static SaveManager Instance { get; private set; }

        private const string SAVE_KEY = "MegaPlexSaveData";
        [SerializeField] private float autoSaveInterval = 60f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            StartCoroutine(AutoSaveCoroutine());
        }

        /// <summary>
        /// Serializes the game state to JSON and saves it in PlayerPrefs.
        /// </summary>
        public void Save()
        {
            SaveData data = new SaveData();

            if (EconomyManager.Instance != null)
            {
                data.money = EconomyManager.Instance.CurrentMoney;
                data.totalEarned = EconomyManager.Instance.TotalEarned;
            }

            if (TimeManager.Instance != null)
            {
                data.gameDay = TimeManager.Instance.CurrentDay;
            }

            // Note: Add logic here to retrieve data from ZoneManager when implemented
            // data.placedZones = ZoneManager.Instance.GetZonesForSave();
            // data.unlockedZones = ZoneManager.Instance.GetUnlockedZones();

            string json = JsonUtility.ToJson(data, true);
            PlayerPrefs.SetString(SAVE_KEY, json);
            PlayerPrefs.Save();
            Debug.Log("Game Saved.");
        }

        /// <summary>
        /// Loads the game state from PlayerPrefs and deserializes it.
        /// </summary>
        public SaveData Load()
        {
            if (!HasSave()) return null;

            string json = PlayerPrefs.GetString(SAVE_KEY);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            return data;
        }

        /// <summary>
        /// Checks if a save file exists.
        /// </summary>
        public bool HasSave()
        {
            return PlayerPrefs.HasKey(SAVE_KEY);
        }

        /// <summary>
        /// Deletes the current save file.
        /// </summary>
        public void DeleteSave()
        {
            if (HasSave())
            {
                PlayerPrefs.DeleteKey(SAVE_KEY);
                PlayerPrefs.Save();
                Debug.Log("Save Deleted.");
            }
        }

        private IEnumerator AutoSaveCoroutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(autoSaveInterval);
                Save();
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                Save();
            }
        }
    }
}
