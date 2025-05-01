using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public sound[] musicSounds, sfxSounds;
    public AudioSource musicSource, sfxSource;
    private Coroutine fadeCoroutine;

    //记录当前播放时间
    private float currentPlaybackTime = 0f;

    public void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayMusic(string name)
    {
        sound s = Array.Find(musicSounds, x => x.name == name);

        if (s != null)
        {
            if (musicSource.clip == s.clip)
            {
                //musicSource.Play();
                //Debug.Log("Playing same music: " + s.name);
            }
            else
            {
                //Debug.Log("Playing music: " + s.name);
                if (fadeCoroutine != null)
                {
                    StopCoroutine(fadeCoroutine);
                }
                fadeCoroutine = StartCoroutine(FadeOutAndIn(s.clip));
            }

        }
    }

    private IEnumerator FadeOutAndIn(AudioClip newClip)
    {
        // 确保音频已加载
        newClip.LoadAudioData();
        while (newClip.loadState != AudioDataLoadState.Loaded)
            yield return null;

        // Fade out
        float midVolume = 0.1f;
        float fadeDuration = 1f;
        float startVolume = musicSource.volume;
        for (float t = 0; t < fadeDuration; t += Time.deltaTime)
        {
            musicSource.volume = Mathf.Lerp(startVolume, midVolume, t / fadeDuration);
            yield return null;
        }

        // 保存当前播放进度（如果是切换音乐而不是首次播放）
        if (musicSource.isPlaying && musicSource.clip != null)
        {
            currentPlaybackTime = musicSource.time;
        }
        musicSource.clip = newClip;
        // 设置新音乐的播放位置（不超过音乐长度）
        float startTime = Mathf.Min(currentPlaybackTime, newClip.length - 0.1f);
        Debug.Log("Start time: " + startTime);
        musicSource.time = startTime;
        musicSource.Play();

        // Fade in
        for (float t = 0; t < fadeDuration; t += Time.deltaTime)
        {
            musicSource.volume = Mathf.Lerp(midVolume, startVolume, t / fadeDuration);
            yield return null;
        }
    }

    public void PlaySfx(string name)
    {
        sound s = Array.Find(sfxSounds, x => x.name == name);
        if (s != null)
        {
            sfxSource.PlayOneShot(s.clip);
        }
    }

    public void ToggleMusic()
    {
        musicSource.mute = !musicSource.mute;
    }

    public void ToggleSFX()
    {
        sfxSource.mute = !sfxSource.mute;
    }

    public void MusicVolume(float volume)
    {
        musicSource.volume = volume;
    }

    public void SFXVolume(float volume)
    {
        sfxSource.volume = volume;
    }
}