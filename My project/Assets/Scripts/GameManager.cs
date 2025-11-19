using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    #region singleton boilerplate
    private static GameManager _instance;
    public static GameManager Instance
    {
        get
        {
            if (_instance != null) return _instance;
            // If not, try to find it in the scene
            _instance = FindAnyObjectByType<GameManager>();
            if (_instance != null) return _instance;

            GameObject singletonObject = new GameObject("GameManager");
            _instance = singletonObject.AddComponent<GameManager>();
            DontDestroyOnLoad(singletonObject);
            Debug.Log("Created new GameManager instance");
            return _instance;
        }
    }
    private GameManager() { }
    #endregion

    // events
    public Action<GAME_STATE> GameStateChanged;

    // data accessors
    [SerializeField] private GAME_STATE _gameState = GAME_STATE.GAME_LOOP;
    [SerializeField] private float _score = 0.0f;

    public GAME_STATE GameState => _gameState;
    private GAME_STATE _prevState;
    public float Score => _score;

    // remnants from old code that was meant to be temporary 
    // but is still linked up
    private float _prevTimeScale = 1.0f;
    private bool _transitioning = false;

    private void Start()
    {
        TransitionState(GAME_STATE.MENU);
    }

    private void Update()
    {
        if (GameState == GAME_STATE.GAME_LOOP)
        {
            _score += 0.01f;
        }
    }

    // handles the state transition
    // TODO: 
    public void TransitionState(GAME_STATE state)
    {
        if (_gameState == state || _transitioning) return;

        _transitioning = true;

        // Update the game state
        _prevState = _gameState;
        _gameState = state;
        switch (state)
        {
            case GAME_STATE.GAME_LOOP:
                if (_prevTimeScale <= 0.0f)
                    _prevTimeScale = 1.0f;
                Time.timeScale = _prevTimeScale;
                break;
            case GAME_STATE.GAME_OVER:
                Time.timeScale = 0.0f;
                break;
            case GAME_STATE.MENU:
                _score = 0.0f;
                Time.timeScale = 1.0f;
                break;
            case GAME_STATE.PAUSE:
                _prevTimeScale = Time.timeScale;
                Time.timeScale = 0f;
                break;
            case GAME_STATE.QUIT:
                #if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
                #else
                    Application.Quit();
                #endif
                break;
            default:
                Time.timeScale = 0.0f;
                break;
        }

        GameStateChanged?.Invoke(state);
        _transitioning = false;
    }

    public void QuitState()
    {
        TransitionState(_prevState);
    }
}

public enum GAME_STATE { MENU, PAUSE, CALIBRATE, GAME_LOOP, GAME_OVER, QUIT }
