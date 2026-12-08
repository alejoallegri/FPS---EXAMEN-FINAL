using UnityEngine;
using UnityEngine.InputSystem;

public class ControlArma : MonoBehaviour
{
    public GameObject bala;
    public Transform puntoDisparo;
    public int municion = 100;
    public float tiempoEntreDisparos = 0.3f;

    private float tiempoActual = 0f;
    private GestorJuego gestor;

    void Start()
    {
        gestor = FindFirstObjectByType<GestorJuego>();
    }

    void Update()
    {
        tiempoActual += Time.deltaTime;
        if (Mouse.current != null && Mouse.current.leftButton.isPressed && municion > 0 && tiempoActual >= tiempoEntreDisparos)
        {
            Disparar();
            tiempoActual = 0f;
        }
    }

    void Disparar()
    {
        if (bala == null || puntoDisparo == null) return;
        Instantiate(bala, puntoDisparo.position, puntoDisparo.rotation);
        municion--;
        if (gestor != null) gestor.RegistrarDisparo();
    }

    public void AgregarMunicion(int cantidad)
    {
        municion = Mathf.Clamp(municion + cantidad, 0, 100);
        Debug.Log("Municion: " + municion);
    }
}
