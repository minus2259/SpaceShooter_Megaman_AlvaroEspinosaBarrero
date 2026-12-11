using UnityEngine;

public class Proyectil : MonoBehaviour
{

    public float velocidad = 8;
    public int dano = 10;
    public float tiempoDeVida = 3;


    void Start()
    {
        // destruir el proyectil para que no sea infinito
        Destroy(gameObject, tiempoDeVida);
    }

    // Update is called once per frame
    void Update()
    {
        //que avance a la derecha
        transform.Translate(velocidad * Time.deltaTime, 0, 0);
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        // si choca, hace daño y se destruye.
        if (otro.tag == "Enemigo")
            {
            otro.GetComponent<Vida>().RecibirDano(dano);
            Destroy(gameObject);
            }
    }
}
