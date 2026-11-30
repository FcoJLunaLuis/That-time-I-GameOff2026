using UnityEngine;

public class SceneMusicTrigger : MonoBehaviour
{
    [Header("Musica de la escena")]
    [SerializeField] private AudioClip sceneMusic;

    [Tooltip("Usa -1 para respetar el fade por defecto de musicManager")]
    [SerializeField] private float costumFadeDuration = 0f;
    [SerializeField] private bool playOnStart = true;


    private void Start()
    {
        if (playOnStart)
        {
            PlaySceneMusic();
        }
    }

    public void PlaySceneMusic()
    {
        if (MusicManager.Instance == null || sceneMusic == null ) return;
        {
            MusicManager.Instance.PlayMusic(sceneMusic, costumFadeDuration);
        }
    }
}
