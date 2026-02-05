using UnityEngine;

public class SilenceOfFocusless : MonoBehaviour
{
    AudioSource music;
    bool m_Play = false;
    void Start()
    {
        music = GetComponent<AudioSource>();      
        music.Stop();  
        Silence(true);
        Time.timeScale = 0;
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Silence(false);
            Time.timeScale = 1;

            if (m_Play == false)
            {
                m_Play = true;
                music.Play();
            }
        }
    }
    public void AfterRound()
    {
        Silence(true);
        Time.timeScale = 0;
    }
    void OnApplicationFocus(bool hasFocus)
    {
        Silence(!hasFocus);  
        if (hasFocus)
            Time.timeScale = 1;
        else
            Time.timeScale = 0;
    }

    void OnApplicationPause(bool isPaused)
    {
        Silence(isPaused);
        Time.timeScale = 0;
    }

    private void Silence(bool silence)
    {
        AudioListener.pause = silence;        
        // Or / And
        //AudioListener.volume = silence ? 0 : 1;
    }

}
