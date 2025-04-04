using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using EasyTransition;

public class StartScene : MonoBehaviour
{
    public string TransitionName;
    public void StartGame()
    {
        TransitionManager.Instance.LoadScene(1, TransitionName, 0f);
    }
}
