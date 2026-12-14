
using UnityEngine;
using UnityEngine.InputSystem;

public class ControlArma : MonoBehaviour
{
    public Transform puntoDisparo;
    public int municion = 100;
    public float tiempoEntreDisparos = 0.3f;
    public float alcance = 100f;
    public float daño = 25f;
    public Light linterna;
    public LineRenderer rayoVisual;
    public ParticleSystem destelloDisparo;
    public AudioSource sonidoDisparo;

    private float tiempoActual = 0f;
    private GestorJuego gestor;

    void Start()
    {
        gestor = FindFirstObjectByType<GestorJuego>();

        if (rayoVisual != null)
        {
            rayoVisual.positionCount = 2;
            rayoVisual.enabled = false;
        }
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

        if (Keyboard.current != null &&
            Keyboard.current.fKey.wasPressedThisFrame &&
            linterna != null)
        {
            linterna.enabled = !linterna.enabled;
        }
    }

    void Disparar()
    {
        if (puntoDisparo == null) return;

        if (destelloDisparo != null)
            destelloDisparo.Play();

        if (sonidoDisparo != null)
            sonidoDisparo.Play();

        municion--;

        if (gestor != null)
            gestor.RegistrarDisparo();

        RaycastHit impacto;
        Vector3 destino = puntoDisparo.position + puntoDisparo.forward * alcance;

        if (Physics.Raycast(
            puntoDisparo.position,
            puntoDisparo.forward,
            out impacto,
            alcance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
        {
            destino = impacto.point;

            SistemaVida vida = impacto.collider.GetComponentInParent<SistemaVida>();

            if (vida != null)
            {
                vida.RecibirDaño(daño);

                if (vida.gameObject.CompareTag("Enemigo") && gestor != null)
                    gestor.RegistrarImpacto();
            }
        }

        if (rayoVisual != null)
        {
            rayoVisual.SetPosition(0, puntoDisparo.position);
            rayoVisual.SetPosition(1, destino);
            rayoVisual.enabled = true;
            CancelInvoke(nameof(OcultarRayo));
            Invoke(nameof(OcultarRayo), 0.08f);
        }
    }

    void OcultarRayo()
    {
        if (rayoVisual != null)
            rayoVisual.enabled = false;
    }

    public void AgregarMunicion(int cantidad)
    {
        municion = Mathf.Clamp(municion + cantidad, 0, 100);
        Debug.Log("Municion: " + municion);
    }
}
