using UnityEngine;

public class OndaFuego : MonoBehaviour
{
    public float velocidad = 5;
    public int dano = 15;

    // Duración/distancia
    public float tiempoDeVida = 0.8f;

    void Start()
    {
        Destroy(gameObject, tiempoDeVida);
    }

    void Update()
    {
        //Moverse a la derecha
        transform.Translate(velocidad * Time.deltaTime, 0, 0);
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        //Dañaa a todos los enemigos que toca
        //pero no se destruye, sigue avanzando
        if (otro.tag == "Enemigo")
        {
            otro.GetComponent<Vida>().RecibirDano(dano);
        }
    }
}
