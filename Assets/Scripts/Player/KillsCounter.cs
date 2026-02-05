using UnityEngine;
using UnityEngine.UI;

public class KillsCounter : MonoBehaviour
{
    public static int counter = 0;
    public Text textCounter;
    void Start()
    {
        counter = 0;
        textCounter.text = counter.ToString();   
    }
    
    void Update()
    {
        
    }

}
