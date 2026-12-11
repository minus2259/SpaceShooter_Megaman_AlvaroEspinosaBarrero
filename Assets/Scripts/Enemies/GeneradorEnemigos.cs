using UnityEngine;

public class GeneradorEnemigos : MonoBehaviour
{
    //Los enemigos que pueden salir
    public GameObject[] enemigos;

    public float tiempoEntreEnemigos = 3;
    public int maximoEnemigos = 6;

    //Alturas entre las que pueden aparecer
    public float minimoY = -4;
    public float maximoY = 0;

    float contador = 0;

    void Update()
    {
        contador = contador + Time.deltaTime;

        if (contador >= tiempoEntreEnemigos)
        {
            contador = 0;

            //Cuenta enemigos
            int cantidad = GameObject.FindGameObjectsWithTag("Enemigo").Length;

            //Máximo de enemigos
            if (cantidad < maximoEnemigos)
            {
                CrearEnemigo();
            }
        }
    }

    void CrearEnemigo()
    {
        //Elige un enemigo al azar
        int numero = Random.Range(0, enemigos.Length);

        //Elige una altura al azar
        float y = Random.Range(minimoY, maximoY);

        // Aparece a la derecha fuera de pantalla.
        Vector3 posicion = new Vector3(transform.position.x, y, transform.position.z);

        Instantiate(enemigos[numero], posicion, Quaternion.identity);
    }
}