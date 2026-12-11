using JetBrains.Annotations;
using UnityEngine;

public class Vida : MonoBehaviour
{
    public int vida = 100;

   public void RecibirDano(int cantidad)
    {
        vida = vida - cantidad;

        // si es el jugador, enseña la animacion de dano
        if (tag == "Player")
        {
            Animator animator = GetComponent<Animator>();
            animator.SetTrigger("dano");
        }

        if (vida <= 0)
        {
            Destroy(gameObject);
        }
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
