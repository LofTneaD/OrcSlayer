using UnityEngine.SceneManagement;
using UnityEngine;

public class SwitchScene : MonoBehaviour
{
    public GameObject canvas;
    public GameObject twiceCanvs;
    public void ScenLoad(int numbScene)
    {
        SceneManager.LoadScene(numbScene);
    }
    public void PlayButton()
    {
        canvas.SetActive(false);
        twiceCanvs.SetActive(true);
    }

    public void PlayButtonBack()
    {
        canvas.SetActive(true);
        twiceCanvs.SetActive(false);
    }

    public void LoadNature()
    {
        SceneManager.LoadScene(1);
        Time.timeScale = 1;
        PlayerStats.alive = true;
        Movement.liveTime = 0;
        DamageOnTrigger.counter = 0;
    }
    
    public void LoadCastle()
    {
        SceneManager.LoadScene(2);
        Time.timeScale = 1;
        PlayerStats.alive = true;
        Movement.liveTime = 0;
        DamageOnTrigger.counter = 0;
    }
    
    public void Menu()
    {
        SceneManager.LoadScene(0);
    }
}
