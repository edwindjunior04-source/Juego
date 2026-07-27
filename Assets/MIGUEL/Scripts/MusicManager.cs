using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para acceder a la escena activa

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [SerializeField]
    private MusicLibrary musicLibrary;
    [SerializeField]
    private AudioSource musicSource;

    // Lista de escenas donde se reproducirá música
    [SerializeField]
    private List<string> scenesWithMusic;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    private void Start()
    {
        // Verificar si la música debe ser reproducida en la escena actual
        CheckSceneForMusic();
    }

    private void OnLevelWasLoaded(int level)
    {
        // Verificar si la música debe ser reproducida cuando una nueva escena es cargada
        CheckSceneForMusic();
    }

    // Comprobar si la música debe ser reproducida según la escena actual
    private void CheckSceneForMusic()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        // Verificar si la escena actual está en la lista de escenas que tienen música
        if (scenesWithMusic.Contains(currentScene))
        {
            if (!musicSource.isPlaying)
            {
                PlayMusic("Menu Inicial"); // Asegúrate de que el nombre de la pista sea el correcto
            }
        }
        else
        {
            musicSource.Stop(); // Detener la música si no estamos en una escena que la necesita
        }
    }

    public void PlayMusic(string trackName, float fadeDuration = 0.5f)
    {
        StartCoroutine(AnimateMusicCrossfade(musicLibrary.GetClipFromName(trackName), fadeDuration));
    }

    IEnumerator AnimateMusicCrossfade(AudioClip nextTrack, float fadeDuration = 0.5f)
    {
        // Primer fade-out (desvanecer la música actual)
        float percent = 0;
        while (percent < 1)
        {
            percent += Time.deltaTime * 1 / fadeDuration;
            musicSource.volume = Mathf.Lerp(1f, 0, percent);
            yield return null;
        }

        // Reemplazar el clip y comenzar a reproducir la nueva música
        musicSource.clip = nextTrack;
        musicSource.Play();

        // Segundo fade-in (subir el volumen de la nueva música)
        percent = 0;
        while (percent < 1)
        {
            percent += Time.deltaTime * 1 / fadeDuration;
            musicSource.volume = Mathf.Lerp(0, 1f, percent);
            yield return null;
        }
    }
}

