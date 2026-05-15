using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BgmPlayer : MonoBehaviour
{
    private static BgmPlayer instance;

    [SerializeField] private AudioClip bgmClip;
    [SerializeField] private bool playOnStart = true;
    [SerializeField] private bool keepPlayingBetweenScenes;

    private AudioSource audioSource;

    private void Awake()
    {
        if (keepPlayingBetweenScenes)
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        audioSource = GetComponent<AudioSource>();
        audioSource.clip = bgmClip;
        audioSource.loop = true;
        audioSource.playOnAwake = false;
    }

    private void Start()
    {
        if (playOnStart)
        {
            PlayBgm();
        }
    }

    public void PlayBgm()
    {
        if (bgmClip == null)
        {
            return;
        }

        if (audioSource.clip != bgmClip)
        {
            audioSource.clip = bgmClip;
        }

        if (!audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }

    public void StopBgm()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
}