using UnityEngine;
using UnityEngine.UI;
using System.Reflection;

public class CastleHpGauge2 : MonoBehaviour
{
    [SerializeField] private CastleHealth2 castle;
    [SerializeField] private Image fillImage;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private bool hideWhileFull = true;
    [SerializeField] private int fallbackMaxHp = 10;

    private Graphic[] graphics;
    private PropertyInfo currentHpProperty;
    private PropertyInfo maxHpProperty;
    private FieldInfo maxHpField;

    private void Awake()
    {
        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }

        graphics = GetComponentsInChildren<Graphic>(true);
        CacheCastleMembers();
    }

    private void Update()
    {
        if (castle == null)
        {
            return;
        }

        UpdateGauge(ReadCurrentHp(), ReadMaxHp());
    }

    private void CacheCastleMembers()
    {
        if (castle == null)
        {
            return;
        }

        System.Type castleType = castle.GetType();
        currentHpProperty = castleType.GetProperty("CurrentHp", BindingFlags.Instance | BindingFlags.Public);
        maxHpProperty = castleType.GetProperty("MaxHp", BindingFlags.Instance | BindingFlags.Public);
        maxHpField = castleType.GetField("maxHp", BindingFlags.Instance | BindingFlags.NonPublic);
    }

    private int ReadCurrentHp()
    {
        if (currentHpProperty == null)
        {
            return fallbackMaxHp;
        }

        return (int)currentHpProperty.GetValue(castle);
    }

    private int ReadMaxHp()
    {
        if (maxHpProperty != null)
        {
            return (int)maxHpProperty.GetValue(castle);
        }

        if (maxHpField != null)
        {
            return (int)maxHpField.GetValue(castle);
        }

        return fallbackMaxHp;
    }

    private void UpdateGauge(int currentHp, int maxHp)
    {
        float rate = maxHp <= 0 ? 0f : Mathf.Clamp01((float)currentHp / maxHp);

        if (fillImage != null)
        {
            fillImage.fillAmount = rate;
        }

        SetVisible(rate > 0f && (!hideWhileFull || currentHp < maxHp));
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
