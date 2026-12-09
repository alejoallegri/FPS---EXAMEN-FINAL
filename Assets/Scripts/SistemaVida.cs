
using UnityEngine;

public class SistemaVida : MonoBehaviour
{
    public float vidaMaxima = 100f;
    public float vidaActual;

    public GestorJuego gestorJuego;

    void Start()
    {
        vidaActual = vidaMaxima;

        if (gestorJuego == null)
        {
            gestorJuego = FindFirstObjectByType<GestorJuego>();
        }
    }

    public void RecibirDaño(float daño)
    {
        if (vidaActual <= 0)
            return;

        vidaActual -= daño;

        if (gameObject.CompareTag("Enemigo") && gestorJuego != null)
        {
            gestorJuego.SumarPuntos(10);
        }

        if (vidaActual <= 0)
        {
            vidaActual = 0;
            Morir();
        }
    }

    public void RecibirCuracion(float cantidad)
    {
        if (vidaActual <= 0)
            return;

        vidaActual += cantidad;

        if (vidaActual > vidaMaxima)
            vidaActual = vidaMaxima;

        Debug.Log("Vida actual: " + vidaActual);
    }

    void Morir()
    {
        if (CompareTag("Enemigo"))
        {
            GeneradorDrops generador =
                FindFirstObjectByType<GeneradorDrops>();

            if (generador != null)
            {
                generador.GenerarDrop(transform.position);
            }
        }

        if (gestorJuego != null)
        {
            gestorJuego.ProcesarMuerte(gameObject);
        }
    }
}
