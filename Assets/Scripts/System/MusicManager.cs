using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance {get; private set;}

    [Header("Fuentes de audio")]
    [SerializeField] private AudioSource sourceA;
    [SerializeField] private AudioSource sourceB;

    [Header("Ajustes")]
    [SerializeField][Range(0f,1f)]  private float masterMusicVolume = 0.65f;
    [SerializeField] private float fadeDuration = 0.8f;
    [SerializeField] private bool resumeSavedPositions = true;

    private AudioSource activeSource;
    private AudioSource inactiveSource;

    private Coroutine fadeRoutine;

    private readonly Dictionary<AudioClip,int> savedSamplePositions = new Dictionary<AudioClip, int>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if(sourceA == null) sourceA = gameObject.AddComponent<AudioSource>();
        if(sourceB == null) sourceB = gameObject.AddComponent<AudioSource>();

        ConfigureSource(sourceA);
        ConfigureSource(sourceB);

        activeSource = sourceA;
        inactiveSource = sourceB;

    }

    private void ConfigureSource(AudioSource src)
    {
        src.loop = true;
        src.playOnAwake = false;
        src.spatialBlend = 0f;
        src.volume = 0f;
    }

    public void PlayMusic(AudioClip newClip, float costumfade = -1f)
    {
        if(newClip == null) return;

        //if ya esta sonando exactamente este clip, no lo reiniciamos
        if(activeSource.clip == newClip && activeSource.isPlaying) return;

        float duration = costumfade >= 0f ? costumfade:fadeDuration;

        if (resumeSavedPositions && activeSource.clip != null && activeSource.isPlaying)
        {
            savedSamplePositions[activeSource.clip] = activeSource.timeSamples;
        }

        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
        }

        fadeRoutine = StartCoroutine(CrossFadeRoutine(newClip,duration));
    }

    public void ClearSavePotition(AudioClip clip)
    {
        if (clip != null && savedSamplePositions.ContainsKey(clip))
        {
            savedSamplePositions.Remove(clip);
        }
    }

    public void ClearAllSavedPositions()
    {
        savedSamplePositions.Clear();
    }

    public void SetMusicVolume(float volume)
    {
        masterMusicVolume = Mathf.Clamp01(volume);

        if (activeSource != null && activeSource.isPlaying)
        {
            activeSource.volume = masterMusicVolume;
        }
    }

    private IEnumerator CrossFadeRoutine(AudioClip nextClip, float duration)
    {
        inactiveSource.clip = nextClip;
        inactiveSource.volume = 0f;
        inactiveSource.Play();

        if(resumeSavedPositions && nextClip.samples > 0 && savedSamplePositions.TryGetValue(nextClip, out int savedSample))
        {
            inactiveSource.timeSamples = Mathf.Clamp(savedSample, 0, nextClip.samples -1);
        }

        float starActiveVol = activeSource.volume;
        float elapse = 0f;

        if (duration <= 0f)
        {
            activeSource.Stop();
            activeSource.clip = null;
            activeSource.volume = 0f;
            inactiveSource.volume = masterMusicVolume;
            SwapSoruces();
            yield break;
        }

        while (elapse < duration)
        {
            elapse += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapse/duration);

            activeSource.volume = Mathf.Lerp(starActiveVol, 0f, t);
            inactiveSource.volume = Mathf.Lerp(0f, masterMusicVolume, t);

            yield return null;
        }

        activeSource.Stop();
        activeSource.clip = null;
        activeSource.volume = 0f;
        inactiveSource.volume = masterMusicVolume;

        SwapSoruces();
        fadeRoutine = null;
    }

    private void SwapSoruces()
    {
        AudioSource temp = activeSource;
        activeSource = inactiveSource;
        inactiveSource = temp;
    }
}
