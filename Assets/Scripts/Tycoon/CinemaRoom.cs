using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MegaPlexMania
{
    /// <summary>
    /// Cinema Hall / Theater room with screen and seating.
    /// Customers take open seats, watch the movie, and exit.
    /// </summary>
    public class CinemaRoom : MonoBehaviour
    {
        public static CinemaRoom Instance { get; private set; }

        [Header("Room Settings")]
        [SerializeField] private string roomName = "Cinema Hall 1";
        [SerializeField] private float movieDuration = 10f;

        [Header("Seating")]
        [SerializeField] private List<Transform> seatTransforms = new List<Transform>();

        private Dictionary<CustomerAI, Transform> occupiedSeats = new Dictionary<CustomerAI, Transform>();

        public int AvailableSeats => seatTransforms.Count - occupiedSeats.Count;
        public float MovieDuration => movieDuration;

        private void Awake()
        {
            if (Instance == null) Instance = this;

            // Auto-discover seat transforms if not manually assigned
            if (seatTransforms.Count == 0)
            {
                foreach (Transform child in transform)
                {
                    if (child.name.ToLower().Contains("seat"))
                    {
                        seatTransforms.Add(child);
                    }
                }
            }
        }

        /// <summary>
        /// Attempts to reserve an open seat for a customer.
        /// </summary>
        public Transform ReserveSeat(CustomerAI customer)
        {
            foreach (var seat in seatTransforms)
            {
                if (!occupiedSeats.ContainsValue(seat))
                {
                    occupiedSeats[customer] = seat;
                    return seat;
                }
            }
            return null;
        }

        /// <summary>
        /// Frees the seat when customer finishes the movie.
        /// </summary>
        public void ReleaseSeat(CustomerAI customer)
        {
            if (occupiedSeats.ContainsKey(customer))
            {
                occupiedSeats.Remove(customer);
            }
        }
    }
}
