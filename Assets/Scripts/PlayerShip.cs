using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class PlayerShip : MonoBehaviour
{
    [SerializeField] float flapForce = 6f;
    [SerializeField] float maxFallSpeed = 8f;

    Rigidbody2D _rb;
    bool _alive = true;

    public bool IsAlive => _alive;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.gravityScale = 2.5f;
        _rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    void Update()
    {
        if (!_alive) return;

        if (GameInput.FlapPressedThisFrame())
            Flap();
    }

    public void Flap()
    {
        if (!_alive) return;

        _rb.linearVelocity = new Vector2(0f, flapForce);
        NeonPulseGame.Instance?.PlayFlapSound();
    }

    void FixedUpdate()
    {
        if (!_alive) return;

        if (_rb.linearVelocity.y < -maxFallSpeed)
            _rb.linearVelocity = new Vector2(0f, -maxFallSpeed);
    }

    public void Kill()
    {
        _alive = false;
        _rb.linearVelocity = Vector2.zero;
        _rb.simulated = false;
    }

    public void Revive(Vector3 position)
    {
        transform.position = position;
        _alive = true;
        _rb.simulated = true;
        _rb.linearVelocity = Vector2.zero;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!_alive) return;
        if (collision.collider.CompareTag("Obstacle"))
            NeonPulseGame.Instance?.OnPlayerHit();
    }
}
