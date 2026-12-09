
using UnityEngine;

public class AtaqueEnemigo : MonoBehaviour
{
    public Transform jugador;

    public float distanciaAtaque = 1.8f;
    public float daño = 10f;
    public float tiempoEntreAtaques = 1.5f;

    private float tiempoActual = 0f;
    private SistemaVida vidaJugador;

    void Start()
    {
        GameObject objetoJugador = GameObject.FindGameObjectWithTag("Player");

        if (objetoJugador != null)
        {
            jugador = objetoJugador.transform;
            vidaJugador = objetoJugador.GetComponent<SistemaVida>();
        }
    }

    void Update()
    {
        if (jugador == null || vidaJugador == null)
            return;

        tiempoActual += Time.deltaTime;

        float distancia = Vector3.Distance(transform.position, jugador.position);

        if (distancia <= distanciaAtaque &&
            tiempoActual >= tiempoEntreAtaques)
        {
            Atacar();
            tiempoActual = 0f;
        }
    }

    void Atacar()
    {
        vidaJugador.RecibirDaño(daño);
        Debug.Log("El enemigo atacó al jugador");
    }
}
