using UnityEngine;

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class MagicProjectile : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private float lifeTime = 5f;

    private Vector2 direction = Vector2.right;
    private float speed;
    private float acceleration;
    private Rigidbody2D magicRigidbody;

    private void Awake()
    {
        magicRigidbody = GetComponent<Rigidbody2D>();
        magicRigidbody.bodyType = RigidbodyType2D.Kinematic;
        magicRigidbody.gravityScale = 0f;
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
        magicRigidbody.MovePosition(nextPosition);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        CastleHealth castle = other.GetComponentInParent<CastleHealth>();
        if (castle == null)
        {
            return;
        }

        castle.TakeDamage(damage);
        Destroy(gameObject);
    }
}
