using UnityEngine;

public class StopBgmOnPlayerDefeat : MonoBehaviour
{
    [SerializeField] private PlayerHealth player;
    [SerializeField] private BgmPlayer bgmPlayer;

    private void Awake()
    {
        if (player == null)
        {
            player = FindObjectOfType<PlayerHealth>();
        }

        if (bgmPlayer == null)
        {
            bgmPlayer = FindObjectOfType<BgmPlayer>();
        }
    }

    private void OnEnable()
    {
        if (player != null)
        {
            player.Defeated += StopBgm;
        }
    }

    private void OnDisable()
    {
        if (player != null)
        {
            player.Defeated -= StopBgm;
        }
    }

    private void StopBgm()
    {
        if (bgmPlayer != null)
        {
            bgmPlayer.StopBgm();
        }
    }
}