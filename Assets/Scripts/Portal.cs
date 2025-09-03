using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    [SerializeField] private int cantidadEnemigos;

    [SerializeField] private int enemigosEliminados;

    private void Start()
    {
        cantidadEnemigos = GameObject.FindGameObjectsWithTag("Enemigos").Length;
    }
    public void EnemigoEliminado()
    {
        enemigosEliminados += 1;
        if (enemigosEliminados >= cantidadEnemigos)
        {

        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && enemigosEliminados >= cantidadEnemigos )
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}
