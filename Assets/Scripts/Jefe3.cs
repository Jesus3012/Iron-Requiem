using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Jefe3 : MonoBehaviour
{
    private Animator animator;
    public Rigidbody2D Rb2D;
    public Transform jugador;
    private bool mirandoDerecha = true;
    private AudioSource audioSource;

    [Header("Vida")]
    [SerializeField] private float vida;
    [SerializeField] private BarraDeVidaJefe barraDeVida;

    [Header("Ataque")]
    [SerializeField] private Transform controladorAtaque;
    [SerializeField] private float radioAtaque;
    [SerializeField] private int dañoAtaque;

    [Header("Interfaz Final")]
    [SerializeField] private GameObject interfazFinal; // Canvas de la interfaz final
    [SerializeField] private TextMeshProUGUI puntuacionTexto; // Texto para mostrar la puntuación final
    [SerializeField] private TextMeshProUGUI leyendaTexto; // Texto para "Nivel Completado"
    [SerializeField] private float duracionInterfaz = 3f; // Duración en segundos

    private void Start()
    {
        animator = GetComponent<Animator>();
        Rb2D = GetComponent<Rigidbody2D>();
        barraDeVida.InicializarBarraDeVida(vida);
        jugador = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        float distanciaJugador = Vector2.Distance(transform.position, jugador.position);
        animator.SetFloat("distanciaJugador", distanciaJugador);
    }

    public void TomarDaño(float damage, int puntos = 20)
    {
        // Reducir la vida del objeto
        vida -= damage;

        // Sumar puntos específicos al puntaje
        Puntaje.puntuacionTotal += puntos;

        // Actualizar la barra de vida
        barraDeVida.CambiarVidaActual(vida);

        // Verificar si la vida ha llegado a cero o menos
        if (vida <= 0)
        {
            animator.SetTrigger("Muerte");
            StartCoroutine(EsperarYMatar());
        }
    }

    private void Muerte()
    {
        Destroy(gameObject);
    }
    private IEnumerator EsperarYMatar()
    {
        GameObject.FindGameObjectWithTag("Portal").GetComponent<Portal>().EnemigoEliminado();
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        yield return new WaitForSeconds(stateInfo.length);

        // Mostrar interfaz final
        MostrarInterfazFinal();

        // Esperar 5 segundos y continuar el juego
        yield return new WaitForSecondsRealtime(duracionInterfaz);

        // Ocultar interfaz y reanudar el juego
        interfazFinal.SetActive(false);
        Time.timeScale = 1;

        Destroy(gameObject);
    }

    private void MostrarInterfazFinal()
    {
        Time.timeScale = 0; // Pausar el juego
        interfazFinal.SetActive(true);
        puntuacionTexto.text = "Puntuacion Total: " + Puntaje.puntuacionTotal.ToString();
        leyendaTexto.text = "! Has Eliminado al Jefe Final !";
    }
    public void MirarJugador()
    {
        if ((jugador.position.x > transform.position.x && !mirandoDerecha) || (jugador.position.x < transform.position.x && mirandoDerecha))
        {
            mirandoDerecha = !mirandoDerecha;
            transform.eulerAngles = new Vector3(0, transform.eulerAngles.y + 180, 0);
        }
    }
    public void Ataque()
    {
        Collider2D[] objetos = Physics2D.OverlapCircleAll(controladorAtaque.position, radioAtaque);
        foreach (Collider2D colision in objetos)
        {
            if (colision.CompareTag("Player"))
            {
                colision.GetComponent<JohnMovement>().Hit(dañoAtaque);
                if (audioSource != null)
                {
                    audioSource.Play();
                }
            }
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(controladorAtaque.position, radioAtaque);
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            foreach (ContactPoint2D punto in other.contacts)
            {
                // Verificamos si el contacto viene desde arriba (rebote)
                if (punto.normal.y <= -0.9)
                {
                    animator.SetTrigger("Golpe");

                    // Héctor aplica el rebote
                    other.gameObject.GetComponent<JohnMovement>().Rebote();

                    // Reducir la vida del jefe y sumar puntos automáticamente
                    TomarDaño(3, 5);
                }
            }
        }
    }
}

