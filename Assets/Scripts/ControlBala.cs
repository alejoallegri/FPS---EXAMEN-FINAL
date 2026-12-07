using UnityEngine;

public class ControlBala : MonoBehaviour
{
    public float velocidad = 30f;
    public float daño = 25f;
    public float tiempoVida = 3f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = transform.forward * velocidad;

        Destroy(gameObject, tiempoVida);
    }

    void OnCollisionEnter(Collision collision)
    {
        SistemaVida vida = collision.gameObject.GetComponent<SistemaVida>();

        if (vida != null)
        {
            vida.RecibirDaño(daño);
        }

        Destroy(gameObject);
    }
}