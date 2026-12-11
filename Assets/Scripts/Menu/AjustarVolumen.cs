using UnityEngine;

public class AjustarVolumen : MonoBehaviour
{
    // Marcador de musicsa
    public bool esMusica = false;

    void Start()
    {
        AudioSource sonido = GetComponent<AudioSource>();

        if (esMusica == true)
        {
            sonido.volume = PlayerPrefs.GetFloat("musica", 1);
        }
        else
        {
            sonido.volume = PlayerPrefs.GetFloat("efectos", 1);
        }
    }
}