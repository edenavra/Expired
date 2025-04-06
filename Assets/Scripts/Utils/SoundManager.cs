using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Manages all game sounds including background music and sound effects across scenes.
/// </summary>
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    public enum SoundType
    {
        Background,
        Lose,
        WinSpray,
        WinClap,
        EatGood,
        EatBad
    }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource backgroundMusicSource;
    [SerializeField] private int maxAudioSources = 10;
    private AudioSource[] _audioSources;
    private int _currentAudioSourceIndex = 0;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip backgroundMusicClip;
    [SerializeField] private AudioClip deathClip;
    [SerializeField] private AudioClip victorySprayClip;
    [SerializeField] private AudioClip victoryClapClip;
    [SerializeField] private AudioClip eatGoodClip;
    [SerializeField] private AudioClip eatBadClip;

    private Dictionary<SoundType, AudioClip> soundClips;
    private bool _gameStarted = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (backgroundMusicSource == null)
        {
            backgroundMusicSource = gameObject.AddComponent<AudioSource>();
        }

        _audioSources = new AudioSource[maxAudioSources];
        for (int i = 0; i < maxAudioSources; i++)
        {
            _audioSources[i] = gameObject.AddComponent<AudioSource>();
        }

        soundClips = new Dictionary<SoundType, AudioClip>
        {
            { SoundType.Background, backgroundMusicClip },
            { SoundType.Lose, deathClip },
            { SoundType.WinSpray, victorySprayClip },
            { SoundType.WinClap, victoryClapClip },
            { SoundType.EatGood, eatGoodClip },
            { SoundType.EatBad, eatBadClip }
        };
    }

    private void Start()
    {
        _gameStarted = true;
        PlayBackgroundMusic();
    }

    public void PlaySound(SoundType soundType, Transform objTransform, bool isSpatial = false, float delay = 0, float volume = 0.8f, bool isLoop = false, float pitch = 1f)
    {
        if (!_gameStarted || !soundClips.TryGetValue(soundType, out AudioClip clip) || clip == null)
        {
            Debug.LogWarning($"Sound '{soundType}' not found or game not started.");
            return;
        }

        var audioSource = _audioSources[_currentAudioSourceIndex];
        _currentAudioSourceIndex = (_currentAudioSourceIndex + 1) % _audioSources.Length;

        audioSource.transform.position = objTransform.position;
        audioSource.spatialBlend = isSpatial ? 1f : 0f;
        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.loop = isLoop;
        audioSource.pitch = pitch;
        audioSource.PlayDelayed(delay);
    }

    public void PlayVictorySequence(Transform objTransform)
    {
        StartCoroutine(PlayVictoryCoroutine(objTransform));
    }

    private IEnumerator PlayVictoryCoroutine(Transform objTransform)
    {
        PlaySound(SoundType.WinSpray, objTransform);
        yield return new WaitForSeconds(victorySprayClip.length);
        PlaySound(SoundType.WinClap, objTransform);
    }

    public void PlayBackgroundMusic()
    {
        if (backgroundMusicSource != null && backgroundMusicClip != null && !backgroundMusicSource.isPlaying)
        {
            Debug.LogWarning("started music");
            backgroundMusicSource.clip = backgroundMusicClip;
            backgroundMusicSource.loop = true;
            backgroundMusicSource.spatialBlend = 0f;
            backgroundMusicSource.volume = 0.5f;
            backgroundMusicSource.Play();
        }
    }

    public void StopBackgroundMusic()
    {
        if (backgroundMusicSource != null && backgroundMusicSource.isPlaying)
        {
            backgroundMusicSource.Stop();
        }
    }
    
    public void ResumeBackgroundMusic()
    {
        if (backgroundMusicSource != null && !backgroundMusicSource.isPlaying)
        {
            PlayBackgroundMusic();
        }
    }
}
