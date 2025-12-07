using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class hello : MonoBehaviour
{
    public AK.Wwise.Event soundEvent;


    void Update()
    {
        keyboardInput();
    }
    void keyboardInput()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            soundEvent.Post(gameObject);
        }
    }
}
