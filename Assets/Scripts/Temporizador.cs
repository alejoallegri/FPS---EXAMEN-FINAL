
using UnityEngine;

public class Temporizador : MonoBehaviour
{
    public float tiempoInicial = 600f;

    public float tiempoRestante;

    public GestorJuego gestorJuego;

    private bool terminado = false;

    void Start()
    {
        tiempoRestante = tiempoInicial;
    }

    void Update()
    {
        if (terminado)
            return;

        tiempoRestante -= Time.deltaTime;

        if (tiempoRestante <= 0)
        {
            tiempoRestante = 0;
            terminado = true;

            gestorJuego.PerderPartida();
        }
    }
}
