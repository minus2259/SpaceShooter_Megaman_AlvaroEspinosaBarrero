using UnityEngine;

public class DadoProyectil : MonoBehaviour
{

    public float velocidad = 8;
    public int dano = 10;
    public float tiempoDeVida = 4;

    public GameObject prefabNumero;
    public Sprite[] caras;

    [HideInInspector] public GameObject prefabDado;
    [HideInInspector] public bool puedeTirar = true;
    [HideInInspector] public int numeroForzado = 0;
    [HideInInspector] public GameObject enemigoIgnorado;


    bool penetrante = false;
    int rebotes = 0;
    GameObject objetivo;


    void Start()
    {
        Destroy(gameObject, tiempoDeVida);
    }

    // Update is called once per framea
    void Update()
    {
        if (rebotes > 0)
        {
            // si esta rebotando va hacia el enemigo
            if (objetivo == null)
            {
                objetivo = BuscarEnemigoCercano();
            }

            if (objetivo == null)
            {
                // no quedan enemigos
                Destroy(gameObject);
            }
            else
            {
                transform.position = Vector3.MoveTowards(transform.position, objetivo.transform.position, velocidad * Time.deltaTime);
            }
        }
        else
        {
            // si no, va recto hacia delante
            transform.Translate(velocidad * Time.deltaTime, 0, 0);
        }
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        // solo hace algo si choca con un enemigo
        // y que no sea el enemigo del que acaba de salir
        if (otro.tag == "Enemigo" && otro.gameObject != enemigoIgnorado)
        {
            // hacer dano al enemigo
            otro.GetComponent<Vida>().RecibirDano(dano);
            enemigoIgnorado = otro.gameObject;

            // cargar la ulti del jugador
            GameObject jugador = GameObject.FindGameObjectWithTag("Player");
            if (jugador != null)
            {
                UltiNumberMan ulti = jugador.GetComponent<UltiNumberMan>();
                if (ulti != null)
                {
                    ulti.SumarGolpe();
                }
            }

            if (penetrante == true)
            {
                // sigue hacia delante, no hace nada mas
            }
            else if (rebotes > 0)
            {
                // le quita un rebote y busca el siguiente enemigo
                rebotes = rebotes - 1;
                if (rebotes == 0)
                {
                    Destroy(gameObject);
                }
                else
                {
                    objetivo = BuscarEnemigoCercano();
                }
            }
            else if (puedeTirar == false)
            {
                // los dados pequenos no tiran, cuentan como un 1
                Destroy(gameObject);
            }
            else
            {
                TirarDado();
            }
        }
    }

    void TirarDado()
    {
        // numero aleatorio del 1 al 6 (el 7 no entra)
        int numero = Random.Range(1, 7);

        // Esto es para la ulti, que tira dados en orden. Está en el otro script.
        if (numeroForzado != 0)
        {
            numero = numeroForzado;
        }

        MostrarNumero(numero);

        if (numero == 1)
        {
            // solo golpea
            Destroy(gameObject);
        }
        if (numero == 2)
        {
            // se divide en dos, uno arriba y otro abajo
            CrearDado(90, false);
            CrearDado(-90, false);
            Destroy(gameObject);
        }
        if (numero == 3)
        {
            // rebota entre los 3 enemigos mas cercanos
            rebotes = 3;
            objetivo = BuscarEnemigoCercano();
        }
        if (numero == 4)
        {
            // atraviesa a los enemigos
            penetrante = true;
        }
        if (numero == 5)
        {
            // 5 dados en escopeta
            CrearDado(-30, false);
            CrearDado(-15, false);
            CrearDado(0, false);
            CrearDado(15, false);
            CrearDado(30, false);
            Destroy(gameObject);
        }
        if (numero == 6)
        {
            // salen dos dados nuevos que tambien pueden tirar
            CrearDado(20, true);
            CrearDado(-20, true);
            Destroy(gameObject);
        }
    }

    void CrearDado(float angulo, bool puedeTirarNuevo)
    {
        // crear el dado girado hacia donde tiene que ir
        GameObject nuevo = Instantiate(prefabDado, transform.position, Quaternion.Euler(0, 0, angulo));

        DadoProyectil dadoNuevo = nuevo.GetComponent<DadoProyectil>();
        dadoNuevo.prefabDado = prefabDado;
        dadoNuevo.puedeTirar = puedeTirarNuevo;
        dadoNuevo.enemigoIgnorado = enemigoIgnorado;
        dadoNuevo.dano = dano;

        // los que no tiran son mas pequenos
        if (puedeTirarNuevo == false)
        {
            nuevo.transform.localScale = new Vector3(0.6f, 0.6f, 1);
        }
    }

    GameObject BuscarEnemigoCercano()
    {
        GameObject[] enemigos = GameObject.FindGameObjectsWithTag("Enemigo");
        GameObject masCercano = null;
        float distanciaMasCorta = 1000;

        // Busco al enemigo más cercano
        for (int i = 0; i < enemigos.Length; i++)
        {
            if (enemigos[i] != enemigoIgnorado)
            {
                float distancia = Vector3.Distance(transform.position, enemigos[i].transform.position);
                if (distancia < distanciaMasCorta)
                {
                    distanciaMasCorta = distancia;
                    masCercano = enemigos[i];
                }
            }
        }

        return masCercano;
    }

    void MostrarNumero(int numero)
    {
        if (prefabNumero != null)
        {
            GameObject cartel = Instantiate(prefabNumero, transform.position, Quaternion.identity);
            // el numero 1 esta en la posicion 0 de la lista, por eso el -1
            cartel.GetComponent<SpriteRenderer>().sprite = caras[numero - 1];
        }
    }



    void OnTriggerStay2D(Collider2D otro)
    {
        OnTriggerEnter2D(otro);
    }


} 

    

