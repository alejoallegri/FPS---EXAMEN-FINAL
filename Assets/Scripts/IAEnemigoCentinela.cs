using UnityEngine;

public class IAEnemigoCentinela : MonoBehaviour
{
    public Transform jugador;
    public Transform conoVision;

    public float velocidadGiro = 60f;
    public float anguloGiro = 360f;

    public float distanciaVision = 12f;
    public float anguloVision = 45f;

    public float daño = 20f;
    public float tiempoEntreAtaques = 3f;

    private float tiempoActual = 0f;
    private float giroActual = 0f;
    private float direccionGiro = 1f;

    private SistemaVida vidaJugador;

    void Start()
    {
        vidaJugador = jugador.GetComponent<SistemaVida>();
    }

    void Update()
    {
        GirarCono();
        DetectarJugador();
    }

    void GirarCono()
    {
        float giro = velocidadGiro * Time.deltaTime * direccionGiro;

        conoVision.Rotate(0, giro, 0, Space.Self);

        giroActual += Mathf.Abs(giro);

        if (anguloGiro < 360f && giroActual >= anguloGiro)
        {
            giroActual = 0f;
            direccionGiro *= -1f;
        }
    }

    void DetectarJugador()
    {
        if (jugador == null || vidaJugador == null)
            return;

        tiempoActual += Time.deltaTime;

        Vector3 direccion = jugador.position - conoVision.position;

        float distancia = direccion.magnitude;
        float angulo = Vector3.Angle(conoVision.forward, direccion);

        if (distancia <= distanciaVision &&
            angulo <= anguloVision &&
            tiempoActual >= tiempoEntreAtaques)
        {
            vidaJugador.RecibirDaño(daño);
            tiempoActual = 0f;

            Debug.Log("¡El centinela atacó!");
        }
    }
}