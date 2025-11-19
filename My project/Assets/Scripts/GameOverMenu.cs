using UnityEngine;

public class GameOverMenu : MonoBehaviour
{
    public void OnQuit()
    {
        ArduinoInput.Instance.SetLed(false);
        GameManager.Instance.TransitionState(GAME_STATE.QUIT);
    }

    public void OnMenu()
    {
        GameManager.Instance.TransitionState(GAME_STATE.MENU);
    }
}
