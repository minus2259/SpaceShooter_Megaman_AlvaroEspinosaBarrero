using UnityEngine;

public class Enemigo : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 2;

    // zona donde el enemigo se puede quedar parado
    public float minimoX = -7.5f;
    public float maximoX = 7.9f;
    public float minimoY = -3.5f;
    public float maximoY = 3.3f;

    [Header("Disparo (dejar vacio si no dispara)")]
    public GameObject proyectil;
    public Transform puntoDeDisparo;
    public float tiempoEntreDisparos = 2;

    Vector3 destino;
    float contador = 0;

    void Start()
    {
        // elegir un sitio aleatorio donde pararse
        float x = Random.Range(minimoX, maximoX);
        float y = Random.Range(minimoY, maximoY);
        destino = new Vector3(x, y, transform.position.z);
    }

    void Update()
    {
        // moverse hacia el destino (cuando llega se queda quieto)
        transform.position = Vector3.MoveTowards(transform.position, destino, velocidad * Time.deltaTime);

        // disparar solo si tiene proyectil
        if (proyectil != null)
        {
            contador = contador + Time.deltaTime;

            if (contador >= tiempoEntreDisparos)
            {
                Instantiate(proyectil, puntoDeDisparo.position, Quaternion.identity);
                contador = 0;
            }
        }
    }
}