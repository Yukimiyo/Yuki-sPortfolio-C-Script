using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    public AudioSource bgmSource;
    public AudioSource seSource;

    public float bgmVolume = 1f;
    public float seVolume = 1f;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        bgmVolume = PlayerPrefs.GetFloat("BGMVolume", 1f);
        seVolume = PlayerPrefs.GetFloat("SEVolume", 1f);

        ApplyVolume();
    }

    public void ApplyVolume()
    {
        bgmSource.volume = bgmVolume;
        seSource.volume = seVolume;
    }

    public void SetBGMVolume(float value)
    {
        bgmVolume = value;
        PlayerPrefs.SetFloat("BGMVolume", value);
        ApplyVolume();
    }

    public void SetSEVolume(float value)
    {
        seVolume = value;
        PlayerPrefs.SetFloat("SEVolume", value);
        ApplyVolume();
    }

    public void PlaySE(AudioClip clip)
    {
        seSource.PlayOneShot(clip, seVolume);
    }

    public void PlayBGM(AudioClip clip)
    {
        if (bgmSource.clip == clip) return;

        bgmSource.clip = clip;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        bgmSource.Stop();
    }
}