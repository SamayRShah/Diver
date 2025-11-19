using UnityEngine;

// button interactions to call state transitions
public class PauseMenu : MonoBehaviour
{
    public void OnContinue()
    {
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
