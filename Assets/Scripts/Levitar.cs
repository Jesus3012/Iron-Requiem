using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Levitar : MonoBehaviour
{
    private Vector3 posicionInicial;
    [SerializeField] private float alturaLevitacion;
    [SerializeField] private float velocidadLevitacion;
    // Start is called before the first frame update
    
    private void Start()
    {
        posicionInicial = transform.position;
    }

    // Update is called once per frame
    private void Update()
    {
        float offserVertical = Mathf.Sin(Time.time * velocidadLevitacion) * alturaLevitacion;
        transform.position = new Vector3(posicionInicial.x, posicionInicial.y + offserVertical, posicionInicial.z);
    }
}
