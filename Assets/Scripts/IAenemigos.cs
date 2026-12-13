using UnityEngine;
using UnityEngine.AI;

public class IAEnemigo : MonoBehaviour
{
    public Transform jugador;
    public float rangoDeteccion = 40f;

    private NavMeshAgent agente;
    private AtaqueEnemigo ataque;
    private Animator animador;
    private enum EstadoEnemigo
    {
        Esperando,
        Persiguiendo,
        Atacando
    }

    private EstadoEnemigo estadoActual = EstadoEnemigo.Esperando;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        ataque = GetComponent<AtaqueEnemigo>();
        animador = GetComponentInChildren<Animator>();

        if (animador != null)
            animador.SetInteger("Estado", 0);

        if (jugador == null)
        {
            GameObject objetoJugador = GameObject.FindGameObjectWithTag("Player");

            if (objetoJugador != null)
                jugador = objetoJugador.transform;
        }

        // El ataque se activa únicamente cuando la máquina de estados
        // cambia al estado Atacando.
        if (ataque != null)
            ataque.enabled = false;

        if (agente == null)
            Debug.LogError("El enemigo no tiene NavMesh Agent", this);
        else if (!agente.isOnNavMesh)
            Debug.LogError("El enemigo no está sobre el NavMesh", this);
    }

    void Update()
    {
        if (jugador == null || agente == null || !agente.isOnNavMesh)
            return;

        float distancia = Vector3.Distance(transform.position, jugador.position);

        switch (estadoActual)
        {
            case EstadoEnemigo.Esperando:
                if (distancia <= rangoDeteccion)
                    CambiarEstado(EstadoEnemigo.Persiguiendo);
                break;

            case EstadoEnemigo.Persiguiendo:
                if (ataque != null && distancia <= ataque.distanciaAtaque)
                {
                    CambiarEstado(EstadoEnemigo.Atacando);
                }
                else
                {
                    agente.isStopped = false;
                    agente.SetDestination(jugador.position);
                }
                break;

            case EstadoEnemigo.Atacando:
                if (ataque == null || distancia > ataque.distanciaAtaque)
                {
                    CambiarEstado(EstadoEnemigo.Persiguiendo);
                }
                else
                {
                    agente.isStopped = true;
                }
                break;
        }
    }

    void CambiarEstado(EstadoEnemigo nuevoEstado)
    {
        if (estadoActual == nuevoEstado)
            return;

        estadoActual = nuevoEstado;
        if (animador != null)
        {
            animador.SetInteger("Estado", (int)estadoActual);
        }

        switch (estadoActual)
        {
            case EstadoEnemigo.Esperando:
                agente.isStopped = true;
                if (ataque != null)
                    ataque.enabled = false;
                break;

            case EstadoEnemigo.Persiguiendo:
                if (ataque != null)
                    ataque.enabled = false;

                agente.isStopped = false;
                agente.SetDestination(jugador.position);
                break;

            case EstadoEnemigo.Atacando:
                agente.isStopped = true;
                if (ataque != null)
                    ataque.enabled = true;
                break;
        }

        Debug.Log("Estado del enemigo: " + estadoActual, this);
    }
}
