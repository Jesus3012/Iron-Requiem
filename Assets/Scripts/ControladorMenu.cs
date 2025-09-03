using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ControladorMenu : MonoBehaviour
{
    public Scrollbar scrollbar;
    public Toggle miToggle; // Asigna tu Toggle en el Inspector

    void Start()
    {
        scrollbar.value = 1f;
        
    }

    public void Jugar()
    {
        if (miToggle.isOn) // Verifica si el Toggle está marcado
        {
            TrancisionEscenasUI.Instance.DisolverSalida(SceneManager.GetActiveScene().buildIndex + 1);
        }
        else
        {
        }
    }
}