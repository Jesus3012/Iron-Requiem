using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BalaEnemigo : MonoBehaviour
{
    public float velocidad; // Velocidad de la bala
    public int daño; // Daño que causa la bala
    private Vector3 Direction; // Dirección de la bala
    public AudioClip Sound; // Sonido al disparar
    public float distanciaMaxima = 10f; // Distancia máxima que la bala puede recorrer antes de ser destruida

    private Rigidbody2D Rigidbody2D;
    private Vector3 posicionInicial; // Posición inicial de la bala

    private void Start()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();
        posicionInicial = transform.position; // Guardar la posición inicial de la bala

        // Reproducir el sonido si existe un AudioSource en la cámara
        Camera.main.GetComponent<AudioSource>().PlayOneShot(Sound);
    }

    private void FixedUpdate()
    {
        // Asegurarnos de que la bala tiene una dirección válida antes de moverla
        if (Direction != Vector3.zero)
        {
            // Mover la bala en la dirección especificada
            Rigidbody2D.velocity = Direction * velocidad;
        }

        // Calcular la distancia recorrida desde la posición inicial
        float distanciaRecorrida = Vector3.Distance(posicionInicial, transform.position);

        // Destruir la bala si ha recorrido más de la distancia máxima
        if (distanciaRecorrida >= distanciaMaxima)
        {
            Destroy(gameObject); // Destruir la bala después de recorrer la distancia máxima
        }
    }

    public void SetDirection(Vector3 direction)
    {
        // Normalizar la dirección para evitar velocidad desmesurada
        Direction = direction.normalized;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Colisión con el jugador
        if (other.TryGetComponent(out JohnMovement johnMovement))
        {
            johnMovement.Hit(daño); // Aplicar daño al jugador
            Destroy(gameObject); // Destruir la bala después de impactar
        }

        // Colisión con otra bala
        if (other.CompareTag("BalaJugador"))
        {
            Destroy(gameObject); // Destruir esta bala
            Destroy(other.gameObject); // Destruir la bala del jugador
        }
    }
}
