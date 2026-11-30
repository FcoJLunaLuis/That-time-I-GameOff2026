using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance {get; private set;}

    [Header("Fade UI")]
    [SerializeField] private CanvasGroup fadeCanvas;
    [SerializeField] private Canvas canvas;
    [SerializeField] private float fadeDuration = 0.25f;

    private bool isTransitioning = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        if (fadeCanvas != null)
        {
            fadeCanvas.alpha = 0f;
            canvas.enabled = true;
            fadeCanvas.blocksRaycasts = false;
        }
    }

    public void LoadScene(string sceneName)
    {
        if (!isTransitioning)
        {
            canvas.enabled = true;
            StartCoroutine(TransitionRoutine(sceneName));
        }
    }

    private IEnumerator TransitionRoutine(string sceneName)
    {
        isTransitioning = true;
        Time.timeScale = 1f;

        if (fadeCanvas != null)
        {
            fadeCanvas.blocksRaycasts = true;
            yield return StartCoroutine(Fade(0f, 1f));
        }

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
        if (fadeCanvas != null)
        {
            yield return StartCoroutine(Fade(1f,0f));
        }

        fadeCanvas.blocksRaycasts = false;
        isTransitioning = false;
    }

    private IEnumerator Fade(float startAlpha, float endAlpha)
    {
        float elapse = 0f;
        while (elapse < fadeDuration)
        {
            elapse += Time.unscaledDeltaTime;
            fadeCanvas.alpha = Mathf.Lerp(startAlpha, endAlpha, elapse / fadeDuration);
            yield return null;
        }

        fadeCanvas.alpha = endAlpha;
    }
}
