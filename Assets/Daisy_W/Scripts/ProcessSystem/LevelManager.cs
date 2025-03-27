using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    ProcessManager processManager;
    public float levelTargetScore = 100;
    public float currentScore = 0;
    void Start()
    {
        processManager = FindObjectOfType<ProcessManager>();
    }

    void Update()
    {

    }
}
