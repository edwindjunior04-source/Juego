using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LogicaVolumen : MonoBehaviour
{
    // Sliders para música y sonido
    public Slider sliderMusica;
    public Slider sliderSonido;

    // Valores de volumen de música y sonido
    public float volumenMusica;
    public float volumenSonido;

    // Start is called before the first frame update
    void Start()
    {
        // Cargar el volumen de música y sonido desde PlayerPrefs (o establecer valor predeterminado)
        volumenMusica = PlayerPrefs.GetFloat("volumenMusica", 0.5f);
        volumenSonido = PlayerPrefs.GetFloat("volumenSonido", 0.5f);

        sliderMusica.value = volumenMusica;
        sliderSonido.value = volumenSonido;

        AudioListener.volume = volumenMusica;
    }
    public void ChangeSliderMusica(float valor)
    {
        volumenMusica = valor;
        PlayerPrefs.SetFloat("volumenMusica", volumenMusica);
        PlayerPrefs.Save();
        AudioListener.volume = volumenMusica;
    }
    public void ChangeSliderSonido(float valor)
    {
        volumenSonido = valor;
        PlayerPrefs.SetFloat("volumenSonido", volumenSonido);
        PlayerPrefs.Save();
    }
}