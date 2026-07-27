using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class VideoManager : MonoBehaviour
{
    public VideoPlayer videoPlayer;  // El VideoPlayer que estás usando para reproducir el video.

    // Start is called before the first frame update
    void Start()
    {
        // Asegúrate de que el VideoPlayer esté asignado en el Inspector
        if (videoPlayer != null)
        {
            // Suscribirse al evento loopPointReached que se llama cuando el video termina
            videoPlayer.loopPointReached += OnVideoFinished;
        }
        else
        {
            Debug.LogError("No se ha asignado el VideoPlayer en el Inspector.");
        }
    }

    // Este método se llamará cuando el video haya terminado
    void OnVideoFinished(VideoPlayer vp)
    {
        // Carga la siguiente escena (se asume que ya tienes escenas en Build Settings)
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.LogWarning("No hay más escenas para cargar.");
        }
    }

    // Si quieres, también puedes permitir que el video termine por sí mismo o tener un botón para continuar.
    // Si decides no usar el evento loopPointReached, puedes crear otro método que cargue la escena en otro momento.
}