using UnityEngine;

// Entra desde la derecha, va a un punto aleatorio y se queda ahi
public class MovimientoParar : MonoBehaviour
{
    public float velocidad = 2;

    //Zona donde se puede quedar parado
    public float minimoX = 2;
    public float maximoX = 7;
    public float minimoY = -3.5f;
    public float maximoY = 3.3f;

    Vector3 destino;

    void Start()
    {
        // elegir un sitio aleatorio
        float x = Random.Range(minimoX, maximoX);
        float y = Random.Range(minimoY, maximoY);
        destino = new Vector3(x, y, transform.position.z);
    }

    void Update()
    {
        // ir hacia el destino, cuando llega se queda quieto
        transform.position = Vector3.MoveTowards(transform.position, destino, velocidad * Time.deltaTime);
    }
}