using UnityEngine;
using System;

namespace MegaPlexMania
{
    public enum GameState
    {
        MainMenu,
        Playing,
        BuildMode,
        Paused
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public EconomyManager EconomyManager { get; private set; }
        public SaveManager SaveManager { get; private set; }
        public TimeManager TimeManager { get; private set; }

        public GameState CurrentState { get; private set; }

        public event Action<GameState, GameState> OnGameStateChanged;

        private GameState _previousState;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            Application.runInBackground = true;

            FindManagers();
        }

        private void Start()
        {
            SetState(GameState.Playing);
        }

        private void FindManagers()
        {
            EconomyManager = FindFirstObjectByType<EconomyManager>();
            SaveManager = FindFirstObjectByType<SaveManager>();
            TimeManager = FindFirstObjectByType<TimeManager>();
        }

        /// <summary>
        /// Sets the current game state and triggers the OnGameStateChanged event.
        /// </summary>
        /// <param name="newState">The new state to transition to.</param>
        public void SetState(GameState newState)
        {
            if (CurrentState == newState) return;

            GameState oldState = CurrentState;
            _previousState = oldState;
            CurrentState = newState;

            HandleStateChange(newState);

            OnGameStateChanged?.Invoke(oldState, newState);
        }

        private void HandleStateChange(GameState state)
        {
            switch (state)
            {
                case GameState.Paused:
                    Time.timeScale = 0f;
                    break;
                case GameState.Playing:
                case GameState.BuildMode:
                    Time.timeScale = 1f;
                    break;
                case GameState.MainMenu:
                    Time.timeScale = 1f;
                    break;
            }
        }

        /// <summary>
        /// Toggles between BuildMode and Playing states.
        /// </summary>
        public void ToggleBuildMode()
        {
            if (CurrentState == GameState.Playing)
            {
                SetState(GameState.BuildMode);
            }
            else if (CurrentState == GameState.BuildMode)
            {
                SetState(GameState.Playing);
            }
        }

        /// <summary>
        /// Toggles the Paused state. If unpausing, returns to the previous state.
        /// </summary>
        public void TogglePause()
        {
            if (CurrentState == GameState.Paused)
            {
                SetState(_previousState != GameState.Paused ? _previousState : GameState.Playing);
            }
            else
            {
                SetState(GameState.Paused);
            }
        }
    }
}
