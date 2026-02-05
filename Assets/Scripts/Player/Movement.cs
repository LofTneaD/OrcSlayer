using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using YG;

public class Movement : MonoBehaviour
{    
    public Text deathCount;
    public Text deathTime;
    public GameObject liveCanvas;
    public GameObject deathCanvas;
    //public Text textPause;
    //private bool pause = false;
    private bool isAttacking = false;
    private float attackTimer; // Таймер для отслеживания длительности атаки
    public CharacterController controller;
    public Transform groundChecker;
    public float groundDistance = 0.2f;
    public LayerMask groundMask;
    public PlayerStats playerStats;
    bool isGrounded;    
    float speed;
    float fastSpeed = 6f;
    public float gravity = -9.81f;
    public static float liveTime;


    public Collider triggerCollider;

    Vector3 velocity;    
    
    private Animator @animator;
    void Start()
    {        
        @animator = GetComponent<Animator>();
        triggerCollider.isTrigger = false;
        speed = 4f;        
    }

    
    void Update()
    {     
        if (PlayerStats.alive == true)
            HandleInput();
        else
            Die();
        
    }
    void AttackOn()
    {
        isAttacking = true; // Устанавливаем флаг атаки
        speed = 1f;
        triggerCollider.isTrigger = true;
        @animator.SetBool("attack",true);
        attackTimer = 0.93f;
    }
    void AttackOff()
    {
        isAttacking = false; // Сбрасываем флаг атаки
        speed = 4f;
        triggerCollider.isTrigger = false;
        @animator.SetBool("attack",false);
    }
    public void Hit()
    {}
    public void Shoot()
    {}
    public void FootR()
    {}
    public void FootL()
    {}
    public void Land()
    {}

    void HandleInput()
    {
        /*if (Input.GetKeyDown(KeyCode.Escape) | Input.GetKeyDown(KeyCode.P))
            PauseSwitch();*/

        isGrounded = Physics.CheckSphere(groundChecker.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(x, 0f, z);              //по глобальным координатам
        //Vector3 move = transform.right * x + transform.forward * z;     по локальным координатам


        //controller.Move(move * speed * Time.deltaTime);

        //transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), 0.15f); // поворот в сторону движения
        
        if(x != 0 || z != 0) 
        {            
            transform.rotation = Quaternion.LookRotation(move);
            @animator.SetBool("move", true);
        }
        if (x == 0 && z == 0)
            @animator.SetBool("move", false);

        if (Input.GetKeyDown(KeyCode.Space))       
        { 
            controller.Move(move * fastSpeed * Time.deltaTime);
            @animator.SetBool("sprint", true);    
        }
        else //(Input.GetKeyUp(KeyCode.Space))     
        {   
            controller.Move(move * speed * Time.deltaTime);   
            @animator.SetBool("sprint", false);
        }

        if (Input.GetMouseButton(0))
        {
            if (!isAttacking) // Если атака еще не выполняется
            {
                AttackOn();
            }
        }
        // Обновляем таймер атаки, если атака выполняется
        if (isAttacking)
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0)
            {
                AttackOff();
            }
        }
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime); 

        liveTime += Time.deltaTime;
    }
    void Die()
    {        
        speed = 0;
        @animator.SetBool("Die",true);
        CharacterController.Destroy(controller);
        Invoke("ShowDeathScreen", 1.5f);
    }/*
    void PauseSwitch()
    {
        if (pause == true)
        {
            Time.timeScale = 0;
            pause = false;
            textPause.text = "";
        }
        else if (pause == false)
        {
            Time.timeScale = 1;
            pause = true;
            textPause.text = "Пауза";
        }
    }*/
    public void ShowDeathScreen()
    {
        Time.timeScale = 0;
        liveCanvas.SetActive(false);
        deathCanvas.SetActive(true);
        deathTime.text = "Время жизни - " + liveTime.ToString("F2");   
    }
}
