using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColisionInferior : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) // Asegúrate de que el jugador tenga la etiqueta "Player"
        {
            // Obtener el último punto de control del ControladorJuego
            Vector3 posicionUltimoPunto = ControladorJuego.Instance.ObtenerUltimaPosicion();

            // Mover al jugador a la posición del último punto de control
            other.transform.position = posicionUltimoPunto;
        }
    }
}

