using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PalomitaMarcada : MonoBehaviour
{
    public Toggle miToggle; // Asigna tu Toggle en el Inspector

    void Start()
    {
        // Asegúrate de que el toggle esté desactivado al inicio
        miToggle.isOn = false;

        // Desactiva el Checkmark al inicio
        if (miToggle.graphic != null)
        {
            miToggle.graphic.gameObject.SetActive(false);
        }

        // Suscribe al evento para activar el Checkmark cuando el toggle cambie a activo
        miToggle.onValueChanged.AddListener(delegate { ActualizarCheckmark(miToggle.isOn); });
    }

    void ActualizarCheckmark(bool isOn)
    {
        // Activa o desactiva el Checkmark según el estado del toggle
        if (miToggle.graphic != null)
        {
            miToggle.graphic.gameObject.SetActive(isOn);
        }
    }
}