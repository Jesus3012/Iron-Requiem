using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public Transform John; // El transform del jugador (John)
    public float suavizado; // Controla cuán suave es el movimiento
    public float limiteMovimientoX; // Límite de movimiento en el eje X
    public float limiteMovimientoY; // Límite de movimiento en el eje Y (ajustado para límite inferior)
    public float limiteYAbajo = -5f; // Límite inferior en el eje Y

    private Camera cam;
    private Vector3 velocidad = Vector3.zero;

    void Start()
    {
        // Busca automáticamente al jugador si no está asignado
        if (John == null)
        {
            GameObject jugador = GameObject.FindWithTag("Player");
            if (jugador != null)
            {
                John = jugador.transform;
            }
        }

        // Obtener la cámara principal
        cam = Camera.main;
    }

    void Update()
    {
        if (John != null)
        {
            // Calcula los límites de la cámara usando el tamaño de la cámara y los márgenes definidos
            float limiteX = cam.orthographicSize * cam.aspect + limiteMovimientoX;
            float limiteY = cam.orthographicSize + limiteMovimientoY;

            // Calcula la posición objetivo de la cámara
            float nuevaPosY = Mathf.Max(John.position.y, limiteYAbajo);  // Aplica el límite inferior en Y

            // Actualiza la posición de la cámara, manteniendo los límites en X y Y
            Vector3 objetivo = new Vector3(John.position.x, nuevaPosY, transform.position.z);

            // Interpola la posición de la cámara de manera suave hacia la posición objetivo
            transform.position = Vector3.SmoothDamp(transform.position, objetivo, ref velocidad, suavizado);
        }
    }

    // Método para actualizar la referencia al jugador
    public void ActualizarJugador(Transform nuevoJugador)
    {
        John = nuevoJugador;
    }
}
