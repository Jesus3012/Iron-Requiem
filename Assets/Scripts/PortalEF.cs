using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para cargar escenas

public class PortalEF : MonoBehaviour
{
    public GameObject portal;          // Referencia al portal
    public GameObject boton1;          // Referencia al primer botón
    public GameObject boton2;          // Referencia al segundo botón
    private bool portalActivo = false; // Estado del portal, para saber si se activa
    private bool boton1Usado = false;  // Estado para verificar si el botón 1 fue usado
    private bool boton2Usado = false;  // Estado para verificar si el botón 2 fue usado

    void Start()
    {
        // Asegúrate de que el portal esté desactivado al inicio
        portal.SetActive(false);

        // Asegúrate de que los botones estén activos al inicio
        boton1.SetActive(true);
        boton2.SetActive(true);
    }

    // Este método puede ser llamado por el evento OnClick del primer botón
    public void InteractuarConBoton1()
    {
        if (boton1Usado || portalActivo) return; // Si ya se usó el botón o el portal está activo, no hacer nada

        Debug.Log("Botón 1 interactuado.");

        // Marca que el botón 1 fue usado y desactívalo
        boton1Usado = true;
        boton1.SetActive(false);

        // Activa el portal
        ActivarPortal();
    }

    // Este método puede ser llamado por el evento OnClick del segundo botón
    public void InteractuarConBoton2()
    {
        if (boton2Usado || portalActivo) return; // Si ya se usó el botón o el portal está activo, no hacer nada

        Debug.Log("Botón 2 interactuado.");

        // Marca que el botón 2 fue usado y desactívalo
        boton2Usado = true;
        boton2.SetActive(false);

        // Activa el portal
        ActivarPortal();
    }

    private void ActivarPortal()
    {
        if (!portalActivo)
        {
            portal.SetActive(true);    // Activa el portal
            portalActivo = true;       // Marca que el portal está activo
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) // Comprobamos si el objeto que tocó el portal tiene la etiqueta "Player"
        {
            Debug.Log("Jugador tocó el portal. Cargando escena 1.");
            SceneManager.LoadScene(0); // Asegúrate de que la escena está configurada correctamente
        }
    }
}
