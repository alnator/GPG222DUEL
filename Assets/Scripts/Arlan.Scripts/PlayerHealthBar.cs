using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBar : MonoBehaviour
{
    [SerializeField] private Image healthFill;
    [SerializeField] private TMP_Text healthText;

    public void SetHealth(int health)
    {
        float healthPercent = Mathf.Clamp01((float)health / PlayerHealth.MaxHealth);
        healthFill.rectTransform.anchorMax = new Vector2(healthPercent, 1f);
        healthFill.color = Color.Lerp(Color.red, Color.green, healthPercent);
        healthText.text = $"HP {health} / {PlayerHealth.MaxHealth}";
    }
}
