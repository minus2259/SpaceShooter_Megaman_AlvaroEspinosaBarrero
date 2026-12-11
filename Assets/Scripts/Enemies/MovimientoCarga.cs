using UnityEngine;

//Cruza la pantalla en linea recta hacia la izquierda
public class MovimientoCarga : MonoBehaviour
{
    public float velocidad = 6;

    // Borrado
    public float limiteIzquierda = -9.5f;

    void Update()
    {
        transform.Translate(-velocidad * Time.deltaTime, 0, 0);

        if (transform.position.x < limiteIzquierda)
        {
            Destroy(gameObject);
        }
    }
}