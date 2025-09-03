using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class MenuOpciones : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;

    private void Awake()
    {
        // Configurar pantalla completa al iniciar el juego
        Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, FullScreenMode.FullScreenWindow);
    }

    // Función para cambiar la configuración de pantalla completa
    public void PantallaCompleta(bool pantallaCompleta)
    {
        if (pantallaCompleta)
        {
            // Cambia a pantalla completa con la resolución actual del monitor
            Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, FullScreenMode.FullScreenWindow);
        }
        else
        {
            // Cambia a modo ventana con una resolución personalizada
            Screen.SetResolution(1280, 720, false);
        }

        Screen.fullScreen = pantallaCompleta;
    }

    // Función para cambiar el volumen global
    public void CambiarVolumen(float volumen)
    {
        audioMixer.SetFloat("Volumen", volumen);
    }
    
    // Función para cambiar la calidad gráfica
    public void CambiarCalidad(int index)
    {
        QualitySettings.SetQualityLevel(index);
    }
}

