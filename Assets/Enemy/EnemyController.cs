using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;


public class EnemyController : MonoBehaviour
{
    public Collider enemyCollider;
    GameObject player; // Ссылка на игрока
    public float attackDistance = 2f; // Расстояние для атаки
    public float attackDelay = 1f; // Задержка между атаками
    public Collider triggerCollider;  
    Health health;  
        
    public GameObject enemy;
    private Animator enemyAnimator;
    private NavMeshAgent agent;
    private float nextAttackTime;

    void Start()
    {/*
        sprite = GetComponent<SpriteRenderer>();
        Color color= sprite.material.color;
        color.a = 0f;
        sprite.material.color = color;*/        

        health = GetComponent<Health>();
        player = GameObject.FindGameObjectWithTag("Player");
        triggerCollider.isTrigger = false;
        enemyAnimator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        agent.stoppingDistance = attackDistance;

    }

    void Update()
    {
        if (health.alive)
            MoveNPC();
        else
            Die();
        
    }

    void AttackPlayerOn()
    {
        if (Time.time >= nextAttackTime)
        {
            agent.speed = 1;
            triggerCollider.isTrigger = true;
            enemyAnimator.SetBool("Attack", true);
            // Ваш код атаки игрока здесь
            //Debug.Log("Attacking player!");
            
            // Обновляем время следующей атаки
            nextAttackTime = Time.time + attackDelay;
            Invoke("AttackPlayerOff", 0.75f);
        }
    }
    void AttackPlayerOff()
    {
        agent.speed = 4;
        enemyAnimator.SetBool("Attack", false);
        triggerCollider.isTrigger = false;
    }    
    void MoveNPC()
    {
        transform.LookAt(player.transform.position); 

        float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);

        // Если игрок в пределах дистанции преследования, преследуем его
        
        agent.SetDestination(player.transform.position);
        enemyAnimator.SetBool("Move", true); // Устанавливаем параметр анимации для бега

        // Если игрок в пределах дистанции атаки, атакуем его
        if (distanceToPlayer <= attackDistance)
        {
            AttackPlayerOn();
        }
    }
    void Die()
    {        
        AttackPlayerOff();  
        Destroy(agent);
        Destroy(enemyCollider);
        enemyAnimator.SetBool("Die", true);
        Destroy(gameObject, 5f);
    }
    
}
