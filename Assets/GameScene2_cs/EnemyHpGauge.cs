using UnityEngine;
using UnityEngine.UI;

public class EnemyHpGauge : MonoBehaviour
{
    [SerializeField] private EnemyHealth enemy;
    [SerializeField] private Image fillImage;

    private void Awake()
    {
        if (enemy == null)
        {
            enemy = GetComponentInParent<EnemyHealth>();
        }
    }

    private void OnEnable()
    {
        if (enemy == null)
        {
            return;
        }

        enemy.HpChanged += UpdateGauge;
        UpdateGauge(enemy.CurrentHp, enemy.MaxHp);
    }

    private void OnDisable()
    {
        if (enemy == null)
        {
            return;
        }

        enemy.HpChanged -= UpdateGauge;
    }

    private void UpdateGauge(int currentHp, int maxHp)
    {
        if (fillImage == null)
        {
            return;
        }

        fillImage.fillAmount = maxHp <= 0 ? 0f : Mathf.Clamp01((float)currentHp / maxHp);
    }
}
