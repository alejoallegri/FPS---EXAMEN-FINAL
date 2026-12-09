
using UnityEngine;
using UnityEngine.InputSystem;

public class ControlArma : MonoBehaviour
{
    public Transform puntoDisparo;
    public int municion = 100;
    public float tiempoEntreDisparos = 0.3f;
    public float alcance = 100f;
    public float daño = 25f;

    private float tiempoActual = 0f;
    private GestorJuego gestor;

    void Start()
    {
        gestor = FindFirstObjectByType<GestorJuego>();
    }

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
        if (puntoDisparo == null) return;

        municion--;

        if (gestor != null)
            gestor.RegistrarDisparo();

        RaycastHit impacto;

        if (Physics.Raycast(
            puntoDisparo.position,
            puntoDisparo.forward,
            out impacto,
            alcance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
        {
            SistemaVida vida = impacto.collider.GetComponentInParent<SistemaVida>();

            if (vida != null)
            {
                vida.RecibirDaño(daño);

                if (vida.gameObject.CompareTag("Enemigo") && gestor != null)
                    gestor.RegistrarImpacto();
            }
        }
    }

    public void AgregarMunicion(int cantidad)
    {
        municion = Mathf.Clamp(municion + cantidad, 0, 100);
        Debug.Log("Municion: " + municion);
    }
}
