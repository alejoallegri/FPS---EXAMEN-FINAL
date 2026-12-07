
using UnityEngine;

public class GestorJuego : MonoBehaviour
{
    public GameObject jugador;

    public int puntuacion = 0;
    public int enemigosEliminados = 0;
    public int archivosRecogidos = 0;

    public void SumarPuntos(int puntos)
    {
        puntuacion += puntos;
    }

    public void RecogerArchivo()
    {
        if (archivosRecogidos >= 4)
            return;

        archivosRecogidos++;

        Debug.Log("Archivos recogidos: " + archivosRecogidos + "/4");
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

    public void EnemigoEliminado()
    {
        enemigosEliminados++;
    }

    public void PerderPartida()
    {
        Debug.Log("PERDISTE");
        Time.timeScale = 0f;
    }

    public void GanarPartida()
    {
        Debug.Log("¡ARCHIVO NEGRO COMPLETADO!");
        Debug.Log("Puntuacion final: " + puntuacion);
    }
}
