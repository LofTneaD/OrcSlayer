using UnityEngine;
using UnityEngine.AI;

public class NPCStunController : MonoBehaviour
{
    public float stunDuration = 2f; // Длительность ошеломления
    private bool isStunned = false; // Флаг ошеломления
    private float stunTimer = 0f; // Таймер ошеломления
    private NavMeshAgent agent;
    private Animator animator;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (isStunned)
        {
            stunTimer -= Time.deltaTime;
            if (stunTimer <= 0f)
            {
                RecoverFromStun();
            }
        }
    }

    public void ApplyStun()
    {
        if (!isStunned)
        {
            isStunned = true;
            stunTimer = stunDuration;
            agent.isStopped = true; // Останавливаем движение
            animator.SetBool("isStunned", true); // Включаем анимацию ошеломления
        }
    }

    private void RecoverFromStun()
    {
        isStunned = false;
        agent.isStopped = false; // Возобновляем движение
        animator.SetBool("isStunned", false); // Выключаем анимацию ошеломления
    }

    public bool IsStunned()
    {
        return isStunned;
    }
}