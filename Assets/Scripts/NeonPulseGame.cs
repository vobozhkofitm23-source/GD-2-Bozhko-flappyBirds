using UnityEngine;

public class NeonPulseGame : MonoBehaviour
{
    public enum GameState { Ready, Playing, GameOver }

    public static NeonPulseGame Instance { get; private set; }

    public GameState State { get; private set; } = GameState.Ready;
    public int Score { get; private set; }
    public int BestScore { get; private set; }
    public int AttemptsLeft { get; private set; } = 3;

    [SerializeField] int startingAttempts = 3;
    [SerializeField] Vector3 playerStartPosition = new Vector3(-4f, 0f, 0f);
    [SerializeField] Sprite playerSprite;
    [SerializeField] Sprite obstacleSprite;
    [SerializeField] Sprite starSprite;
    [SerializeField] float playerVisualWidth = 1.25f;

    PlayerShip _player;
    ObstacleSpawner _spawner;
    Transform _obstacleContainer;
    Camera _camera;
    AudioSource _audio;
    Sprite _playerSprite;
    Sprite _obstacleSprite;
    Sprite _starSprite;

    const string BestScoreKey = "Pulse_BestScore";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        BestScore = PlayerPrefs.GetInt(BestScoreKey, 0);
        AttemptsLeft = startingAttempts;
        BuildScene();
    }

    void BuildScene()
    {
        SetupCamera();
        LoadSprites();
        CreateBackground();
        CreateBoundaries();
        CreatePlayer();
        CreateSpawner();
        CreateHud();
        CreateAudio();
    }

    void SetupCamera()
    {
        _camera = Camera.main;
        if (_camera == null)
        {
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            _camera = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
        }

        _camera.orthographic = true;
        _camera.orthographicSize = 5f;
        _camera.transform.position = new Vector3(0f, 0f, -10f);
        _camera.backgroundColor = new Color(0.05f, 0.07f, 0.12f);
        _camera.clearFlags = CameraClearFlags.SolidColor;
    }

    void LoadSprites()
    {
        _playerSprite = SpriteLoader.Load("player") ?? playerSprite ?? SpriteFactory.White;
        _obstacleSprite = SpriteLoader.Load("obstacle") ?? obstacleSprite ?? SpriteFactory.White;
        _starSprite = SpriteLoader.Load("star") ?? starSprite;
    }

    void CreateBackground()
    {
        var bg = new GameObject("Background");
        var sr = bg.AddComponent<SpriteRenderer>();
        sr.sprite = SpriteFactory.White;
        sr.color = new Color(0.08f, 0.1f, 0.18f);
        sr.sortingOrder = -10;
        SpriteFactory.SetupRenderer(sr);
        bg.transform.localScale = new Vector3(30f, 18f, 1f);

        if (_starSprite == null) return;

        var stars = new GameObject("Stars");
        var random = new System.Random(42);
        for (int i = 0; i < 40; i++)
        {
            var star = new GameObject($"Star_{i}");
            star.transform.SetParent(stars.transform);
            star.transform.position = new Vector3(
                (float)(random.NextDouble() * 24 - 12),
                (float)(random.NextDouble() * 10 - 5),
                0f);

            var starSr = star.AddComponent<SpriteRenderer>();
            starSr.sprite = _starSprite;
            starSr.color = new Color(1f, 1f, 1f, 0.35f + (float)random.NextDouble() * 0.45f);
            starSr.sortingOrder = -5;
            SpriteFactory.SetupRenderer(starSr);
            float scale = 0.15f + (float)random.NextDouble() * 0.25f;
            star.transform.localScale = Vector3.one * scale;
        }
    }

    void CreateBoundaries()
    {
        CreateBoundary("Ceiling", new Vector3(0f, 6.2f, 0f), new Vector2(30f, 1f));
        CreateBoundary("Floor", new Vector3(0f, -6.2f, 0f), new Vector2(30f, 1f));
    }

    void CreateBoundary(string name, Vector3 position, Vector2 size)
    {
        var go = new GameObject(name);
        go.transform.position = position;
        go.tag = "Obstacle";

        var col = go.AddComponent<BoxCollider2D>();
        col.size = size;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = SpriteFactory.White;
        sr.color = new Color(0.15f, 0.18f, 0.28f);
        sr.sortingOrder = 0;
        SpriteFactory.SetupRenderer(sr);
        go.transform.localScale = new Vector3(size.x, size.y, 1f);
    }

    void CreatePlayer()
    {
        var go = new GameObject("Player");
        go.tag = "Player";
        go.transform.position = playerStartPosition;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = _playerSprite;
        sr.color = Color.white;
        sr.sortingOrder = 5;
        SpriteFactory.SetupRenderer(sr);

        const float visibleWidthRatio = 0.53f;
        const float visibleHeightRatio = 0.37f;

        float spriteWidth = Mathf.Max(_playerSprite.bounds.size.x, 0.01f);
        float spriteHeight = Mathf.Max(_playerSprite.bounds.size.y, 0.01f);
        float scale = playerVisualWidth / (spriteWidth * visibleWidthRatio);
        go.transform.localScale = Vector3.one * scale;

        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(spriteWidth * visibleWidthRatio * 0.85f, spriteHeight * visibleHeightRatio * 0.85f);

        _player = go.AddComponent<PlayerShip>();
    }

    void CreateSpawner()
    {
        _obstacleContainer = new GameObject("Obstacles").transform;

        var spawnerGo = new GameObject("ObstacleSpawner");
        _spawner = spawnerGo.AddComponent<ObstacleSpawner>();
        _spawner.Initialize(_obstacleSprite, _obstacleContainer);
        _spawner.SetActive(false);
    }

    void CreateHud()
    {
        gameObject.AddComponent<GameHUD>();
    }

    void CreateAudio()
    {
        _audio = gameObject.AddComponent<AudioSource>();
        _audio.playOnAwake = false;
    }

    void Update()
    {
        if (State == GameState.Ready)
        {
            if (GameInput.FlapPressedThisFrame())
                StartRun();
            return;
        }

        if (State == GameState.GameOver)
        {
            if (GameInput.FlapPressedThisFrame())
                TryRestart();
        }
    }

    void StartRun()
    {
        State = GameState.Playing;
        _player.Flap();
        _spawner.SetActive(true);
    }

    public void AddScore(int value)
    {
        if (State != GameState.Playing) return;

        Score += value;
        PlayScoreSound();
    }

    public void OnPlayerHit()
    {
        if (State != GameState.Playing) return;

        _player.Kill();
        PlayHitSound();
        EndRun();
    }

    void EndRun()
    {
        State = GameState.GameOver;
        _spawner.SetActive(false);
        AttemptsLeft--;

        if (Score > BestScore)
        {
            BestScore = Score;
            PlayerPrefs.SetInt(BestScoreKey, BestScore);
            PlayerPrefs.Save();
        }

        ClearObstacles();
        PlayGameOverSound();
    }

    void TryRestart()
    {
        if (AttemptsLeft <= 0)
        {
            AttemptsLeft = startingAttempts;
            Score = 0;
        }

        ResetRun();
    }

    void ResetRun()
    {
        Score = 0;
        State = GameState.Ready;
        _player.Revive(playerStartPosition);
        ClearObstacles();
        _spawner.ResetSpawner();
        _spawner.SetActive(false);
    }

    void ClearObstacles()
    {
        if (_obstacleContainer == null) return;

        for (int i = _obstacleContainer.childCount - 1; i >= 0; i--)
            Destroy(_obstacleContainer.GetChild(i).gameObject);
    }

    public void PlayFlapSound() => PlayTone(880f, 0.06f, 0.15f);
    public void PlayScoreSound() => PlayTone(1200f, 0.08f, 0.2f);
    public void PlayHitSound() => PlayTone(180f, 0.15f, 0.35f);
    public void PlayGameOverSound() => PlayTone(110f, 0.25f, 0.4f);

    void PlayTone(float frequency, float duration, float volume)
    {
        if (_audio == null) return;
        _audio.PlayOneShot(CreateToneClip(frequency, duration), volume);
    }

    static AudioClip CreateToneClip(float frequency, float duration)
    {
        int sampleRate = 44100;
        int sampleCount = Mathf.CeilToInt(sampleRate * duration);
        var clip = AudioClip.Create("tone", sampleCount, 1, sampleRate, false);
        var data = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleRate;
            float envelope = 1f - (i / (float)sampleCount);
            data[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * envelope;
        }

        clip.SetData(data, 0);
        return clip;
    }
}
