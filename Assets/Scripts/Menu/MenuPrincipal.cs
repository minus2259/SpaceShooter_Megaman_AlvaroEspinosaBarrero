using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public GameObject panelPrincipal;
    public GameObject panelPersonajes;
    public GameObject panelOpciones;

    void Start()
    {
        // Empezar el menú principal
        Volver();
    }

    public void Jugar()
    {
        // Cargar la escena del juego
        SceneManager.LoadScene("Juego");
    }

    public void Salir()
    {
        // Cerrar juego
        Debug.Log("Salir del juego");
        Application.Quit();
    }

    public void MostrarPersonajes()
    {
        panelPrincipal.SetActive(false);
        panelPersonajes.SetActive(true);
        panelOpciones.SetActive(false);
    }

    public void MostrarOpciones()
    {
        panelPrincipal.SetActive(false);
        panelPersonajes.SetActive(false);
        panelOpciones.SetActive(true);
    }

    public void Volver()
    {
        panelPrincipal.SetActive(true);
        panelPersonajes.SetActive(false);
        panelOpciones.SetActive(false);
    }
}