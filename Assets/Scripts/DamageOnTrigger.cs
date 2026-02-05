using UnityEngine.UI;
using UnityEngine;

public class DamageOnTrigger : MonoBehaviour
{
    public static int counter = 0;
    public Text textCounterOne;
    public Text textCounterTwo;
    public AudioClip hit;
    private AudioSource audioSource;
    public int damage = 20;
    private int count = 0;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        counter = 0;
        textCounterOne.text = counter.ToString();   
        textCounterTwo.text = counter.ToString();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Получаем компонент здоровья объекта
        if (other.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("Hit!" + count);
            count+=1;
            counter+=1;
            UpdateUI();
            //other.GetComponent<EnemyScript>().TakeDamage(damage);
            Health enemyHealth = other.gameObject.GetComponent<Health>();
            // Если компонент здоровья найден, вызываем функцию получения урона
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
                audioSource.PlayOneShot(hit, 1f);
            }
        }        
    }
    void UpdateUI()
    {
        textCounterOne.text = counter.ToString(); 
        textCounterTwo.text = "Счет - " + counter.ToString();
    }
}
