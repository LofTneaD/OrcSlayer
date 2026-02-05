using UnityEngine;
using UnityEngine.UI;

public class PlayerStats : MonoBehaviour
{
    public static bool alive = true;
    public float maxHealth = 100f; // Максимальное значение здоровья
    private float currentHealth; // Текущее значение здоровья

    public Slider healthSlider; // Ссылка на ползунок здоровья
    public AudioClip audioClip;
    AudioSource hitSound;

    void Start()
    {
        hitSound = GetComponent<AudioSource>();
        currentHealth = maxHealth;
        UpdateUI();
    }

    void Update()
    { 
        // Обновляем UI
        UpdateUI();
    }

    void UpdateUI()
    {
        // Обновляем значение шкалы здоровья на экране
        healthSlider.value = currentHealth / maxHealth;
    }

    public void TakeDamage(float damage)
    {
        // Уменьшаем здоровье при получении урона
        currentHealth -= damage;
        // Ограничиваем здоровье максимальным значением
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        // Если здоровье достигло нуля, можно добавить дополнительную логику, например, вызов метода для обработки смерти игрока
        if (currentHealth <= 0)
        {
            Die();
        }
        hitSound.PlayOneShot(audioClip, 1f);
        // Обновляем UI
        UpdateUI();
    }

    void Die()
    {
        alive = false;
        // Логика при смерти игрока
        Debug.Log("Player died!");
    }
}