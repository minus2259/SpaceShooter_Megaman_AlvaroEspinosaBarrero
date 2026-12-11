using Unity.VisualScripting;
using UnityEngine;

public class MoverSuelo1 : MonoBehaviour
{

    public float velocidad = 2;
    public float limite = -10;
    public float salto = 20;


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Esto lo mueve a la izquierda v
        transform.Translate(-velocidad * Time.deltaTime, 0, 0);


        //Esto si se sale por la izquierda, vuelve a la derecha
        if (transform.position.x < limite)
        {
            transform.Translate(salto, 0, 0);
        }
    }
}
