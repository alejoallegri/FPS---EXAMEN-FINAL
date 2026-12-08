
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ControlMenu : MonoBehaviour
{
    public GestorJuego gestor;

    public GameObject panelMenu;
    public GameObject panelResultados;
    public GameObject hud;

    public TextMeshProUGUI textoResultado;
    public TextMeshProUGUI textoPrecision;
    public TextMeshProUGUI textoEnemigos;
    public TextMeshProUGUI textoTiempo;
    public TextMeshProUGUI textoArchivos;
    public TextMeshProUGUI textoPuntuacionFinal;

    public Temporizador temporizador;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        gestor.PausarJuego();
    }

    public void Jugar()
    {
        panelMenu.SetActive(false);
        panelResultados.SetActive(false);
        hud.SetActive(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        gestor.ReanudarJuego();
    }

    public void MostrarVictoria()
    {
        MostrarResultados("MISIÓN CUMPLIDA");
    }

    public void MostrarDerrota()
    {
        MostrarResultados("MISIÓN FALLIDA");
    }

    void MostrarResultados(string resultado)
    {
        hud.SetActive(false);
        panelMenu.SetActive(false);
        panelResultados.SetActive(true);

        textoResultado.text = resultado;
        textoEnemigos.text = "ENEMIGOS ELIMINADOS: " + gestor.enemigosEliminados;
        textoArchivos.text = "ARCHIVOS RECUPERADOS: " + gestor.archivosRecogidos + "/4";
        textoPuntuacionFinal.text = "PUNTUACIÓN FINAL: " + gestor.puntuacion;

        float tiempoUsado = temporizador.tiempoInicial - temporizador.tiempoRestante;
        int minutos = Mathf.FloorToInt(tiempoUsado / 60);
        int segundos = Mathf.FloorToInt(tiempoUsado % 60);

        textoTiempo.text = "TIEMPO EMPLEADO: " +
            minutos.ToString("00") + ":" + segundos.ToString("00");

        textoPrecision.text = "PRECISIÓN: PENDIENTE";

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void VolverAlMenu()
    {
        panelResultados.SetActive(false);
        panelMenu.SetActive(true);
        hud.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        gestor.PausarJuego();
    }

    public void ReiniciarPartida()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Salir()
    {
        Application.Quit();
    }
}
