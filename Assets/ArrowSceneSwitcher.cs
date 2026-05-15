using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ArrowSceneSwitcher : MonoBehaviour
{
    [SerializeField] private string leftSceneName;
    [SerializeField] private string rightSceneName;

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (keyboard.leftArrowKey.wasPressedThisFrame)
        {
            LoadScene(leftSceneName);
        }

        if (keyboard.rightArrowKey.wasPressedThisFrame)
        {
            LoadScene(rightSceneName);
        }
    }

    private void LoadScene(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogWarning("Scene name is not assigned.");
            return;
        }

        SceneManager.LoadScene(sceneName);
    }
}