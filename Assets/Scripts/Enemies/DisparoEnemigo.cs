using UnityEngine;

public class DisparoEnemigo : MonoBehaviour
{
    public GameObject proyectil;
    public Transform puntoDeDisparo;
    public float tiempoEntreDisparos = 2;

    // 1 = recto, 2 = escopeta, 3 = apuntado
    public int tipoDisparo = 1;

    // Escopeta
    public float anguloEscopeta = 20;

    float contador = 0;

    void Update()
    {
        contador = contador + Time.deltaTime;

        if (contador >= tiempoEntreDisparos)
        {
            contador = 0;

            if (tipoDisparo == 1)
            {
                // Recto
                Disparar(0);
            }
            if (tipoDisparo == 2)
            {
                // Tres balas abiertas
                Disparar(anguloEscopeta);
                Disparar(0);
                Disparar(-anguloEscopeta);
            }
            if (tipoDisparo == 3)
            {
                // apuntada
                DispararAlJugador();
            }
        }
    }

    void Disparar(float angulo)
    {
        // la bala avanza girada
        Instantiate(proyectil, puntoDeDisparo.position, Quaternion.Euler(0, 0, angulo));
    }

    void DispararAlJugador()
    {
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");

        // si no hay jugador no se dispara
        if (jugador != null)
        {
            // distancia en x y en y hasta el jugador
            float distanciaX = jugador.transform.position.x - puntoDeDisparo.position.x;
            float distanciaY = jugador.transform.position.y - puntoDeDisparo.position.y;

            // calcular el angulo
            float angulo = Mathf.Atan2(distanciaY, distanciaX) * Mathf.Rad2Deg + 180;

            Disparar(angulo);
        }
    }
}