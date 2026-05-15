using UnityEngine;
using UnityEngine.InputSystem;

public class CastleRespawner : MonoBehaviour
{
    [SerializeField] private CastleHealth castle;

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
        {
            RespawnCastle();
        }
    }

    private void RespawnCastle()
    {
        if (castle == null)
        {
            Debug.LogWarning("Castle is not assigned.");
            return;
        }

        castle.ResetCastle();
    }
}