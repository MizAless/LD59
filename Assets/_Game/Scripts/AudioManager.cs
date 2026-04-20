using UnityEngine;
using System.Collections.Generic;


public static class AudioManager
{
    private static AudioSource _musicSource;
    private static AudioSource _sfxSource;
    private static Dictionary<string, AudioClip> _sounds = new Dictionary<string, AudioClip>();
    private static GameObject _audioObject;
    private static float _masterVolume = 1f;
    private static float _musicVolume = 1f;
    private static float _sfxVolume = 1f;

    public static float MasterVolume
    {
        get => _masterVolume;
        set
        {
            _masterVolume = Mathf.Clamp01(value);
            UpdateVolumes();
        }
    }

    public static float MusicVolume
    {
        get => _musicVolume;
        set
        {
            _musicVolume = Mathf.Clamp01(value);
            UpdateVolumes();
        }
    }

    public static float SFXVolume
    {
        get => _sfxVolume;
        set
        {
            _sfxVolume = Mathf.Clamp01(value);
            UpdateVolumes();
        }
    }


    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        if (_audioObject != null) return;

        _audioObject = new GameObject("AudioManager");
        Object.DontDestroyOnLoad(_audioObject);
        
        _musicSource = _audioObject.AddComponent<AudioSource>();
        _musicSource.loop = true;
        _musicSource.playOnAwake = false;
        _musicSource.Stop();
        
        _sfxSource = _audioObject.AddComponent<AudioSource>();
        _sfxSource.loop = false;
        _sfxSource.playOnAwake = false;
    }
    
    public static void AddSound(string soundName, AudioClip clip)
    {
        if (_sounds.ContainsKey(soundName))
        {
            Debug.LogWarning($"Звук '{soundName}' уже существует. Будет заменен.");
            _sounds[soundName] = clip;
        }
        else
        {
            _sounds.Add(soundName, clip);
        }
    }
    
    public static void AddSounds(Dictionary<string, AudioClip> sounds)
    {
        foreach (var sound in sounds)
        {
            AddSound(sound.Key, sound.Value);
        }
    }
    
    public static void PlaySFX(string soundName, float volumeMultiplier = 1f)
    {
        if (!_sounds.TryGetValue(soundName, out AudioClip clip))
        {
            Debug.LogError($"Звук '{soundName}' не найден!");
            return;
        }

        if (_sfxSource != null)
        {
            float finalVolume = _masterVolume * _sfxVolume * Mathf.Clamp01(volumeMultiplier);
            _sfxSource.PlayOneShot(clip, finalVolume);
        }
    }
    
    public static void PlaySFXRandomPitch(string soundName, float minPitch = 0.8f, float maxPitch = 1.2f,
        float volumeMultiplier = 1f)
    {
        if (!_sounds.TryGetValue(soundName, out AudioClip clip))
        {
            Debug.LogError($"Звук '{soundName}' не найден!");
            return;
        }

        float randomPitch = Random.Range(minPitch, maxPitch);

        // Создаем временный GameObject для звука с случайным pitch
        GameObject tempGO = new GameObject($"TempSFX_{soundName}_{randomPitch}");
        AudioSource tempSource = tempGO.AddComponent<AudioSource>();

        float finalVolume = _masterVolume * _sfxVolume * Mathf.Clamp01(volumeMultiplier);
        tempSource.volume = finalVolume;
        tempSource.pitch = randomPitch;
        tempSource.PlayOneShot(clip);

        Object.Destroy(tempGO, clip.length);
    }
    
    public static void PlayMusic(string soundName, float fadeInTime = 0f)
    {
        if (!_sounds.TryGetValue(soundName, out AudioClip clip))
        {
            Debug.LogError($"Музыка '{soundName}' не найдена!");
            return;
        }

        if (_musicSource.isPlaying)
        {
            StopMusic(fadeInTime);
        }

        _musicSource.clip = clip;
        _musicSource.volume = 0;
        _musicSource.Play();

        if (fadeInTime > 0)
        {
            FadeInMusic(fadeInTime);
        }
        else
        {
            _musicSource.volume = _masterVolume * _musicVolume;
        }
    }
    
    public static void StopMusic(float fadeOutTime = 0f)
    {
        if (fadeOutTime > 0)
        {
            FadeOutMusic(fadeOutTime);
        }
        else
        {
            _musicSource.Stop();
        }
    }
    
    public static void PauseMusic()
    {
        _musicSource.Pause();
    }
    
    public static void ResumeMusic()
    {
        _musicSource.UnPause();
    }
    
    public static void ClearAllSounds()
    {
        _sounds.Clear();
    }
    
    private static void FadeInMusic(float duration)
    {
        if (_audioObject == null) return;

        var fadeCoroutine = FadeVolume(_musicSource, 0, _masterVolume * _musicVolume, duration);
        _audioObject.GetComponent<MonoBehaviour>()?.StartCoroutine(fadeCoroutine);
    }

    private static void FadeOutMusic(float duration)
    {
        if (_audioObject == null) return;

        var fadeCoroutine = FadeVolume(_musicSource, _musicSource.volume, 0, duration);
        _audioObject.GetComponent<MonoBehaviour>()?.StartCoroutine(fadeCoroutine);
    }

    private static System.Collections.IEnumerator FadeVolume(AudioSource source, float startVolume, float endVolume,
        float duration)
    {
        float elapsed = 0;
        source.volume = startVolume;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            source.volume = Mathf.Lerp(startVolume, endVolume, t);
            yield return null;
        }

        source.volume = endVolume;
        if (endVolume == 0)
        {
            source.Stop();
        }
    }

    private static void UpdateVolumes()
    {
        if (_musicSource != null)
        {
            _musicSource.volume = _masterVolume * _musicVolume;
        }

        if (_sfxSource != null)
        {
            _sfxSource.volume = _masterVolume * _sfxVolume;
        }
    }

    public static bool IsMusicPlaying()
    {
        return _musicSource != null && _musicSource.isPlaying;
    }
}