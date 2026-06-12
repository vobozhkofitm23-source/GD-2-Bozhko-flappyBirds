using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [SerializeField] float spawnInterval = 2.5f;
    [SerializeField] float gapSize = 3.2f;
    [SerializeField] float baseSpeed = 3f;
    [SerializeField] float speedIncreasePerScore = 0.05f;

    float _timer;
    Sprite _obstacleSprite;
    Transform _container;
    bool _active;

    public void Initialize(Sprite obstacleSprite, Transform container)
    {
        _obstacleSprite = obstacleSprite;
        _container = container;
    }

    public void SetActive(bool active)
    {
        _active = active;
        if (!active)
            _timer = 0f;
    }

    public void ResetSpawner()
    {
        _timer = 0f;
        _active = true;
    }

    void Update()
    {
        if (!_active || _obstacleSprite == null) return;

        _timer -= Time.deltaTime;
        if (_timer > 0f) return;

        _timer = spawnInterval;
        SpawnPair();
    }

    void SpawnPair()
    {
        float halfGap = gapSize * 0.5f;
        float minY = -4f + halfGap;
        float maxY = 4f - halfGap;
        float gapCenterY = Random.Range(minY, maxY);
        float speed = baseSpeed + NeonPulseGame.Instance.Score * speedIncreasePerScore;
        ObstaclePair.Create(_container, _obstacleSprite, 12f, gapCenterY, gapSize, speed);
    }
}
