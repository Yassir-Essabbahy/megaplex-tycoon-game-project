using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MegaPlexMania
{
    /// <summary>
    /// Represents the different types of needs a customer can have.
    /// </summary>
    public enum NeedType 
    { 
        Food, 
        Entertainment, 
        Movie 
    }

    /// <summary>
    /// Data class for a specific customer need.
    /// </summary>
    [System.Serializable]
    public class CustomerNeed
    {
        public NeedType Type;
        public float Priority;
        public bool IsSatisfied;
    }

    /// <summary>
    /// Component managing a customer's needs, patience, and satisfaction.
    /// </summary>
    public class CustomerNeeds : MonoBehaviour
    {
        #region Fields

        [SerializeField] private List<CustomerNeed> _needs = new List<CustomerNeed>();
        public IReadOnlyList<CustomerNeed> Needs => _needs;

        [SerializeField] private float _patience = 100f;
        public float Patience => _patience;

        public float Satisfaction { get; private set; }

        private float _currentPatienceDecreaseRate = 0f;
        private bool _isPatienceDepleted = false;

        #endregion

        #region Events

        public event Action<float> OnPatienceChanged;
        public event Action OnAllNeedsSatisfied;
        public event Action OnPatienceDepleted;

        #endregion

        #region Unity Lifecycle

        private void Awake()
        {
            GenerateNeeds();
            CalculateSatisfaction();
        }

        private void Update()
        {
            if (_isPatienceDepleted || _currentPatienceDecreaseRate <= 0f) 
                return;

            _patience -= _currentPatienceDecreaseRate * Time.deltaTime;
            
            if (_patience <= 0f)
            {
                _patience = 0f;
                _isPatienceDepleted = true;
            }

            OnPatienceChanged?.Invoke(_patience);

            if (_isPatienceDepleted)
            {
                CalculateSatisfaction();
                OnPatienceDepleted?.Invoke();
            }
        }

        #endregion

        #region Needs Logic

        /// <summary>
        /// Generates 1 to 3 random unique needs with random priorities.
        /// </summary>
        private void GenerateNeeds()
        {
            _needs.Clear();
            int numNeeds = UnityEngine.Random.Range(1, 4);
            var possibleNeeds = Enum.GetValues(typeof(NeedType)).Cast<NeedType>().ToList();

            for (int i = 0; i < numNeeds; i++)
            {
                if (possibleNeeds.Count == 0) break;

                int index = UnityEngine.Random.Range(0, possibleNeeds.Count);
                NeedType selectedNeed = possibleNeeds[index];
                possibleNeeds.RemoveAt(index);

                _needs.Add(new CustomerNeed
                {
                    Type = selectedNeed,
                    Priority = UnityEngine.Random.Range(0f, 1f),
                    IsSatisfied = false
                });
            }
        }

        /// <summary>
        /// Returns the unsatisfied need with the highest priority.
        /// </summary>
        /// <returns>CustomerNeed or null if all satisfied</returns>
        public CustomerNeed GetHighestPriorityNeed()
        {
            return _needs
                .Where(n => !n.IsSatisfied)
                .OrderByDescending(n => n.Priority)
                .FirstOrDefault();
        }

        /// <summary>
        /// Marks the specified need as satisfied and checks if all needs are met.
        /// </summary>
        /// <param name="type">The type of need to satisfy</param>
        public void SatisfyNeed(NeedType type)
        {
            var need = _needs.FirstOrDefault(n => n.Type == type && !n.IsSatisfied);
            if (need != null)
            {
                need.IsSatisfied = true;
                CalculateSatisfaction();

                if (_needs.All(n => n.IsSatisfied))
                {
                    OnAllNeedsSatisfied?.Invoke();
                }
            }
        }

        #endregion

        #region Patience & Satisfaction

        /// <summary>
        /// Sets the rate at which patience decreases per second.
        /// </summary>
        public void SetPatienceDecreaseRate(float rate)
        {
            _currentPatienceDecreaseRate = rate;
        }

        private void CalculateSatisfaction()
        {
            if (_needs.Count == 0) return;

            int satisfiedCount = _needs.Count(n => n.IsSatisfied);
            Satisfaction = ((float)satisfiedCount / _needs.Count) * (_patience / 100f);
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Maps a NeedType to the corresponding ZoneType.
        /// </summary>
        public static ZoneType MapNeedToZoneType(NeedType need)
        {
            switch (need)
            {
                case NeedType.Food: return ZoneType.FoodCourt;
                case NeedType.Entertainment: return ZoneType.Arcade;
                case NeedType.Movie: return ZoneType.Cinema;
                default: throw new ArgumentOutOfRangeException(nameof(need), need, null);
            }
        }

        #endregion
    }
}
