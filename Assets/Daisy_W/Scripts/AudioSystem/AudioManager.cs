using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Unity.VisualScripting;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public sound[] musicSounds, sfxSounds;
    public AudioSource musicSource, sfxSource;
    private Coroutine fadeCoroutine;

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
        if (s != null && musicSource.clip != s.clip)
        {
            if (fadeCoroutine != null) // If a fade is already in progress, stop it  
            {
                StopCoroutine(fadeCoroutine);
            }
            fadeCoroutine = StartCoroutine(FadeOutAndIn(s.clip));
        }
    }

    private IEnumerator FadeOutAndIn(AudioClip newClip)
    {
        // Fade out  
        float fadeDuration = 1f; // Set your fade duration  
        float startVolume = musicSource.volume; // Get the starting volume
        for (float t = 0; t < fadeDuration; t += Time.deltaTime)
        {
            musicSource.volume = Mathf.Lerp(startVolume, 0, t / fadeDuration);
            yield return null;
        }

        musicSource.Stop(); // Stop the music after fading out  
        musicSource.clip = newClip; // Change to new clip  
        musicSource.Play(); // Play the new clip  

        // Fade in  
        for (float t = 0; t < fadeDuration; t += Time.deltaTime)
        {
            musicSource.volume = Mathf.Lerp(0, startVolume, t / fadeDuration);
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

