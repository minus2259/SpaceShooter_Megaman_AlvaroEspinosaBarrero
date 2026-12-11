using UnityEngine;

public class ProyectilEnemigo : MonoBehaviour
{
    public float velocidad = 5;
    public int dano = 10;
    public float tiempoDeVida = 5;

    // 0 = recto, positivo o negativo = se curva hacia un lado u otro
    public float curva = 0;

    void Start()
    {
        //Se borra solo despues de un rato
        Destroy(gameObject, tiempoDeVida);
    }

    void Update()
    {
        //Hace curva
        transform.Rotate(0, 0, curva * Time.deltaTime);

        //Avanza hacia la izquierda
        transform.Translate(-velocidad * Time.deltaTime, 0, 0);
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        //Si choca con el jugador le hace dano y desaparece
        if (otro.tag == "Player")
        {
            otro.GetComponent<Vida>().RecibirDano(dano);
            Destroy(gameObject);
        }
    }
}