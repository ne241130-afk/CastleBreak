using UnityEngine;

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class MagicProjectile2 : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private float lifeTime = 5f;

    private Vector2 direction = Vector2.right;
    private float speed;
    private float acceleration;
    private Rigidbody2D magicRigidbody;
    private Collider2D magicCollider;

    private void Awake()
    {
        magicRigidbody = GetComponent<Rigidbody2D>();
        magicRigidbody.bodyType = RigidbodyType2D.Kinematic;
        magicRigidbody.gravityScale = 0f;
        magicRigidbody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        magicCollider = GetComponent<Collider2D>();
        magicCollider.isTrigger = true;
    }

    public void Launch(Vector2 launchDirection, float initialSpeed, float launchAcceleration)
    {
        direction = launchDirection.normalized;
        speed = initialSpeed;
        acceleration = launchAcceleration;
    }

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void FixedUpdate()
    {
        speed += acceleration * Time.fixedDeltaTime;
        Vector2 nextPosition = magicRigidbody.position + direction * speed * Time.fixedDeltaTime;

        if (TryHitBetween(magicRigidbody.position, nextPosition))
        {
            return;
        }

        magicRigidbody.MovePosition(nextPosition);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryHit(other);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryHit(collision.collider);
    }

    private bool TryHitBetween(Vector2 startPosition, Vector2 endPosition)
    {
        RaycastHit2D[] hits = Physics2D.LinecastAll(startPosition, endPosition);
        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null || hit.collider == magicCollider)
            {
                continue;
            }

            if (TryHit(hit.collider))
            {
                return true;
            }
        }

        return false;
    }

    private bool TryHit(Collider2D other)
    {
        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject);
            return true;
        }

        CastleHealth2 castle = other.GetComponentInParent<CastleHealth2>();
        if (castle == null)
        {
            return false;
        }

        castle.TakeDamage(damage);
        Destroy(gameObject);
        return true;
    }
}