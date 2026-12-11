using UnityEngine;

// Hace daño al jugador cuando lo toca
public class DanoContacto : MonoBehaviour
{
    public int dano = 20;

    // El enemigo se muere al chocar
    public bool morirAlChocar = true;

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.tag == "Player")
        {
            otro.GetComponent<Vida>().RecibirDano(dano);

            if (morirAlChocar == true)
            {
                Destroy(gameObject);
            }
        }
    }
}
