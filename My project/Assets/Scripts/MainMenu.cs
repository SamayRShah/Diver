using TMPro;
using UnityEngine;

// button interactions - just call for state transitions from game manager
public class MainMenu : MonoBehaviour
{
    private void Start()
    {
        ArduinoInput.Instance.SetLed(true);
    }

    public void OnStartGame()
    {
        ArduinoInput.Instance.SetLed(false);
        GameManager.Instance.TransitionState(GAME_STATE.GAME_LOOP);
    }

    public void OnCalibrate()
    {
        GameManager.Instance.TransitionState(GAME_STATE.CALIBRATE);
    }

    public void OnQuit()
    {
        ArduinoInput.Instance.SetLed(false);
        GameManager.Instance.TransitionState(GAME_STATE.QUIT);
    }
}
