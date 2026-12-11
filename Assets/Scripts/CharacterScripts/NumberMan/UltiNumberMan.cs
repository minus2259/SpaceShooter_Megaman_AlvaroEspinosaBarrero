using UnityEngine;


public class UltiNumberMan : MonoBehaviour
{
    public GameObject dado;
    public Transform puntoDeDisparo;
    public int golpesNecesarios = 20;
    public float tiempoEntreDados = 0.15f;
    public int danoExtra = 10;

    int golpes = 0;
    float contador = 0;
    int dadosLanzados = 0;
    bool usandoUlti = false;
    Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (usandoUlti == false)
        {
            // si esta cargada y pulso la X, empieza la ulti
            if (golpes >= golpesNecesarios && Input.GetKeyDown(KeyCode.X))
            {
                usandoUlti = true;
                dadosLanzados = 0;
                contador = 0;
                golpes = 0;

                // empieza la animacion de ataque
                animator.SetBool("ulti", true);
            }
        }
        else
        {
            contador = contador + Time.deltaTime;

            // Lanza dados pero solo mientras la animación es la de mantener
            if (contador >= tiempoEntreDados && animator.GetCurrentAnimatorStateInfo(0).IsName("AtaqueMantener"))
            {
                contador = 0;
                dadosLanzados = dadosLanzados + 1;

                GameObject nuevo = Instantiate(dado, puntoDeDisparo.position, Quaternion.identity);
                DadoProyectil dadoNuevo = nuevo.GetComponent<DadoProyectil>();
                dadoNuevo.prefabDado = dado;

                // Se sacan los números en orden
                dadoNuevo.numeroForzado = dadosLanzados;

                // daño++
                dadoNuevo.dano = dadoNuevo.dano + danoExtra;

                // ultimo dado termina ulti
                if (dadosLanzados == 6)
                {
                    usandoUlti = false;
                    animator.SetBool("ulti", false);
                }
            }
        }
    }

    // Ver si ulti está cargada
    public bool EstaCargada()
    {
        return golpes >= golpesNecesarios;
    }


    // La ulti no se carga cuando sus propios dados golpean a un enemigo
    public void SumarGolpe()
    {
        
        if (usandoUlti == false)
        {
            golpes = golpes + 1;
        }
    }
}