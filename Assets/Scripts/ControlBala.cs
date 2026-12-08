using UnityEngine;

public class ControlBala : MonoBehaviour
{
    public float velocidad = 30f;
    public float daño = 25f;
    public float tiempoVida = 3f;

    private Rigidbody rb;
    private GestorJuego gestor;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null) rb.linearVelocity = transform.forward * velocidad;
        gestor = FindFirstObjectByType<GestorJuego>();
        Destroy(gameObject, tiempoVida);
    }

    void OnCollisionEnter(Collision collision)
    {
        SistemaVida vida = collision.gameObject.GetComponent<SistemaVida>();
        if (vida != null)
        {
            if (collision.gameObject.CompareTag("Enemigo") && gestor != null)
                gestor.RegistrarImpacto();
            vida.RecibirDaño(daño);
        }
        Destroy(gameObject);
    }
}
