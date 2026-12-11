using UnityEngine;

public class Disparo_Personaje: MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject proyectil;
    public Transform puntoDeDisparo;
    public float VelocidadDisparo = 0.3f;

    float contador = 0;
    Animator animator;
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        contador = contador + Time.deltaTime;

        if (Input.GetKey(KeyCode.Space))
        {
            //animación de atacar
            animator.SetBool("disparando", true);

            //controlar la shot speed
            if (contador >= VelocidadDisparo && animator.GetCurrentAnimatorStateInfo(0).IsName("AtaqueMantener"))
            {
                GameObject nuevo = Instantiate(proyectil, puntoDeDisparo.position, Quaternion.identity);
                contador = 0;

                    DadoProyectil dado = nuevo.GetComponent<DadoProyectil>();
                if(dado != null)
                {
                    dado.prefabDado = proyectil;
                }
            }
        }
        //parar
        else
        {
            animator.SetBool("disparando", false);
        }
    }
}
