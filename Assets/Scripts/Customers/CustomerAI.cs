using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using System;

namespace MegaPlexMania
{
    public enum GuestState
    {
        Entering,
        GoingToTicketMachine,
        BuyingTicket,
        GoingToConcessions,
        BuyingSnacks,
        GoingToCinema,
        WatchingMovie,
        Leaving
    }

    /// <summary>
    /// Automated Tycoon Guest AI.
    /// Buys ticket -> (optional snacks) -> watches movie in Cinema -> pays and leaves.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class CustomerAI : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 3.5f;

        [Header("Visuals")]
        [SerializeField] private Renderer moodRenderer;
        [SerializeField] private Color happyColor = new Color(0.2f, 0.85f, 0.3f);
        [SerializeField] private Color neutralColor = new Color(1f, 0.85f, 0.2f);

        private NavMeshAgent agent;
        private Vector3 exitPosition;
        private Coroutine routine;
        private Transform reservedSeat;

        public GuestState CurrentState { get; private set; }

        public static event Action<CustomerAI> OnCustomerLeft;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            agent.speed = walkSpeed;
        }

        public void Initialize(Vector3 exitPoint)
        {
            exitPosition = exitPoint;
            if (agent == null) agent = GetComponent<NavMeshAgent>();
            if (agent != null && !agent.isOnNavMesh)
            {
                agent.Warp(transform.position);
            }

            SetMood(neutralColor);
            TransitionTo(GuestState.Entering);
        }

        public void ReceiveService()
        {
            // Compatibility stub for legacy interactions
        }

        private void TransitionTo(GuestState newState)
        {
            CurrentState = newState;
            if (routine != null) StopCoroutine(routine);

            switch (CurrentState)
            {
                case GuestState.Entering:
                    routine = StartCoroutine(EnteringRoutine());
                    break;
                case GuestState.GoingToTicketMachine:
                    routine = StartCoroutine(GoingToTicketRoutine());
                    break;
                case GuestState.BuyingTicket:
                    routine = StartCoroutine(BuyingTicketRoutine());
                    break;
                case GuestState.GoingToConcessions:
                    routine = StartCoroutine(GoingToConcessionsRoutine());
                    break;
                case GuestState.BuyingSnacks:
                    routine = StartCoroutine(BuyingSnacksRoutine());
                    break;
                case GuestState.GoingToCinema:
                    routine = StartCoroutine(GoingToCinemaRoutine());
                    break;
                case GuestState.WatchingMovie:
                    routine = StartCoroutine(WatchingMovieRoutine());
                    break;
                case GuestState.Leaving:
                    routine = StartCoroutine(LeavingRoutine());
                    break;
            }
        }

        private IEnumerator EnteringRoutine()
        {
            agent.isStopped = false;
            // Walk into lobby
            Vector3 lobbySpot = transform.position + new Vector3(UnityEngine.Random.Range(-2f, 2f), 0, UnityEngine.Random.Range(4f, 7f));
            agent.SetDestination(lobbySpot);
            yield return new WaitForSeconds(0.25f);

            while (agent.pathPending || (agent.hasPath && agent.remainingDistance > 0.5f))
            {
                yield return null;
            }

            TransitionTo(GuestState.GoingToTicketMachine);
        }

        private IEnumerator GoingToTicketRoutine()
        {
            var ticketStation = TicketStation.Instance;
            if (ticketStation == null || !ticketStation.gameObject.activeInHierarchy)
            {
                // If ticket machine is not available, wander briefly or leave
                yield return new WaitForSeconds(2f);
                TransitionTo(GuestState.Leaving);
                yield break;
            }

            agent.isStopped = false;
            agent.SetDestination(ticketStation.QueuePoint.position);
            yield return new WaitForSeconds(0.25f);

            while (agent.pathPending || (agent.hasPath && agent.remainingDistance > 1.2f))
            {
                yield return null;
            }

            TransitionTo(GuestState.BuyingTicket);
        }

        private IEnumerator BuyingTicketRoutine()
        {
            agent.isStopped = true;
            yield return new WaitForSeconds(1.2f);

            if (TicketStation.Instance != null)
            {
                TicketStation.Instance.ProcessTicketPurchase();
            }

            SetMood(happyColor);

            // Check if Concessions is unlocked and available
            var stand = ConcessionStand.Instance;
            if (stand != null && stand.gameObject.activeInHierarchy && UnityEngine.Random.value < 0.6f)
            {
                TransitionTo(GuestState.GoingToConcessions);
            }
            else
            {
                TransitionTo(GuestState.GoingToCinema);
            }
        }

        private IEnumerator GoingToConcessionsRoutine()
        {
            var stand = ConcessionStand.Instance;
            if (stand == null || !stand.gameObject.activeInHierarchy)
            {
                TransitionTo(GuestState.GoingToCinema);
                yield break;
            }

            agent.isStopped = false;
            agent.SetDestination(stand.CounterSpot.position);
            yield return new WaitForSeconds(0.25f);

            while (agent.pathPending || (agent.hasPath && agent.remainingDistance > 1.2f))
            {
                yield return null;
            }

            TransitionTo(GuestState.BuyingSnacks);
        }

        private IEnumerator BuyingSnacksRoutine()
        {
            agent.isStopped = true;
            yield return new WaitForSeconds(1.0f);

            if (ConcessionStand.Instance != null)
            {
                ConcessionStand.Instance.PurchaseSnack();
            }

            TransitionTo(GuestState.GoingToCinema);
        }

        private IEnumerator GoingToCinemaRoutine()
        {
            var cinema = CinemaRoom.Instance;
            if (cinema == null || !cinema.gameObject.activeInHierarchy)
            {
                yield return new WaitForSeconds(2f);
                TransitionTo(GuestState.Leaving);
                yield break;
            }

            // Reserve an open seat
            reservedSeat = cinema.ReserveSeat(this);
            Vector3 targetPos = reservedSeat != null ? reservedSeat.position : cinema.transform.position;

            agent.isStopped = false;
            agent.SetDestination(targetPos);
            yield return new WaitForSeconds(0.25f);

            while (agent.pathPending || (agent.hasPath && agent.remainingDistance > 0.8f))
            {
                yield return null;
            }

            TransitionTo(GuestState.WatchingMovie);
        }

        private IEnumerator WatchingMovieRoutine()
        {
            agent.isStopped = true;
            if (reservedSeat != null)
            {
                transform.rotation = reservedSeat.rotation;
            }

            float duration = CinemaRoom.Instance != null ? CinemaRoom.Instance.MovieDuration : 8f;
            yield return new WaitForSeconds(duration);

            if (CinemaRoom.Instance != null)
            {
                CinemaRoom.Instance.ReleaseSeat(this);
            }
            reservedSeat = null;

            TransitionTo(GuestState.Leaving);
        }

        private IEnumerator LeavingRoutine()
        {
            agent.isStopped = false;
            agent.SetDestination(exitPosition);
            yield return new WaitForSeconds(0.25f);

            while (agent.pathPending || (agent.hasPath && agent.remainingDistance > 1.2f))
            {
                yield return null;
            }

            OnCustomerLeft?.Invoke(this);
            Destroy(gameObject);
        }

        private void SetMood(Color color)
        {
            if (moodRenderer != null)
            {
                moodRenderer.material.color = color;
            }
        }
    }
}
