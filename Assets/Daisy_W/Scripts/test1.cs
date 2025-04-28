using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class test1 : MonoBehaviour
{
    private void OnApplicationQuit()
    {

        Debug.Log("Application Quit");
    }
    private void OnDestroy()
    {
        Debug.Log("Object Destroyed");
    }
    private void OnDisable()
    {
        Debug.Log("Object Disabled");
    }
}
