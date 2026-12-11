
using UnityEngine;

public class CrearJugador : MonoBehaviour
{
    // los prefabs de los personajes
    public GameObject[] personajes;

    void Start()
    {
        // mirar que personaje se eligio en el menu
        int elegido = PlayerPrefs.GetInt("personaje", 0);

        // crear ese personaje donde esta este objeto
        Instantiate(personajes[elegido], transform.position, Quaternion.identity);
    }
}
