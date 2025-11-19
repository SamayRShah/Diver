using TMPro;
using UnityEngine;

public class CalibrationMenu : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _maxValueText;
    private int _maxValue = 0;

    // Update is called once per frame
    void Update()
    {
        int piezoVal = ArduinoInput.Instance.RawPiezoValue;

        if (piezoVal > _maxValue)
        {
            _maxValueText.text = piezoVal.ToString();
            _maxValue = piezoVal;
        }
    }
    public void OnConfirm() 
    {
        ArduinoInput.Instance.CalibratedMaxVibration = _maxValue;
        GameManager.Instance.QuitState();
    }

    public void OnReset()
    {
        _maxValue = 0;
    }

    public void OnCancel()
    {
        GameManager.Instance.QuitState();
    }
}
