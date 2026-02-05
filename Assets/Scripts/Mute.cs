using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mute : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {}
    void Update()
    {}
    public void MuteOn()
    {        
        AudioListener.pause = false;
    }
    public void MuteOff()
    {        
        AudioListener.pause = true;
    }
}
