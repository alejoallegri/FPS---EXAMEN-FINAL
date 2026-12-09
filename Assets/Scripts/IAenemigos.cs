
using UnityEngine;
using UnityEngine.AI;

public class IAEnemigo : MonoBehaviour
{
    public Transform jugador;
    public float rangoDeteccion = 15f;

    private NavMeshAgent agente;
    private bool detectado = false;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (jugador == null || agente == null || !agente.isOnNavMesh)
            return;

        if (!detectado)
        {
            float distancia = Vector3.Distance(transform.position, jugador.position);

            if (distancia <= rangoDeteccion)
            {
                detectado = true;
            }
        }

        if (detectado)
        {
            agente.SetDestination(jugador.position);
        }
    }
}
