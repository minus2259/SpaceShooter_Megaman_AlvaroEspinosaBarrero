using UnityEngine;

public class NumeroFlotante : MonoBehaviour
{
    public float velocidad = 1;
    public float tiempoDeVida = 0.6f;

    void Start()
    {
        Destroy(gameObject, tiempoDeVida);
    }

    void Update()
    {
        // flota
        transform.Translate(0, velocidad * Time.deltaTime, 0);
    }
}
