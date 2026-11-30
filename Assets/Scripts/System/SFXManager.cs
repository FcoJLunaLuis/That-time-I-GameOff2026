using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance {get; private set;}

    [Header("Clip que suena")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] [Range(0f,1f)] private float sfxVolume = 0.5f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        if(sfxSource == null) sfxSource = gameObject.AddComponent<AudioSource>();

        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;
    }

    public void PlaySFX(AudioClip clip, float volumeScale = 1f, float minPitch = 0.9f, float maxPitch = 1.04f)
    {
        if (clip == null || sfxSource == null) return;

        sfxSource.pitch = Random.Range(minPitch, maxPitch);
        sfxSource.PlayOneShot(clip, sfxVolume*volumeScale);
    }

}
