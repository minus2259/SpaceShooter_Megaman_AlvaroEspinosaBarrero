using UnityEngine;

public class SeleccionPersonaje : MonoBehaviour
{
    // Cada ficha tiene retrato, imagen y descripción.
    public GameObject[] fichas;

    int actual = 0;

    void Start()
    {
        // último personaje elegido
        actual = PlayerPrefs.GetInt("personaje", 0);
        MostrarFicha();
    }

    public void Siguiente()
    {
        actual = actual + 1;

        // pasar del último al primero, loop
        if (actual >= fichas.Length)
        {
            actual = 0;
        }

        MostrarFicha();
    }

    public void Anterior()
    {
        actual = actual - 1;

        // viceverse
        if (actual < 0)
        {
            actual = fichas.Length - 1;
        }

        MostrarFicha();
    }

    public void Elegir()
    {
        // guardar el personaje elegido para la escena del juego
        PlayerPrefs.SetInt("personaje", actual);
        Debug.Log("Personaje elegido: " + actual);
    }

    void MostrarFicha()
    {
        // esconder las fichas
        for (int i = 0; i < fichas.Length; i++)
        {
            fichas[i].SetActive(false);
        }

        
        fichas[actual].SetActive(true);
    }
}