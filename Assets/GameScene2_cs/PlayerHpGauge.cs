using UnityEngine;
using UnityEngine.UI;

public class PlayerHpGauge : MonoBehaviour
{
    [SerializeField] private PlayerHealth player;
    [SerializeField] private Image fillImage;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private bool hideWhenEmpty;

    private Graphic[] graphics;

    private void Awake()
    {
        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }

        graphics = GetComponentsInChildren<Graphic>(true);
    }

    private void OnEnable()
    {
        if (player == null)
        {
            return;
        }

        player.HpChanged += UpdateGauge;
        UpdateGauge(player.CurrentHp, player.MaxHp);
    }

    private void OnDisable()
    {
        if (player == null)
        {
            return;
        }

        player.HpChanged -= UpdateGauge;
    }

    private void UpdateGauge(int currentHp, int maxHp)
    {
        float rate = maxHp <= 0 ? 0f : Mathf.Clamp01((float)currentHp / maxHp);

        if (fillImage != null)
        {
            fillImage.fillAmount = rate;
        }

        SetVisible(!hideWhenEmpty || rate > 0f);
    }

    private void SetVisible(bool visible)
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = visible ? 1f : 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            return;
        }

        foreach (Graphic graphic in graphics)
        {
            graphic.enabled = visible;
        }
    }
}