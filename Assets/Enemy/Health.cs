using UnityEngine;
using UnityEngine.AI;

public class Health : MonoBehaviour
{
    private AudioSource audioSource;
    public AudioClip audioClip;
    private int maxHealth = 20;
    public int currentHealth;
    public bool alive = true;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;        
        // Проверяем, не закончилось ли здоровье
        if (currentHealth <= 0)
        {
            alive = false;
            //Die();
        }        
    }

    // Функция смерти
    /*
    void Die()
    {
        // Допустим, что объект просто уничтожается при смерти
        Destroy(gameObject);
        
    }*/
}
