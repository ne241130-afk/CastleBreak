using System;
using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHp = 10;
    [SerializeField] private float defeatDuration = 0.7f;
    [SerializeField] private float defeatDropDistance = 0.5f;
    [SerializeField] private float defeatRotation = 70f;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip damageSound;
    [SerializeField] private AudioClip defeatSound;

    public int CurrentHp { get; private set; }
    public int MaxHp => maxHp;
    public bool IsDead => CurrentHp <= 0;

    public event Action<int, int> HpChanged;
    public event Action Defeated;

    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private Vector3 initialScale;
    private Collider2D[] colliders;
    private SpriteRenderer[] spriteRenderers;
    private Coroutine defeatCoroutine;

    private void Awake()
    {
        initialPosition = transform.position;
        initialRotation = transform.rotation;
        initialScale = transform.localScale;
        colliders = GetComponentsInChildren<Collider2D>();
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        ResetPlayer();
    }

    public void TakeDamage(int damage)
    {
        if (IsDead)
        {
            return;
        }

        CurrentHp = Mathf.Max(0, CurrentHp - damage);
        HpChanged?.Invoke(CurrentHp, maxHp);
        PlaySound(damageSound);

        if (CurrentHp == 0)
        {
            Defeated?.Invoke();
            defeatCoroutine = StartCoroutine(PlayDefeat());
        }
    }

    public void ResetHp()
    {
        ResetPlayer();
    }

    public void ResetPlayer()
    {
        if (defeatCoroutine != null)
        {
            StopCoroutine(defeatCoroutine);
            defeatCoroutine = null;
        }

        gameObject.SetActive(true);
        CurrentHp = maxHp;
        transform.position = initialPosition;
        transform.rotation = initialRotation;
        transform.localScale = initialScale;

        foreach (Collider2D playerCollider in colliders)
        {
            playerCollider.enabled = true;
        }

        foreach (SpriteRenderer spriteRenderer in spriteRenderers)
        {
            Color color = spriteRenderer.color;
            color.a = 1f;
            spriteRenderer.color = color;
        }

        HpChanged?.Invoke(CurrentHp, maxHp);
    }

    private IEnumerator PlayDefeat()
    {
        PlayDetachedSound(defeatSound);

        foreach (Collider2D playerCollider in colliders)
        {
            playerCollider.enabled = false;
        }

        Vector3 startPosition = transform.position;
        Vector3 endPosition = startPosition + Vector3.down * defeatDropDistance;
        Quaternion startRotation = transform.rotation;
        Quaternion endRotation = startRotation * Quaternion.Euler(0f, 0f, defeatRotation);

        float elapsed = 0f;
        while (elapsed < defeatDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / defeatDuration);
            float eased = 1f - Mathf.Pow(1f - t, 3f);

            transform.position = Vector3.Lerp(startPosition, endPosition, eased);
            transform.rotation = Quaternion.Lerp(startRotation, endRotation, eased);

            foreach (SpriteRenderer spriteRenderer in spriteRenderers)
            {
                Color color = spriteRenderer.color;
                color.a = Mathf.Lerp(1f, 0f, eased);
                spriteRenderer.color = color;
            }

            yield return null;
        }

        gameObject.SetActive(false);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        if (audioSource != null)
        {
            audioSource.PlayOneShot(clip);
            return;
        }

        AudioSource.PlayClipAtPoint(clip, transform.position);
    }

    private void PlayDetachedSound(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        AudioSource.PlayClipAtPoint(clip, transform.position);
    }
}