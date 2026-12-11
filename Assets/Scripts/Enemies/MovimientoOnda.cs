using UnityEngine;

// Avanza hacia la izquierda serpenteando
public class MovimientoOnda : MonoBehaviour
{
    public float velocidad = 3;
    public float altura = 1;
    public float rapidezOnda = 3;
    public float limiteIzquierda = -9.5f;

    float yInicial;

    void Start()
    {
        // Guarda la Y a la que aparece
        yInicial = transform.position.y;
    }

    void Update()
    {
        //Avabza hacia la izquierda
        float x = transform.position.x - velocidad * Time.deltaTime;

        // subir y bajar
        float y = yInicial + Mathf.Sin(Time.time * rapidezOnda) * altura;

        transform.position = new Vector3(x, y, transform.position.z);

        if (transform.position.x < limiteIzquierda)
        {
            Destroy(gameObject);
        }
    }
}