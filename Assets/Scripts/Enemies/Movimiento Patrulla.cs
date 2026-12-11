using UnityEngine;

// entra hasta un punto y luego va de un lado a otro
// (de arriba a abajo o de izquierda a derecha)
public class MovimientoPatrulla : MonoBehaviour
{
    public float velocidad = 2;

    // hasta donde llega
    public float xParada = 5;

    // marcado: arriba y abajo / sin marcar: izquierda y derecha
    public bool vertical = true;

    // entre que numeros se mueve
    public float minimo = -4;
    public float maximo = 0;

    bool haLlegado = false;
    bool haciaMas = true;

    void Update()
    {
        if (haLlegado == false)
        {
            // primero entra en la pantalla
            transform.Translate(-velocidad * Time.deltaTime, 0, 0);

            if (transform.position.x <= xParada)
            {
                haLlegado = true;
            }
        }
        else if (vertical == true)
        {
            // arriba y abajo
            if (haciaMas == true)
            {
                transform.Translate(0, velocidad * Time.deltaTime, 0);
                if (transform.position.y >= maximo)
                {
                    haciaMas = false;
                }
            }
            else
            {
                transform.Translate(0, -velocidad * Time.deltaTime, 0);
                if (transform.position.y <= minimo)
                {
                    haciaMas = true;
                }
            }
        }
        else
        {
            // izquierda y derecha
            if (haciaMas == true)
            {
                transform.Translate(velocidad * Time.deltaTime, 0, 0);
                if (transform.position.x >= maximo)
                {
                    haciaMas = false;
                }
            }
            else
            {
                transform.Translate(-velocidad * Time.deltaTime, 0, 0);
                if (transform.position.x <= minimo)
                {
                    haciaMas = true;
                }
            }
        }
    }
}