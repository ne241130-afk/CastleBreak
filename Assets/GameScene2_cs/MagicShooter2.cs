using UnityEngine;
using UnityEngine.InputSystem;

public class MagicShooter2 : MonoBehaviour
{
    [SerializeField] private MagicProjectile2 magicPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float initialSpeed = 4f;
    [SerializeField] private float acceleration = 10f;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip shootSound;

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (keyboard.enterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame)
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        if (magicPrefab == null)
        {
            Debug.LogWarning("Magic prefab is not assigned.");
            return;
        }

        Vector3 spawnPosition = firePoint != null ? firePoint.position : transform.position;
        MagicProjectile2 magic = Instantiate(magicPrefab, spawnPosition, Quaternion.identity);
        magic.Launch(Vector2.right, initialSpeed, acceleration);

        PlayShootSound();
    }

    private void PlayShootSound()
    {
        if (shootSound == null)
        {
            return;
        }

        if (audioSource != null)
        {
            audioSource.PlayOneShot(shootSound);
            return;
        }

        AudioSource.PlayClipAtPoint(shootSound, transform.position);
    }
}
