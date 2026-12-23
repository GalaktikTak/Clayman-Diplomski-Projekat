using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestLevelRespawn : MonoBehaviour
{
    [SerializeField] Transform t1;
    [SerializeField] Transform t2;
    [SerializeField] Transform t3;
    
    void Update()
    {
        // 1. Get the name of the key pressed this frame
        string keyPressed = Input.inputString;

        if (!string.IsNullOrEmpty(keyPressed))
        {
            // 2. Use the string variable in your switch statement
            switch (keyPressed)
            {
                case "1":
                    transform.position = t1.position;
                    break;
                case "2":
                    transform.position = t2.position;
                    break;
                case "3":
                    transform.position = t3.position;
                    break;
                default:
                    // Handle other keys or do nothing
                    break;
            }
        }
    }
}
