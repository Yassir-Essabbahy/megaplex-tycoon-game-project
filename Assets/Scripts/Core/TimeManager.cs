using UnityEngine;
using System;

namespace MegaPlexMania
{
    public enum DayPhase
    {
        Morning,
        Afternoon,
        Evening,
        Night
    }

    public class TimeManager : MonoBehaviour
    {
        public static TimeManager Instance { get; private set; }

        #region Inspector Fields

        [Header("Time Settings")]
        [SerializeField] private int currentDay = 1;
        [SerializeField, Tooltip("Time in hours (0-24)")] 
        private float timeOfDay = 6f; 
        [SerializeField, Tooltip("Real-world seconds for 1 in-game hour")] 
        private float realSecondsPerHour = 30f;
        
        [Header("Lighting")]
        [SerializeField] private Light directionalLight;

        #endregion

        #region Properties and Events

        public int CurrentDay => currentDay;
        public float TimeOfDay => timeOfDay;
        public DayPhase CurrentPhase { get; private set; } = DayPhase.Morning;

        public event Action<int> OnDayChanged;
        public event Action<DayPhase> OnPhaseChanged;

        #endregion

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Paused)
                return;

            timeOfDay += (Time.deltaTime / realSecondsPerHour);

            if (timeOfDay >= 24f)
            {
                timeOfDay -= 24f;
                currentDay++;
                OnDayChanged?.Invoke(currentDay);
            }

            UpdateDayPhase();
            UpdateLighting();
        }

        private void UpdateDayPhase()
        {
            DayPhase newPhase;

            if (timeOfDay >= 6f && timeOfDay < 12f) 
                newPhase = DayPhase.Morning;
            else if (timeOfDay >= 12f && timeOfDay < 18f) 
                newPhase = DayPhase.Afternoon;
            else if (timeOfDay >= 18f && timeOfDay < 22f) 
                newPhase = DayPhase.Evening;
            else 
                newPhase = DayPhase.Night;

            if (newPhase != CurrentPhase)
            {
                CurrentPhase = newPhase;
                OnPhaseChanged?.Invoke(CurrentPhase);
            }
        }

        private void UpdateLighting()
        {
            if (directionalLight == null) return;
            
            float angle = ((timeOfDay - 6f) / 24f) * 360f;
            directionalLight.transform.rotation = Quaternion.Euler(angle, -30f, 0f);
        }

        /// <summary>
        /// Returns a multiplier for customer spawn rates based on the current time of day.
        /// </summary>
        public float GetCustomerSpawnMultiplier()
        {
            switch (CurrentPhase)
            {
                case DayPhase.Morning: return 0.5f;
                case DayPhase.Afternoon: return 1.0f;
                case DayPhase.Evening: return 1.5f;
                case DayPhase.Night: return 0.2f;
                default: return 1.0f;
            }
        }
        
        /// <summary>
        /// Restores the current day from save data.
        /// </summary>
        public void LoadData(int day)
        {
            currentDay = day;
            OnDayChanged?.Invoke(currentDay);
        }
    }
}
