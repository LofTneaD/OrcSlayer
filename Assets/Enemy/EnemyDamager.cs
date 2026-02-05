using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDamager : MonoBehaviour
{
    int damage = 5;
    private void OnTriggerEnter(Collider other)
    {
        // Получаем компонент здоровья объекта
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("Hited!");
            //other.GetComponent<EnemyScript>().TakeDamage(damage);
            PlayerStats playerHealth = other.gameObject.GetComponent<PlayerStats>();
            // Если компонент здоровья найден, вызываем функцию получения урона
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
        }        
    }
}
