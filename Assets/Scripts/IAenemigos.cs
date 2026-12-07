using UnityEngine;
using UnityEngine.AI;

public class IAEnemigo : MonoBehaviour
{
    public Transform jugador;

    private NavMeshAgent agente;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (jugador != null)
        {
            agente.SetDestination(jugador.position);
        }
    }
}