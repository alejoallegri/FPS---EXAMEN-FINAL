using UnityEngine;

public class GestorJuego : MonoBehaviour
{
    public GameObject jugador;

    public int puntuacion = 0;
    public int enemigosEliminados = 0;
    public int archivosRecogidos = 0;
    public int disparosRealizados = 0;
    public int disparosAcertados = 0;
    public string nombreOperador = "OPERADOR";

    public void SumarPuntos(int puntos) { puntuacion += puntos; }

    public void RegistrarDisparo() { disparosRealizados++; }

    public void RegistrarImpacto() { disparosAcertados++; }

    public float ObtenerPrecision()
    {
        if (disparosRealizados <= 0) return 0f;
        return Mathf.Clamp((float)disparosAcertados / disparosRealizados * 100f, 0f, 100f);
    }

    public void RecogerArchivo()
    {
        if (archivosRecogidos >= 4) return;

        archivosRecogidos++;
        SumarPuntos(1000);

        HUD hud = FindFirstObjectByType<HUD>();
        if (hud != null)
        {
            if (archivosRecogidos == 4)
            {
                hud.MostrarMensaje(
                    "¡ARCHIVOS COMPLETOS!\\nVolvé a la terminal y presioná E para entregar los archivos.",
                    5f
                );
            }
            else
            {
                hud.MostrarMensaje("¡Archivo recogido! +1000 puntos", 2f);
            }
        }

        Debug.Log("Archivos recogidos: " + archivosRecogidos + "/4");
        Debug.Log("Puntuacion actual: " + puntuacion);
    }

    public void ProcesarMuerte(GameObject objeto)
    {
        if (objeto == jugador)
        {
            PerderPartida();
        }
        else
        {
            EnemigoEliminado();
            SumarPuntos(100);
            Destroy(objeto);
            Debug.Log("Enemigo eliminado: +100 puntos");
            Debug.Log("Puntuacion actual: " + puntuacion);
        }
    }

    public void EnemigoEliminado() { enemigosEliminados++; }

    public void PerderPartida()
    {
        Time.timeScale = 0f;
        ControlMenu menu = FindFirstObjectByType<ControlMenu>();
        if (menu != null) menu.MostrarDerrota();
        Debug.Log("PERDISTE");
    }

    public void GanarPartida()
    {
        Time.timeScale = 0f;
        ControlMenu menu = FindFirstObjectByType<ControlMenu>();
        if (menu != null) menu.MostrarVictoria();
        Debug.Log("¡ARCHIVO NEGRO COMPLETADO!");
        Debug.Log("Puntuacion final: " + puntuacion);
    }

    public void PausarJuego() { Time.timeScale = 0f; }
    public void ReanudarJuego() { Time.timeScale = 1f; }
}
