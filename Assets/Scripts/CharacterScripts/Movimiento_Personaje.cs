using UnityEngine;

public class Movimiento_Personaje : MonoBehaviour
{
    public float velocidad = 5;

    public float limiteIzquierda = -7.5f;
    public float limiteDerecha = 7.9f;
    public float limiteAbajo = -3.5f;
    public float limiteArriba = 3.3f;

    void Update()
    {
        // moverse con las flechas
        if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.Translate(velocidad * Time.deltaTime, 0, 0);
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Translate(-velocidad * Time.deltaTime, 0, 0);
        }
        if (Input.GetKey(KeyCode.UpArrow))
        {
            transform.Translate(0, velocidad * Time.deltaTime, 0);
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            transform.Translate(0, -velocidad * Time.deltaTime, 0);
        }

        // Esto es para poner límites físicos y que no se salga de la pantalla, ajustar el de arriba a la vista isométrica*
        if (transform.position.x < limiteIzquierda)
        {
            transform.position = new Vector3(limiteIzquierda, transform.position.y, transform.position.z);
        }
        if (transform.position.x > limiteDerecha)
        {
            transform.position = new Vector3(limiteDerecha, transform.position.y, transform.position.z);
        }
        if (transform.position.y < limiteAbajo)
        {
            transform.position = new Vector3(transform.position.x, limiteAbajo, transform.position.z);
        }
        if (transform.position.y > limiteArriba)
        {
            transform.position = new Vector3(transform.position.x, limiteArriba, transform.position.z);
        }
    }
}
