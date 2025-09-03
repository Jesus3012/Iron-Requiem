using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Puntaje : MonoBehaviour
{
    public static int puntuacionTotal = 0;
    TextMeshProUGUI puntuacion;

    private void Start()
    {
        puntuacion = GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        puntuacion.text = "Puntuacion: " + puntuacionTotal;
    }

    public void ReiniciarPuntuacion()
    {
        puntuacionTotal = 0;
    }
}
    

