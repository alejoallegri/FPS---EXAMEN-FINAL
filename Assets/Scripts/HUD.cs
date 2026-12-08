
using UnityEngine;
using TMPro;


public class HUD : MonoBehaviour
{
    public TextMeshProUGUI textoVida;
    public TextMeshProUGUI textoMunicion;
    public TextMeshProUGUI textoArchivos;
    public TextMeshProUGUI textoPuntuacion;
    public TextMeshProUGUI textoTiempo;

    public SistemaVida vidaJugador;
    public ControlArma arma;
    public GestorJuego gestor;
    public Temporizador temporizador;
    void Update()
    {
        textoVida.text = "VIDA: " + vidaJugador.vidaActual;
        textoMunicion.text = "MUNICIÓN: " + arma.municion;
        textoArchivos.text = "ARCHIVOS: " + gestor.archivosRecogidos + "/4";
        textoPuntuacion.text = "PUNTOS: " + gestor.puntuacion;

        int minutos = Mathf.FloorToInt(temporizador.tiempoRestante / 60);
        int segundos = Mathf.FloorToInt(temporizador.tiempoRestante % 60);

        textoTiempo.text = "TIEMPO: " + minutos.ToString("00") + ":" + segundos.ToString("00");
    }
}
