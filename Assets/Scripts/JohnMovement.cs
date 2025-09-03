using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JohnMovement : MonoBehaviour
{
    float xInicial, yInicial;
    //float velocidad = 5f;
    public float Speed;
    public float JumpForce;
    public GameObject BulletPrefab;
    public event EventHandler MuerteJugador;

    private Rigidbody2D Rigidbody2D;
    private Animator Animator;
    private float Horizontal;
    private bool Grounded;
    private float LastShoot;
    private float Health = 20;
    [SerializeField] private BarraDeVida barraDeVida;
    [SerializeField] public float BulletDamage;
    public float tiempoPowerUp;
    public float dañoExtra;
    [Header("Rebote")]
    [SerializeField] private float velocidadRebote;

    [Header("Sprint")]
    [SerializeField] private float velocidadDeMovimientoBase;
    [SerializeField] private float velocidadExtra;
    [SerializeField] private float tiempoSprint;
    private float tiempoActualSprint;
    private float tiempoSiguienteSprint;
    [SerializeField] private float tiempoEntreSprints;
    private bool puedeCorrer = true;
    private bool estarCorriendo = false;

    private void Start()
    {
        Animator = GetComponent<Animator>();
        if (Animator == null)
        {
            Debug.LogError("Animator no encontrado en el prefab John.");
        }

        Rigidbody2D = GetComponent<Rigidbody2D>();
        if (Rigidbody2D == null)
        {
            Debug.LogError("Rigidbody2D no encontrado en el prefab John.");
        }

        if (barraDeVida == null)
        {
            barraDeVida = FindObjectOfType<BarraDeVida>();
            if (barraDeVida == null)
            {
                Debug.LogError("BarraDeVida no encontrada en la escena. Asegúrate de asignarla.");
            }
        }

        barraDeVida?.InicializarBarraDeVida(Health);

        Rigidbody2D.interpolation = RigidbodyInterpolation2D.Interpolate;
        Rigidbody2D.freezeRotation = true;

        xInicial = transform.position.x;
        yInicial = transform.position.y;
        tiempoActualSprint = tiempoSprint;
    }
    private void Update()
    {
        // Movimiento
        Horizontal = Input.GetAxisRaw("Horizontal");

        if (Horizontal < 0.0f) transform.localScale = new Vector3(-1.0f, 1.0f, 1.0f);
        else if (Horizontal > 0.0f) transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);

        Animator.SetBool("running", Horizontal != 0.0f);

        // Detectar Suelo
        // Debug.DrawRay(transform.position, Vector3.down * 0.1f, Color.red);
        if (Physics2D.Raycast(transform.position, Vector3.down, 0.1f))
        {
            Grounded = true;
        }
        else Grounded = false;

        // Salto                                             //Salto COn flecha arriba
        if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && Grounded)
        {
            Jump();
        }
        // Disparar
        if (Input.GetKey(KeyCode.Space) && Time.time > LastShoot + 0.25f)
        {
            Shoot();
            LastShoot = Time.time;
        }
        //sprint
        if (Input.GetKeyDown(KeyCode.B) && puedeCorrer)
        {
            Speed = velocidadExtra;
            estarCorriendo = true;
        }
        if (Input.GetKeyUp(KeyCode.B))
        {
            Speed = velocidadDeMovimientoBase;
            estarCorriendo = false;
        }
        if (Mathf.Abs(Rigidbody2D.velocity.x) >= 0.1f && estarCorriendo)
        {
            if (tiempoActualSprint > 0)
            {
                tiempoActualSprint -= Time.deltaTime;
            }
            else
            {
                Speed = velocidadDeMovimientoBase;
                estarCorriendo = false;
                puedeCorrer = false;
                tiempoSiguienteSprint = Time.time + tiempoEntreSprints;
            }
        }
        if (!estarCorriendo && tiempoActualSprint <= tiempoSprint && Time.time >= tiempoSiguienteSprint)
        {
            tiempoActualSprint += Time.deltaTime;
            if (tiempoActualSprint >= tiempoSprint)
            {
                puedeCorrer = true;
            }
        }
    }
    public void Rebote()
    {
        Rigidbody2D.velocity = new Vector2(Rigidbody2D.velocity.x, velocidadRebote);
    }
    private bool IsTouchingWall()
    {
        // Lanzamos un raycast hacia la derecha e izquierda del personaje
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right, 0.5f, LayerMask.GetMask("Wall"));
        if (hit.collider != null)
        {
            return true; // El personaje está tocando una pared
        }
        hit = Physics2D.Raycast(transform.position, Vector2.left, 0.5f, LayerMask.GetMask("Wall"));
        if (hit.collider != null)
        {
            return true; // El personaje está tocando una pared
        }
        return false;
    }
    private void FixedUpdate()
    {
        if (!IsTouchingWall())
        {
            Rigidbody2D.velocity = new Vector2(Horizontal * Speed, Rigidbody2D.velocity.y);
        }
        else
        {
            // Si está tocando la pared, disminuye temporalmente la velocidad
            Rigidbody2D.velocity = new Vector2(0, Rigidbody2D.velocity.y);
        }
    }
    private void Jump()
    {
        Rigidbody2D.AddForce(Vector2.up * JumpForce);
    }

    private void Shoot()
    {
        Vector3 direction = transform.localScale.x == 1.0f ? Vector3.right : Vector3.left;

        GameObject bullet = Instantiate(BulletPrefab, transform.position + direction * 0.1f, Quaternion.identity);
        BulletScript bulletScript = bullet.GetComponent<BulletScript>();

        if (bulletScript != null)
        {
            bulletScript.SetDirection(direction);
            bulletScript.SetDamage(BulletDamage + dañoExtra); // Sumar el daño extra aquí
        }
    }


    public void SubirDañoPowerUp(float dañoExtraParametro)
    {
        dañoExtra = dañoExtraParametro;
    }

    public void Hit(float daño)
    {
        Health -= daño;
        barraDeVida.CambiarVidaActual(Health);
        if (Health <= 0)
        {
            Animator.SetTrigger("Muerte");
            MuerteJugador?.Invoke(this, EventArgs.Empty);
        }
    }
    private void Muerte()
    {
        Destroy(gameObject);
    }
    public void Recolocar()
    {
        transform.position = new Vector3(xInicial, yInicial, 0);
    }
}