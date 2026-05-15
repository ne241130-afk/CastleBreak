using System.Collections;
using System;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class CastleHealth2 : MonoBehaviour
{
    [SerializeField] private int maxHp = 10;
    [SerializeField] private float collapseDuration = 0.7f;
    [SerializeField] private float collapseDropDistance = 1.2f;
    [SerializeField] private float collapseRotation = 18f;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip damageSound;
    [SerializeField] private AudioClip collapseSound;

    public int CurrentHp { get; private set; }
    public bool IsCollapsed { get; private set; }
    public int MaxHp => maxHp;

    public event Action<int, int> HpChanged;
    public event Action Damaged;
    public event Action Collapsed;
    public event Action ResetCompleted;

    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private Vector3 initialScale;
    private Collider2D castleCollider;
    private SpriteRenderer[] spriteRenderers;

    private void Awake()
    {
        initialPosition = transform.position;
        initialRotation = transform.rotation;
        initialScale = transform.localScale;
        castleCollider = GetComponent<Collider2D>();
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        ResetCastle();
    }

    public void TakeDamage(int damage)
    {
        if (IsCollapsed)
        {
            return;
        }

        CurrentHp = Mathf.Max(0, CurrentHp - damage);
        HpChanged?.Invoke(CurrentHp, maxHp);
        Damaged?.Invoke();
        PlaySound(damageSound);

        if (CurrentHp == 0)
        {
            StartCoroutine(Collapse());
        }
    }

    public void ResetCastle()
    {
        StopAllCoroutines();

        CurrentHp = maxHp;
        IsCollapsed = false;
        transform.position = initialPosition;
        transform.rotation = initialRotation;
        transform.localScale = initialScale;
        gameObject.SetActive(true);

        if (castleCollider != null)
        {
            castleCollider.enabled = true;
        }

        foreach (SpriteRenderer spriteRenderer in spriteRenderers)
        {
            Color color = spriteRenderer.color;
            color.a = 1f;
            spriteRenderer.color = color;
        }

        HpChanged?.Invoke(CurrentHp, maxHp);
        ResetCompleted?.Invoke();
    }

    private IEnumerator Collapse()
    {
        IsCollapsed = true;
        Collapsed?.Invoke();
        PlayDetachedSound(collapseSound);

        if (castleCollider != null)
        {
            castleCollider.enabled = false;
        }

        Vector3 startPosition = transform.position;
        Vector3 endPosition = startPosition + Vector3.down * collapseDropDistance;
        Quaternion startRotation = transform.rotation;
        Quaternion endRotation = startRotation * Quaternion.Euler(0f, 0f, collapseRotation);

        float elapsed = 0f;
        while (elapsed < collapseDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / collapseDuration);
            float eased = 1f - Mathf.Pow(1f - t, 3f);

            transform.position = Vector3.Lerp(startPosition, endPosition, eased);
            transform.rotation = Quaternion.Lerp(startRotation, endRotation, eased);
            transform.localScale = Vector3.Lerp(initialScale, initialScale * 0.82f, eased);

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

        if (audioSource != null && audioSource.isActiveAndEnabled)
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
