using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    public float Speed;
    public AudioClip Sound;

    private Rigidbody2D Rigidbody2D;
    private Vector3 Direction;
    private float damage;
   
    
    private float extraDamage;

    private void Start()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();
        Camera.main.GetComponent<AudioSource>().PlayOneShot(Sound);
    }

    private void FixedUpdate()
    {
        Rigidbody2D.velocity = Direction * Speed;
    }

    public void SetDirection(Vector3 direction)
    {
        Direction = direction;
    }

    // Método para establecer el daño base
    public void SetDamage(float baseDamage)
    {
        damage = baseDamage + extraDamage; // Calcular el daño total una vez
    }

    // Método para establecer el daño extra
    public void SubirDañoPowerUp(float extra)
    {
        extraDamage = extra;
    }

    public void DestroyBullet()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        GruntScript grunt = other.GetComponent<GruntScript>();
        DisparoEnemigo cyborg = other.GetComponent<DisparoEnemigo>();
        Cyborg cyborg1 = other.GetComponent<Cyborg>();
        JohnMovement john = other.GetComponent<JohnMovement>();
        Jefe jefe = other.GetComponent<Jefe>();
        Jefe2 jefe2 = other.GetComponent<Jefe2>();
        Jefe3 jefe3 = other.GetComponent<Jefe3>();
        Patrullar patrullar = other.GetComponent<Patrullar>();

        if (grunt != null)
        {
            grunt.Hit(damage); // Aplicar el daño total
        }
        if (cyborg != null)
        {
            cyborg.Hit(damage); // Aplicar el daño total
        }
        if (cyborg1 != null)
        {
            cyborg1.Hit(damage); // Aplicar el daño total
        }
        if (jefe != null)
        {
            jefe.TomarDaño(damage);
        }
        if (jefe2 != null)
        {
            jefe2.TomarDaño(damage);
        }
        if (jefe3 != null)
        {
            jefe3.TomarDaño(damage);
        }
        if (patrullar != null)
        {
            patrullar.TomarDaño(damage);
        }

        DestroyBullet();
    }
}

