using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private float _speed = 1;
    [SerializeField] private FloatContainer _speedModifier; // out data
    [SerializeField] private float _minTime = 0.001f;
    [SerializeField] private float _baseBoostDuration = 2f;
    [SerializeField] private float _baseBoostMultiplier = 1f;
    [SerializeField] private float _verticalSpeedBoostModifier = 3f;

    // internal state 
    private float _currentSpeed;
    private float _boostTimer;
    private bool _isBoosting;

    private bool _paused = false;
    private Vector3 _initialScale;

    private void Start()
    {
        GameManager.Instance.GameStateChanged += OnGameStateChanged;
        ArduinoInput.Instance.SetLed(true);

        _currentSpeed = _speed;
        _boostTimer = 0.0f;
        _isBoosting = false;
        _initialScale = gameObject.transform.localScale;
    }

    // TEMPORARY
    private void OnGameStateChanged(GAME_STATE state)
    {
        // allow moving in game loop and in menu to make it less plain
        if (state == GAME_STATE.GAME_LOOP || state == GAME_STATE.MENU) _paused = false;
        else _paused = true;
    }

    private void Update()
    {
        if (_paused) return;

        float vibrationInput = ArduinoInput.Instance.VibrationValue;
        float twistInput = ArduinoInput.Instance.TwistValue;

        RotatePlayer(twistInput);
        MovePlayer(twistInput);

        // simulate thruster boost when user knocks on piezo
        float vibrationVal = ArduinoInput.Instance.VibrationValue;
        if (ArduinoInput.Instance.VibrationValue > 0f)
            StartBoost(vibrationVal);

        // stop boost when timer ends
        if (_isBoosting)
        {
            _boostTimer -= Time.deltaTime;
            if (_boostTimer <= 0f)
                EndBoost();
        }
    }

    // move player up and down - and loop when off-screen
    private void MovePlayer(float twistInput)
    {
        // move faster when boosting
        Vector3 pos = transform.position;
        pos.y += Time.deltaTime * -_speed *
            _speedModifier.Value * twistInput
            * (_isBoosting ? _verticalSpeedBoostModifier : 1.0f);

        // loop around screen Height
        if (pos.y > 5f) pos.y = -5f;
        else if (pos.y < -5f) pos.y = 5f;

        // set position
        transform.position = pos;
    }

    private void RotatePlayer(float twistInput)
    {
        // Rotate and move - keep x the same
        transform.rotation = Quaternion.Euler(0, 0, twistInput * -90.0f);
    }

    private void StartBoost(float inputVal)
    {
        // Set the boost duration and speed based on the input value - limit to 2
        float boostMul = Mathf.Clamp(_baseBoostMultiplier + inputVal, 1f, 3f);
        float boostTime = _baseBoostDuration * inputVal;

        // Set the new speed
        _boostTimer = boostTime;
        _speedModifier.Value = boostMul;

        // shrink player slightly when starting boosting
        if (_isBoosting)
            gameObject.transform.localScale = new Vector3(_initialScale.x * 0.75f, _initialScale.y * 0.75f, 1.0f);

        _isBoosting = true;
    }

    private void EndBoost()
    {
        // reset size
        gameObject.transform.localScale = _initialScale;

        _currentSpeed = _speed;
        _isBoosting = false;
        _speedModifier.Value = _minTime;
    }

    // end game on colliding
    private void OnTriggerEnter2D(Collider2D collision)
    {
        ArduinoInput.Instance.SetLed(true);
        if (collision.gameObject.CompareTag("Obstacle"))
            GameManager.Instance.TransitionState(GAME_STATE.GAME_OVER);
    }
}
