using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisparoEnemigo : MonoBehaviour
{
    public Transform controladorDisparo; // Punto desde donde se disparan las balas
    public float distanciaLinea; // Distancia del raycast
    public LayerMask capaJugador; // Capa del jugador para detección
    public bool jugadorEnRango; // Verifica si el jugador está en rango
    public float tiempoEntreDisparos; // Tiempo entre disparos
    private float tiempoUltimoDisparo; // Momento del último disparo
    public GameObject balaEnemigo; // Prefab de la bala
    public float tiempoEsperaDisparo; // Tiempo de espera antes de disparar
    public Animator animator; // Animador del enemigo
    public Transform Hector; // Transform del jugador
    private float health = 8; // Salud del enemigo

    // Velocidad de seguimiento del jugador
    public float velocidadSeguimiento;

    private void Start()
    {
        Hector = GameObject.FindWithTag("Player").transform;
    }

    private void Update()
    {
        if (Hector == null) return; // Verificamos que Hector no es null antes de proceder

        // Determinar la dirección en la que disparar
        Vector2 direccion = Hector.position.x > transform.position.x ? Vector2.right : Vector2.left;
        jugadorEnRango = Physics2D.Raycast(controladorDisparo.position, direccion, distanciaLinea, capaJugador);

        // Si el jugador está dentro del rango de disparo
        if (jugadorEnRango)
        {
            // Verificamos que ha pasado el tiempo suficiente para disparar
            if (Time.time > tiempoEntreDisparos + tiempoUltimoDisparo)
            {
                tiempoUltimoDisparo = Time.time;
                animator.SetTrigger("Disparar"); // Activamos la animación de disparo
                Invoke(nameof(Disparar), tiempoEsperaDisparo); // Disparamos después de un pequeño retraso
            }
        }

        // Voltear el enemigo hacia el jugador según la posición
        VoltearHaciaJugador();

    }

    private void Disparar()
    {
        // Verificar que controladorDisparo y balaEnemigo no sean nulos
        if (controladorDisparo == null)
        {
            Debug.LogWarning("Disparo cancelado: controladorDisparo no está asignado o ha sido destruido.");
            return;
        }

        if (balaEnemigo == null)
        {
            Debug.LogWarning("Disparo cancelado: No se asignó un prefab para la bala.");
            return;
        }

        // Determinar la dirección de disparo según la escala local (izquierda o derecha)
        Vector3 direccion = new Vector3(transform.localScale.x, 0.0f, 0.0f);

        // Crear la bala en la posición del controladorDisparo y con un pequeño desplazamiento
        GameObject bala = Instantiate(balaEnemigo, controladorDisparo.position + direccion * 0.1f, Quaternion.identity);

        // Verificar si el script BalaEnemigo está adjunto a la bala antes de configurarla
        BalaEnemigo scriptBala = bala.GetComponent<BalaEnemigo>();
        if (scriptBala != null)
        {
            scriptBala.SetDirection(direccion);
        }
        else
        {
            Debug.LogWarning("La bala creada no tiene el script BalaEnemigo adjunto.");
        }

    }

    private void VoltearHaciaJugador()
    {
        // Voltear el enemigo hacia la dirección del jugador
        if (Hector.position.x > transform.position.x && transform.localScale.x < 0)
        {
            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }
        else if (Hector.position.x < transform.position.x && transform.localScale.x > 0)
        {
            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        // Dibuja el raycast a la izquierda y derecha
        Vector2 direccion = transform.right;
        Gizmos.DrawLine(controladorDisparo.position, controladorDisparo.position + (Vector3)(direccion * distanciaLinea));
    }

    public void Hit(float damage)
    {
        // Reducir la salud del enemigo
        health -= damage;
        Puntaje.puntuacionTotal += 10;
        // Verificar si la salud llega a 0 o menos
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
