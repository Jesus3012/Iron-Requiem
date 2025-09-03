using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuNiveles : MonoBehaviour
{
    public void Nivel1()
    {
        SceneManager.LoadScene(3);
    }
    public void Nivel2()
    {
        SceneManager.LoadScene(5);
    }
    public void Nivel3()
    {
        SceneManager.LoadScene(7);
    }
}
