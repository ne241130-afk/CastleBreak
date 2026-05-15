using UnityEngine;
using UnityEngine.InputSystem;

public class CastleRespawner2 : MonoBehaviour
{
    [SerializeField] private CastleHealth2 castle;
    [SerializeField] private PlayerHealth player;
    [SerializeField] private EnemySpawnController enemySpawner;
    [SerializeField] private BgmPlayer bgmPlayer;

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
        {
            ResetBoard();
        }
    }

    private void ResetBoard()
    {
        if (castle != null)
        {
            castle.ResetCastle();
        }

        if (player != null)
        {
            player.ResetPlayer();
        }

        if (enemySpawner != null)
        {
            enemySpawner.ResetSpawner();
        }

        if (bgmPlayer != null)
        {
            bgmPlayer.PlayBgm();
        }
    }
}