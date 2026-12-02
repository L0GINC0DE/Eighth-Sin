using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class PlayerHealthBar : MonoBehaviour
{
    [SerializeField] private HealthModule playerHealth;
    [SerializeField, Range(0f, 0.49f)] private float hiddenFillPerSide;

    private Image fillImage;

    private void Awake()
    {
        fillImage = GetComponent<Image>();
    }

    private void LateUpdate()
    {
        if (playerHealth == null)
            return;

        float healthRatio = playerHealth.CurrentHealth / (float)Mathf.Max(1, playerHealth.MaxHealth);
        fillImage.fillAmount = healthRatio > 0f && healthRatio < 1f
            ? Mathf.Lerp(hiddenFillPerSide, 1f - hiddenFillPerSide, healthRatio)
            : healthRatio;
    }
}
