using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHp = 2;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip damageSound;
    [SerializeField] private AudioClip defeatSound;

    public int CurrentHp { get; private set; }
    public int MaxHp => maxHp;

    public event Action<int, int> HpChanged;

    private void Awake()
    {
        CurrentHp = maxHp;
        HpChanged?.Invoke(CurrentHp, maxHp);
    }

    public void TakeDamage(int damage)
    {
        CurrentHp = Mathf.Max(0, CurrentHp - damage);
        HpChanged?.Invoke(CurrentHp, maxHp);

        if (CurrentHp <= 0)
        {
            if (defeatSound != null)
            {
                AudioSource.PlayClipAtPoint(defeatSound, transform.position);
            }

            Destroy(gameObject);
            return;
        }

        PlaySound(damageSound);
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
}
