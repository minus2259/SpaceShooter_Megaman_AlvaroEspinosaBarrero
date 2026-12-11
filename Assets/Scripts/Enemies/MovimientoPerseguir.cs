
using UnityEngine;

//Va  hacia el jugador
public class MovimientoPerseguir : MonoBehaviour
{
    public float velocidad = 1.5f;

    GameObject jugador;

    void Update()
    {
        //Buca al jugador
        if (jugador == null)
        {
            jugador = GameObject.FindGameObjectWithTag("Player");
        }

        //Si existe, ir hacia é
        if (jugador != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, jugador.transform.position, velocidad * Time.deltaTime);
        }
    }
}
