using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ArduinoUINav : MonoBehaviour
{
    // difference in input at which to set next item
    [SerializeField] private float _navSpeed = 0.2f;
    [SerializeField] private Button[] _buttons;

    private float _prevRotation = 0;
    private int _currentButtonIndex = 0;

    private void OnEnable()
    {
        ArduinoInput.Instance.ButtonPressed += TriggerSelectedButton;
        SetSelectedButton(_currentButtonIndex);
    }

    private void OnDisable()
    {
        ArduinoInput.Instance.ButtonPressed -= TriggerSelectedButton;
        _currentButtonIndex = 0;
    }

    private void Update()
    {
        // Get difference in rotation to determine selection direction
        float rotation = ArduinoInput.Instance.TwistValue;
        float diff = rotation - _prevRotation;

        if (Mathf.Abs(diff) >= _navSpeed)
        {
            _prevRotation = rotation;

            // +- difference => +- index
            if (diff < 0) _currentButtonIndex--;
            else if (diff > 0) _currentButtonIndex++;

            // loop around
            if (_currentButtonIndex >= _buttons.Length) _currentButtonIndex = 0;
            else if (_currentButtonIndex < 0) _currentButtonIndex = _buttons.Length - 1;

            SetSelectedButton(_currentButtonIndex);
        }
    }

    private void SetSelectedButton(int index)
    {
        if (index >= _buttons.Length) index = 0;

        // de-select other UI objects
        EventSystem.current.SetSelectedGameObject(null);

        // Unity UI select
        _buttons[index].Select();
        EventSystem.current.SetSelectedGameObject(
            _buttons[index].gameObject, new BaseEventData(EventSystem.current));
    }

    // Simulate a button click event for the selected button
    private void TriggerSelectedButton()
    {
        _buttons[_currentButtonIndex].onClick.Invoke();
    }
}
