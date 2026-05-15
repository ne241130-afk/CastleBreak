using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class EnemyAttackOnTouch : MonoBehaviour
{
    [SerializeField] private int attackPower = 1;

    private void Awake()
    {
        Collider2D enemyCollider = GetComponent<Collider2D>();
        enemyCollider.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player == null)
        {
            return;
        }

        player.TakeDamage(attackPower);
        Destroy(gameObject);
    }
}
