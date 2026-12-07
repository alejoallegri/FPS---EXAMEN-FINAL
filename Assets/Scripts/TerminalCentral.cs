
using UnityEngine;
using UnityEngine.InputSystem;

public class CentralArchivos : MonoBehaviour
{
    public GestorJuego gestorJuego;

    private bool jugadorCerca = false;
    private bool archivosEntregados = false;

    void OnTriggerEnter(Collider otro)
    {
        if (otro.CompareTag("Player"))
            jugadorCerca = true;
    }

    void OnTriggerExit(Collider otro)
    {
        if (otro.CompareTag("Player"))
            jugadorCerca = false;
    }

    void Update()
    {
        if (!jugadorCerca || archivosEntregados)
            return;

        if (gestorJuego == null || gestorJuego.archivosRecogidos < 4)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            archivosEntregados = true;
            gestorJuego.GanarPartida();
        }
    }
}
