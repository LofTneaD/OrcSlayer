using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageZone : MonoBehaviour
{
    public int damageAmount = 25; // Количество урона, который наносится при входе в зону триггера


    void OnTriggerEnter(Collider other)
    {  
        // Проверяем, что в зону триггера вошел объект с компонентом здоровья
        Health health = other.GetComponent<Health>();
        if (health != null)
        {
            Debug.Log("it's alive" + " " + (health.currentHealth - damageAmount));
            // Если объект имеет компонент здоровья, применяем урон

                health.TakeDamage(damageAmount);
        }
    }
}
