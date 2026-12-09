using UnityEngine;
using TMPro;
using System.Collections;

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

    private TextMeshProUGUI textoMensaje;

    void Start()
    {
        CrearTextoMensaje();
        CrearMira();
        MostrarMensaje("¡Buscá los 4 archivos!", 3f);
    }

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

    void CrearTextoMensaje()
    {
        Transform panelHUD = transform.Find("HUD");
        if (panelHUD == null)
            panelHUD = transform;

        GameObject objeto = new GameObject("TextoMensaje");
        objeto.transform.SetParent(panelHUD, false);

        RectTransform rect = objeto.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, 120f);
        rect.sizeDelta = new Vector2(900f, 120f);

        textoMensaje = objeto.AddComponent<TextMeshProUGUI>();
        textoMensaje.font = textoVida.font;
        textoMensaje.fontSize = 34f;
        textoMensaje.alignment = TextAlignmentOptions.Center;
        textoMensaje.color = Color.white;
        textoMensaje.raycastTarget = false;
        objeto.SetActive(false);
    }

    void CrearMira()
    {
        Transform panelHUD = transform.Find("HUD");
        if (panelHUD == null)
            panelHUD = transform;

        GameObject objeto = new GameObject("MiraArma");
        objeto.transform.SetParent(panelHUD, false);

        RectTransform rect = objeto.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(32f, 32f);

        TextMeshProUGUI mira = objeto.AddComponent<TextMeshProUGUI>();
        mira.font = textoVida.font;
        mira.text = "+";
        mira.fontSize = 25f;
        mira.fontStyle = FontStyles.Bold;
        mira.alignment = TextAlignmentOptions.Center;
        mira.color = Color.white;
        mira.outlineColor = Color.black;
        mira.outlineWidth = 0.2f;
        mira.raycastTarget = false;
    }

    public void MostrarMensaje(string mensaje, float duracion)
    {
        StopAllCoroutines();
        StartCoroutine(MensajeTemporal(mensaje, duracion));
    }

    IEnumerator MensajeTemporal(string mensaje, float duracion)
    {
        textoMensaje.text = mensaje;
        textoMensaje.gameObject.SetActive(true);

        yield return new WaitForSeconds(duracion);

        textoMensaje.gameObject.SetActive(false);
    }
}
