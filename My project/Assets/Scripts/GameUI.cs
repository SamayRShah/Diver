using Unity.VisualScripting;
using UnityEngine;

public class GameUI : MonoBehaviour
{
    // menus
    [SerializeField] private GameObject _pauseMenu;
    [SerializeField] private GameObject _calibarationMenu;
    [SerializeField] private GameObject _mainMenu;
    [SerializeField] private GameObject _hud;
    [SerializeField] private GameObject _gameOverMenu;

    // disable menus and sub to state changes
    private void Start()
    {
        GameManager.Instance.GameStateChanged += OnStateChanged;
        _pauseMenu.SetActive(false);
        _calibarationMenu.SetActive(false);
        _mainMenu.SetActive(true);
        _hud.SetActive(false);
        _gameOverMenu.SetActive(false);
    }

    // change active menu according to state
    private void OnStateChanged(GAME_STATE state)
    {
        _pauseMenu.SetActive(false);
        _calibarationMenu.SetActive(false);
        _mainMenu.SetActive(false);
        _hud.SetActive(false);
        _gameOverMenu.SetActive(false);

        switch (state)
        {
            case GAME_STATE.CALIBRATE:
                _calibarationMenu.SetActive(true);
                break;
            case GAME_STATE.PAUSE:
                _pauseMenu.SetActive(true);
                break;
            case GAME_STATE.GAME_OVER:
                _gameOverMenu.SetActive(true);
                break;
            case GAME_STATE.MENU:
                _mainMenu.SetActive(true);
                break;
            case GAME_STATE.GAME_LOOP:
                _hud.SetActive(true);
                break;
            default:
                break;
        }
    }
}
