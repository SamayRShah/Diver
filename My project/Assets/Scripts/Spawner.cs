using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("Obstacle Settings")]
    [SerializeField] private GameObject[] _obstaclePrefabs;    // Array of obstacle prefabs
    [SerializeField] private float _obstacleSpeed = 2f;         // Speed of obstacles
    [SerializeField] private float _spawnTime = 0.5f;             // Time interval between spawns
    [SerializeField] private FloatContainer _speedModifier;

    private float _timeInterval = 0;
    private bool _running = false;
    private bool _paused = true;

    // Object pool
    private Queue<(GameObject, float)> _obstaclePool = new();
    private List<(GameObject, float)> _activePool = new();
    private int _poolSize = 30;

    private void Start()
    {
        // subscribe to game state changes
        GameManager.Instance.GameStateChanged += OnGameStateChanged;
    }

    private void OnGameStateChanged(GAME_STATE state)
    {
        // initialize object pool on game start only
        if (state == GAME_STATE.GAME_LOOP)
        {
            if (!_running)
            {
                InitializeObjectPool();
                _running = true;
            }
            _paused = false;
        }
        else
        {
            _paused = true;
        }

        // stop running and reset pool when new game starting
        if (state == GAME_STATE.MENU)
        {
            if (_running)
            {
                // move things from active pool back into initializer pool
                for (int i = _activePool.Count - 1; i >= 0; i--)
                {
                    var (obstacle, speed) = _activePool[i];
                    obstacle.SetActive(false);
                    _obstaclePool.Enqueue((obstacle, speed));
                    _activePool.RemoveAt(i);
                }
                _running = false;
            }
        }
    }

    private void Update()
    {
        if (_paused) return;

        _timeInterval += Time.deltaTime;

        // Move obstacles that are in the pool
        MoveObstacles();

        // spawn when enough time has passed
        if (_timeInterval >= _spawnTime)
        {
            _timeInterval = 0;
            SpawnObstacle();
        }
    }

    private void InitializeObjectPool()
    {
        for (int i = 0; i < _poolSize; i++)
        {
            // Instantiate an obstacle and disable it
            GameObject prefab = _obstaclePrefabs[Random.Range(0, _obstaclePrefabs.Length)];
            GameObject newObstacle = Instantiate(prefab);
            newObstacle.SetActive(false);

            // randomize speed
            float speed = Random.value * _obstacleSpeed + _obstacleSpeed / 2.0f;

            _obstaclePool.Enqueue((newObstacle, speed));
        }
    }

    private void SpawnObstacle()
    {
        // Check if the pool has an available obstacle
        if (_obstaclePool.Count > 0)
        {
            // initialize item from object pool
            var (obstacle, speed) = _obstaclePool.Dequeue();

            Vector3 spawnPos = transform.position;
            spawnPos.y = Random.value * 10f - 5f;

            obstacle.transform.position = spawnPos;
            obstacle.SetActive(true);

            _activePool.Add((obstacle, speed));
        }
    }

    // fake player moving by moving obstacles into them
    private void MoveObstacles()
    {
        // Loop through the pool to move active obstacles
        for (int i = _activePool.Count - 1; i >= 0; i--)
        {
            var (obstacle, speed) = _activePool[i];
            if (obstacle.activeInHierarchy)
            {
                // Move the obstacle to the left
                obstacle.transform.position += Vector3.left * speed * _speedModifier.Value * Time.deltaTime;

                if (obstacle.transform.position.x < -10)
                {
                    obstacle.SetActive(false);
                    _obstaclePool.Enqueue((obstacle, speed));
                    _activePool.RemoveAt(i);
                }
            }
        }
    }
}
