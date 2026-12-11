using UnityEngine;
using UnityEngine.UI;

public class Opciones : MonoBehaviour
{
    public Slider barraMusica;
    public Slider barraEfectos;
    public Toggle casillaPantallaCompleta;

    public AudioSource musica;

    void Start()
    {
        //guardar barras
        barraMusica.value = PlayerPrefs.GetFloat("musica", 1);
        barraEfectos.value = PlayerPrefs.GetFloat("efectos", 1);
        casillaPantallaCompleta.isOn = Screen.fullScreen;
    }

    public void CambiarMusica(float valor)
    {
        PlayerPrefs.SetFloat("musica", valor);

        //Cambiar música
        if (musica != null)
        {
            musica.volume = valor;
        }
    }

    public void CambiarEfectos(float valor)
    {
        PlayerPrefs.SetFloat("efectos", valor);
    }

    public void PantallaCompleta(bool activada)
    {
        // solo funciona en el juego exportado, no en el editor
        Screen.fullScreen = activada;
    }
}