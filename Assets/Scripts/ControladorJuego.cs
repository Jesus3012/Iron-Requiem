using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ControladorJuego : MonoBehaviour
{
    public static ControladorJuego Instance;
    [SerializeField] private GameObject[] puntosDeControl;
    [SerializeField] private GameObject jugador;

    private int indexPuntosControl;

    private void Awake()
    {
        Instance = this;

        // Asegurarse de que no haya puntos de control guardados al iniciar el juego
        PlayerPrefs.DeleteKey("puntosIndex");

        // Establecer el índice del punto de control al inicio
        indexPuntosControl = 0;

        // Instanciar al jugador en el primer punto de control
        Instantiate(jugador, puntosDeControl[indexPuntosControl].transform.position, Quaternion.identity);
    }

    public void UltimoPuntoControl(GameObject puntoControl)
    {
        for (int i = 0; i < puntosDeControl.Length; i++)
        {
            if (puntosDeControl[i] == puntoControl && i > indexPuntosControl)
            {
                PlayerPrefs.SetInt("puntosIndex", i);
                indexPuntosControl = i;
            }
        }
    }

    public Vector3 ObtenerUltimaPosicion()
    {
        return puntosDeControl[indexPuntosControl].transform.position;
    }
}
