
using UnityEngine;
using UnityEngine.InputSystem;

public class ControlArma : MonoBehaviour
{
    public GameObject bala;
    public Transform puntoDisparo;

    public int municion = 100;
    public float tiempoEntreDisparos = 0.3f;

    private float tiempoActual = 0f;

    void Update()
    {
        tiempoActual += Time.deltaTime;

        if (Mouse.current != null &&
            Mouse.current.leftButton.isPressed &&
            municion > 0 &&
            tiempoActual >= tiempoEntreDisparos)
        {
            Disparar();
            tiempoActual = 0f;
        }
    }

    void Disparar()
    {
        Instantiate(bala, puntoDisparo.position, puntoDisparo.rotation);
        municion--;
    }

    public void AgregarMunicion(int cantidad)
    {
        municion += cantidad;

        if (municion > 100)
            municion = 100;

        Debug.Log("Municion: " + municion);
    }
}
