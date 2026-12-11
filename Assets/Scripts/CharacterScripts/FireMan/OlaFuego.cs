
using UnityEngine;

public class OlaFuego : MonoBehaviour
{
    // negativo = va hacia la izquierda
    public float velocidad = -8;
    public int dano = 40;
    public float tiempoDeVida = 3;

    void Start()
    {
        Destroy(gameObject, tiempoDeVida);
    }

    void Update()
    {
       
        transform.Translate(velocidad * Time.deltaTime, 0, 0);
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        // daña a todos los enemigos que toca y no desaparece
        if (otro.tag == "Enemigo")
        {
            otro.GetComponent<Vida>().RecibirDano(dano);
        }
    }
}
