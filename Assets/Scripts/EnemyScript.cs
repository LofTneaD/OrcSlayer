using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyScript : MonoBehaviour
{
    private int HP = 100;    
    public Slider healthBar;
    public GameObject enemy;

    void Update()
    {
        healthBar.value = HP;
    }
    public void TakeDamage(int damage)
    {
        HP -= damage;

        if (HP < 0)
        {
            Destroy(enemy);
        }
    }
}
