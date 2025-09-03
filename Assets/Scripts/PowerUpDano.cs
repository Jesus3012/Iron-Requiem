using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // Necesario para TextMeshPro

public class PowerUpDano : MonoBehaviour
{
    public float dañoExtra;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI leyendaDañoUI; // Referencia al texto en la interfaz

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out JohnMovement johnMovement))
        {
            // Aplicar el power-up al jugador
            johnMovement.SubirDañoPowerUp(dañoExtra);

            // Actualizar la leyenda en la interfaz
            if (leyendaDañoUI != null)
            {
                leyendaDañoUI.text = $"Daño extra: {dañoExtra}";
                leyendaDañoUI.gameObject.SetActive(true);
            }

            // Destruir el objeto del power-up
            Destroy(gameObject);
        }
    }
}