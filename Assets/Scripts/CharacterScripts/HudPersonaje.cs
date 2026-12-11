using UnityEngine;
using UnityEngine.UI;

public class HudPersonaje : MonoBehaviour
{
    public Image retrato;
    public Image barraVida;

    
    public Sprite[] retratosNormales;
    public Sprite[] retratosUlti;

    GameObject jugador;
    int personaje;
    float vidaMaxima = 0;

    void Start()
    {
        personaje = PlayerPrefs.GetInt("personaje", 0);
        retrato.sprite = retratosNormales[personaje];
    }

    void Update()
    {
        
        if (jugador == null)
        {
            barraVida.fillAmount = 0;
            jugador = GameObject.FindGameObjectWithTag("Player");
            return;
        }

        //Vida máxima
        Vida vidaJugador = jugador.GetComponent<Vida>();
        if (vidaJugador.vida > vidaMaxima)
        {
            vidaMaxima = vidaJugador.vida;
        }
        barraVida.fillAmount = vidaJugador.vida / vidaMaxima;

        //Cambiar a icono Ulti
        UltiNumberMan ulti = jugador.GetComponent<UltiNumberMan>();
        if (ulti != null && ulti.EstaCargada() == true)
        {
            retrato.sprite = retratosUlti[personaje];
        }
        else
        {
            retrato.sprite = retratosNormales[personaje];
        }
    }
}