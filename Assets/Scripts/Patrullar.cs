using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Patrullar : MonoBehaviour
{
    private Animator animator;
    [SerializeField] private float velociadadMovimiento;
    [SerializeField] private Transform[] puntosMovimiento;
    [SerializeField] private float distanciaMinima;
    [Header("Vida")]
    [SerializeField] private float vida;

    private int siguientePaso = 0;
    private SpriteRenderer spriteRenderer;
    public Transform jugador;
    private AudioSource audioSource;

    [Header("Ataque")]
    [SerializeField] private Transform controladorAtaque;
    [SerializeField] private float radioAtaque;
    [SerializeField] private float dañoAtatque;
    [SerializeField] private float tiempoEntreAtaques = 1f; // Tiempo de espera entre ataques
    private float tiempoAtaqueRestante;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        jugador = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        // Calcular distancia al jugador
        float distanciaJugador = Vector2.Distance(transform.position, jugador.position);

        // Si el jugador está dentro del rango de ataque
        if (distanciaJugador <= radioAtaque)
        {
            // Intentar atacar
            IntentarAtaque();
        }
        else
        {
            // Si no está en rango, continuar patrullando
            PatrullarRuta();
        }

        // Actualizar distancia al Animator
        if (animator != null)
        {
            animator.SetFloat("distanciaJugador", distanciaJugador);
        }
    }

    private void PatrullarRuta()
    {
        // Movimiento hacia el siguiente punto de patrullaje
        transform.position = Vector2.MoveTowards(transform.position, puntosMovimiento[siguientePaso].position, velociadadMovimiento * Time.deltaTime);

        // Si llega al punto actual, cambiar al siguiente
        if (Vector2.Distance(transform.position, puntosMovimiento[siguientePaso].position) < distanciaMinima)
        {
            siguientePaso++;
            if (siguientePaso >= puntosMovimiento.Length)
            {
                siguientePaso = 0;
            }
        }

        // Girar hacia el siguiente punto de patrullaje
        GirarHaciaPunto(puntosMovimiento[siguientePaso]);
    }

    private void GirarHaciaPunto(Transform punto)
    {
        // Girar hacia el siguiente punto de patrullaje
        spriteRenderer.flipX = punto.position.x < transform.position.x;
    }

    private void IntentarAtaque()
    {
        if (tiempoAtaqueRestante <= 0f)
        {
            // Ejecutar ataque
            Ataque();

            // Resetear tiempo de ataque
            tiempoAtaqueRestante = tiempoEntreAtaques;

            // Activar animación de ataque
            if (animator != null)
            {

            }
        }
        else
        {
            // Reducir el tiempo restante para atacar
            tiempoAtaqueRestante -= Time.deltaTime;
        }

        // Girar hacia el jugador mientras ataca
        GirarHaciaJugador();
    }

    private void GirarHaciaJugador()
    {
        // Girar hacia el jugador
        spriteRenderer.flipX = jugador.position.x < transform.position.x;
    }

   private void Ataque()
{
    Collider2D[] objetos = Physics2D.OverlapCircleAll(controladorAtaque.position, radioAtaque);
    foreach (Collider2D colision in objetos)
    {
        if (colision.CompareTag("Player"))
        {
            Debug.Log("Golpeando a Héctor");  // Verificar si se está detectando correctamente
            colision.GetComponent<JohnMovement>().Hit(dañoAtatque); // Pasar el daño correcto
            if (audioSource != null)
            {
                audioSource.Play();
            }
        }
    }
}



    private void OnDrawGizmos()
    {
        // Dibujar el rango de ataque en el editor
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(controladorAtaque.position, radioAtaque);
    }

    public void TomarDaño(float damage, int puntos = 10)
    {
        // Reducir la vida del enemigo
        vida -= damage;

        // Sumar puntos específicos al puntaje
        Puntaje.puntuacionTotal += puntos;

        // Verificar si la vida llega a cero
        if (vida <= 0)
        {
            animator.SetTrigger("Muerte");
            StartCoroutine(EsperarYMatar());
        }
    }

    private void Muerte()
    {
        // Destruir el objeto enemigo
        Destroy(gameObject);
    }
    private IEnumerator EsperarYMatar()
    {
        // Obtener la duración de la animación de muerte
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        yield return new WaitForSeconds(stateInfo.length);

        // Destruir el objeto
        Destroy(gameObject);
    }
}