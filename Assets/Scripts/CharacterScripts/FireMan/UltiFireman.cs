using UnityEngine;

public class UltiFireman : MonoBehaviour
{
    public GameObject olaFuego;
    public int golpesNecesarios = 15;

    
    public float xInicio = 9;
    public float yCentro = 0;

    
    public bool salirDelJugador = false;

    
    public float tiempoAtaque = 0.5f;

    int golpes = 0;
    float contador = 0;
    bool usandoUlti = false;
    bool olaLanzada = false;
    Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (usandoUlti == false)
        {
            
            if (golpes >= golpesNecesarios && Input.GetKeyDown(KeyCode.X))
            {
                usandoUlti = true;
                olaLanzada = false;
                contador = 0;
                golpes = 0;

                
                animator.SetBool("ulti", true);
            }
        }
        else
        {
            //Lanzar ola
            if (olaLanzada == false && animator.GetCurrentAnimatorStateInfo(0).IsName("AtaqueMantener"))
            {
                if (salirDelJugador == true)
                {
                    Instantiate(olaFuego, transform.position, Quaternion.identity);
                }
                else
                {
                    Instantiate(olaFuego, new Vector3(xInicio, yCentro, 0), Quaternion.identity);
                }

                olaLanzada = true;
                contador = 0;
            }

            // Terminar Ulti
            if (olaLanzada == true)
            {
                contador = contador + Time.deltaTime;

                if (contador >= tiempoAtaque)
                {
                    usandoUlti = false;
                    animator.SetBool("ulti", false);
                }
            }
        }
    }

    
    public void SumarGolpe()
    {
        
        if (usandoUlti == false)
        {
            golpes = golpes + 1;
        }
    }
}