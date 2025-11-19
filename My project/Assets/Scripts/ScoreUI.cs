using UnityEngine;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _scoreGUI;

    private void OnEnable()
    {
        ArduinoInput.Instance.ButtonPressed += PauseGame;
    }

    private void OnDisable()
    {
        ArduinoInput.Instance.ButtonPressed -= PauseGame;
    }

    private void PauseGame()
    {
        GameManager.Instance.TransitionState(GAME_STATE.PAUSE);
    }

    // Update is called once per frame
    void Update()
    {
        if(_scoreGUI != null)
            _scoreGUI.text = Mathf.FloorToInt(GameManager.Instance.Score).ToString();
    }
}
