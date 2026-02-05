using UnityEngine;
using UnityEngine.UI;
public class PauseMethod : MonoBehaviour
{
    public Text textPause;
    bool pause = false;
    void Update()
    {
        if ((pause == true) && Input.GetKey(KeyCode.P))
        {
            Time.timeScale = 0;
            pause = false;
            textPause.text = "";
        }
        if ((pause == false) && Input.GetKey(KeyCode.P))
        {
            Time.timeScale = 1;
            pause = true;
            textPause.text = "Пауза";
        }
    }
}
