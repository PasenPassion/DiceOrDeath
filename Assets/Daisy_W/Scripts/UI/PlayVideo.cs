using EasyTransition;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class PlayVideo : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject skipButton;
    public string TransitionName;
    void Start()
    {
        videoPlayer.loopPointReached += EndReached;
        if (PlayerPrefs.HasKey("isPlayed"))
        {
            if (PlayerPrefs.GetInt("isPlayed") == 1)
                skipButton.SetActive(true);
        }
        else
        {
            skipButton.SetActive(false);
        }
    }
    void EndReached(VideoPlayer vp)
    {
        PlayerPrefs.SetInt("isPlayed", 1);
        CloseVideo();
    }
    private void OnDestroy()
    {
        videoPlayer.loopPointReached -= EndReached;
    }
    public void CloseVideo()
    {
        TransitionManager.Instance.LoadScene("main", TransitionName, 0f);
    }
}
