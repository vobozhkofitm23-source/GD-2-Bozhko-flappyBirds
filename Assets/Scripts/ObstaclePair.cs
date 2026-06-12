using UnityEngine;

public class ObstaclePair : MonoBehaviour
{
    const float ScreenHalfHeight = 5f;
    const float PipeEdgeBleed = 1.2f;
    const float PlayAreaTop = ScreenHalfHeight + PipeEdgeBleed;
    const float PlayAreaBottom = -ScreenHalfHeight - PipeEdgeBleed;
    const float PipeWidth = 3.2f;
    const float PipeSpritePadding = 0.19f;
    const float GapHitboxInset = 0.55f;
    const float HitboxWidthFactor = 0.48f;

    [SerializeField] float gapSize = 3.2f;
    [SerializeField] float moveSpeed = 3f;

    bool _scored;

    public float MoveSpeed
    {
        get => moveSpeed;
        set => moveSpeed = value;
    }

    public static ObstaclePair Create(Transform parent, Sprite obstacleSprite, float x, float gapCenterY, float gapSize, float speed)
    {
        var root = new GameObject("ObstaclePair");
        root.transform.SetParent(parent);
        root.transform.position = new Vector3(x, 0f, 0f);

        var pair = root.AddComponent<ObstaclePair>();
        pair.gapSize = gapSize;
        pair.moveSpeed = speed;
        pair.Build(obstacleSprite, gapCenterY);
        return pair;
    }

    void Build(Sprite sprite, float gapCenterY)
    {
        float halfGap = gapSize * 0.5f;
        float gapTop = gapCenterY + halfGap;
        float gapBottom = gapCenterY - halfGap;

        CreatePipe("TopPipe", sprite, gapTop, PlayAreaTop, flip: true);
        CreatePipe("BottomPipe", sprite, PlayAreaBottom, gapBottom, flip: false);
        CreateScoreTrigger(gapCenterY);
    }

    void CreatePipe(string name, Sprite sprite, float innerEdge, float outerEdge, bool flip)
    {
        float bottomY = Mathf.Min(innerEdge, outerEdge);
        float topY = Mathf.Max(innerEdge, outerEdge);
        float height = topY - bottomY;
        if (height <= 0.05f) return;

        // Подовжуємо трубу за край, щоб видима частина спрайта доходила до межі екрана
        float paddingComp = height * PipeSpritePadding / (1f - PipeSpritePadding * 2f);
        if (outerEdge > innerEdge)
            topY += paddingComp;
        else
            bottomY -= paddingComp;

        height = topY - bottomY;
        float centerY = (bottomY + topY) * 0.5f;
        Vector2 spriteSize = sprite.bounds.size;
        float scaleX = PipeWidth / spriteSize.x;
        float scaleY = height / spriteSize.y * (flip ? -1f : 1f);

        var go = new GameObject(name);
        go.transform.SetParent(transform);
        go.transform.localPosition = new Vector3(0f, centerY, 0f);
        go.transform.localScale = new Vector3(scaleX, scaleY, 1f);

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = Color.white;
        sr.sortingOrder = 1;
        SpriteFactory.SetupRenderer(sr);

        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = false;
        go.tag = "Obstacle";
        FitPipeHitbox(col, spriteSize, scaleY, height);
    }

    static void FitPipeHitbox(BoxCollider2D col, Vector2 spriteSize, float scaleY, float segmentHeight)
    {
        float contentHeightRatio = 1f - PipeSpritePadding * 2f;
        float hitWorldHeight = Mathf.Max(segmentHeight - GapHitboxInset, segmentHeight * 0.6f);
        float hitLocalHeight = hitWorldHeight / Mathf.Abs(scaleY);

        col.size = new Vector2(spriteSize.x * HitboxWidthFactor, hitLocalHeight * contentHeightRatio);
        col.offset = new Vector2(0f, -GapHitboxInset / (2f * Mathf.Abs(scaleY)));
    }

    void CreateScoreTrigger(float gapCenterY)
    {
        var go = new GameObject("ScoreZone");
        go.transform.SetParent(transform);
        go.transform.localPosition = new Vector3(0f, gapCenterY, 0f);

        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(PipeWidth * 0.55f, gapSize);
        go.tag = "ScoreZone";
        go.AddComponent<ScoreZoneTrigger>().Initialize(this);
    }

    void Update()
    {
        transform.position += Vector3.left * (moveSpeed * Time.deltaTime);

        if (transform.position.x < -14f)
            Destroy(gameObject);
    }

    public void RegisterScore()
    {
        if (_scored) return;
        _scored = true;
        NeonPulseGame.Instance?.AddScore(1);
    }
}

public class ScoreZoneTrigger : MonoBehaviour
{
    ObstaclePair _pair;

    public void Initialize(ObstaclePair pair)
    {
        _pair = pair;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        _pair?.RegisterScore();
    }
}
