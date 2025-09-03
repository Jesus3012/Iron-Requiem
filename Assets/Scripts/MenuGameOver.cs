using System.Collections;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class MenuGameOver : MonoBehaviour
{
    [SerializeField] private GameObject menuGameOver;
    private JohnMovement johnMovement;

    private void Start()
    {
        johnMovement = GameObject.FindGameObjectWithTag("Player").GetComponent<JohnMovement>();
        johnMovement.MuerteJugador += ActivarMenu;
    }

    private void ActivarMenu(object sender, EventArgs e)
    {
        menuGameOver.SetActive(true);
    }

    public void Reiniciar()
    {
        PlayerPrefs.DeleteKey("puntosIndex");
        Puntaje.puntuacionTotal = 0;  // Reinicia la puntuación a 0

        // Obtén el índice de la escena actual y recárgala
        int escenaActual = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(escenaActual);
    }


    public void MenuInicial(string nombre)
    {
        Puntaje.puntuacionTotal = 0;  // Reinicia la puntuación a 0
        SceneManager.LoadScene(nombre);
    }

    public void Salir()
    {
        #if UNITY_EDITOR
                EditorApplication.isPlaying = false; // Solo funciona en el editor
        #else
                Application.Quit(); // Para compilaciones
        #endif
    }
}

