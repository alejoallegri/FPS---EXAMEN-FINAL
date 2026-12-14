
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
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

    [Header("Sonidos de resultado")]
    public AudioClip sonidoVictoria;
    public AudioClip sonidoDerrota;
    [Range(0f, 1f)]
    public float volumenSonidos = 1f;

    private RecordsYArray records;
    private TMP_InputField campoNombre;
    private TextMeshProUGUI textoAviso;
    private bool recordGuardado = false;

    void Start()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        records = GetComponent<RecordsYArray>();

        if (records == null)
            records = gameObject.AddComponent<RecordsYArray>();

        PrepararFondo(panelMenu);
        PrepararFondo(panelResultados);
        OcultarElementosViejosDelMenu();
        CrearMenuPrincipal();
        ConectarBotonesDeResultados();

        panelMenu.SetActive(true);
        panelResultados.SetActive(false);
        hud.SetActive(false);

        if (PlayerPrefs.GetInt("ReintentarDirecto", 0) == 1)
        {
            PlayerPrefs.SetInt("ReintentarDirecto", 0);
            campoNombre.text = PlayerPrefs.GetString("NombreOperadorActual", "");
            Jugar();
        }
    }

    void PrepararFondo(GameObject panel)
    {
        Image imagen = panel.GetComponent<Image>();

        if (imagen != null)
            imagen.color = Color.black;
    }

    void OcultarElementosViejosDelMenu()
    {
        for (int i = 0; i < panelMenu.transform.childCount; i++)
            panelMenu.transform.GetChild(i).gameObject.SetActive(false);
    }

    void CrearMenuPrincipal()
    {
        CrearTexto(panelMenu.transform, "ARCHIVO NEGRO", 48, new Vector2(0, 420), new Vector2(900, 90), TextAlignmentOptions.Center, Color.white);
        CrearTexto(panelMenu.transform, "SISTEMA DE REGISTRO DE OPERADORES", 22, new Vector2(0, 355), new Vector2(900, 45), TextAlignmentOptions.Center, new Color(0.65f, 0.7f, 0.75f));
        CrearTexto(panelMenu.transform, "IDENTIFICACIÓN DEL OPERADOR", 24, new Vector2(0, 285), new Vector2(700, 45), TextAlignmentOptions.Center, Color.white);

        campoNombre = CrearCampoNombre(panelMenu.transform, new Vector2(0, 225));
        textoAviso = CrearTexto(panelMenu.transform, "", 18, new Vector2(0, 175), new Vector2(800, 35), TextAlignmentOptions.Center, new Color(1f, 0.35f, 0.35f));

        CrearTexto(panelMenu.transform, "MEJORES OPERADORES", 28, new Vector2(0, 105), new Vector2(900, 50), TextAlignmentOptions.Center, Color.white);

        CrearTexto(panelMenu.transform, "PUESTO", 18, new Vector2(-540, 45), new Vector2(150, 35), TextAlignmentOptions.Center, new Color(0.5f, 0.75f, 0.9f));
        CrearTexto(panelMenu.transform, "OPERADOR", 18, new Vector2(-220, 45), new Vector2(300, 35), TextAlignmentOptions.Center, new Color(0.5f, 0.75f, 0.9f));
        CrearTexto(panelMenu.transform, "PUNTOS", 18, new Vector2(180, 45), new Vector2(180, 35), TextAlignmentOptions.Center, new Color(0.5f, 0.75f, 0.9f));
        CrearTexto(panelMenu.transform, "TIEMPO", 18, new Vector2(500, 45), new Vector2(180, 35), TextAlignmentOptions.Center, new Color(0.5f, 0.75f, 0.9f));

        for (int i = 0; i < 5; i++)
        {
            float y = 0 - i * 48;

            CrearTexto(panelMenu.transform, records.records[i, 0], 20, new Vector2(-540, y), new Vector2(150, 35), TextAlignmentOptions.Center, Color.white);
            CrearTexto(panelMenu.transform, records.records[i, 1], 20, new Vector2(-220, y), new Vector2(300, 35), TextAlignmentOptions.Center, Color.white);
            CrearTexto(panelMenu.transform, records.records[i, 2], 20, new Vector2(180, y), new Vector2(180, 35), TextAlignmentOptions.Center, Color.white);
            CrearTexto(panelMenu.transform, records.records[i, 3], 20, new Vector2(500, y), new Vector2(180, 35), TextAlignmentOptions.Center, Color.white);
        }

        CrearBoton(panelMenu.transform, "JUGAR", new Vector2(-170, -330), Jugar);
        CrearBoton(panelMenu.transform, "SALIR", new Vector2(170, -330), Salir);
    }

    TextMeshProUGUI CrearTexto(Transform padre, string contenido, float tamaño, Vector2 posicion, Vector2 dimensiones, TextAlignmentOptions alineacion, Color color)
    {
        GameObject objeto = new GameObject("Texto_" + contenido);
        objeto.transform.SetParent(padre, false);

        RectTransform rect = objeto.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = dimensiones;

        TextMeshProUGUI texto = objeto.AddComponent<TextMeshProUGUI>();
        texto.text = contenido;
        texto.fontSize = tamaño;
        texto.alignment = alineacion;
        texto.color = color;
        texto.raycastTarget = false;

        if (TMP_Settings.defaultFontAsset != null)
            texto.font = TMP_Settings.defaultFontAsset;

        return texto;
    }

    TMP_InputField CrearCampoNombre(Transform padre, Vector2 posicion)
    {
        GameObject objeto = new GameObject("CampoNombre");
        objeto.transform.SetParent(padre, false);

        RectTransform rect = objeto.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = new Vector2(500, 55);

        Image fondo = objeto.AddComponent<Image>();
        fondo.color = new Color(0.12f, 0.12f, 0.12f, 1f);

        TMP_InputField campo = objeto.AddComponent<TMP_InputField>();
        campo.targetGraphic = fondo;
        campo.characterLimit = 20;
        campo.lineType = TMP_InputField.LineType.SingleLine;

        GameObject area = new GameObject("AreaTexto");
        area.transform.SetParent(objeto.transform, false);

        RectTransform rectArea = area.AddComponent<RectTransform>();
        rectArea.anchorMin = Vector2.zero;
        rectArea.anchorMax = Vector2.one;
        rectArea.offsetMin = new Vector2(12, 5);
        rectArea.offsetMax = new Vector2(-12, -5);
        campo.textViewport = rectArea;

        TextMeshProUGUI texto = CrearTexto(area.transform, "", 22, Vector2.zero, new Vector2(460, 45), TextAlignmentOptions.Left, Color.white);
        texto.rectTransform.anchorMin = Vector2.zero;
        texto.rectTransform.anchorMax = Vector2.one;
        texto.rectTransform.offsetMin = Vector2.zero;
        texto.rectTransform.offsetMax = Vector2.zero;
        campo.textComponent = texto;

        TextMeshProUGUI placeholder = CrearTexto(area.transform, "Escriba su nombre de operador...", 20, Vector2.zero, new Vector2(460, 45), TextAlignmentOptions.Left, new Color(0.6f, 0.6f, 0.6f));
        placeholder.rectTransform.anchorMin = Vector2.zero;
        placeholder.rectTransform.anchorMax = Vector2.one;
        placeholder.rectTransform.offsetMin = Vector2.zero;
        placeholder.rectTransform.offsetMax = Vector2.zero;
        campo.placeholder = placeholder;

        return campo;
    }

    void CrearBoton(Transform padre, string etiqueta, Vector2 posicion, UnityEngine.Events.UnityAction accion)
    {
        GameObject objeto = new GameObject("Boton" + etiqueta);
        objeto.transform.SetParent(padre, false);

        RectTransform rect = objeto.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = new Vector2(260, 65);

        Image imagen = objeto.AddComponent<Image>();
        imagen.color = new Color(0.16f, 0.19f, 0.22f, 1f);

        Button boton = objeto.AddComponent<Button>();
        boton.targetGraphic = imagen;
        boton.onClick.AddListener(accion);

        CrearTexto(objeto.transform, etiqueta, 24, Vector2.zero, new Vector2(250, 60), TextAlignmentOptions.Center, Color.white);
    }

    void ConectarBotonesDeResultados()
    {
        Transform botonReintentar = panelResultados.transform.Find("BotonReintentar");
        Transform botonMenu = panelResultados.transform.Find("BotonMenuPrincipal");

        if (botonReintentar != null)
        {
            Button boton = botonReintentar.GetComponent<Button>();

            if (boton != null)
            {
                boton.onClick.RemoveAllListeners();
                boton.onClick.AddListener(ReiniciarPartida);

                TextMeshProUGUI etiqueta = botonReintentar.GetComponentInChildren<TextMeshProUGUI>();

                if (etiqueta != null)
                    etiqueta.text = "REINTENTAR";
            }
        }

        if (botonMenu != null)
        {
            Button boton = botonMenu.GetComponent<Button>();

            if (boton != null)
            {
                boton.onClick.RemoveAllListeners();
                boton.onClick.AddListener(VolverAlMenu);

                TextMeshProUGUI etiqueta = botonMenu.GetComponentInChildren<TextMeshProUGUI>();

                if (etiqueta != null)
                    etiqueta.text = "MENÚ PRINCIPAL";
            }
        }
    }

    public void Jugar()
    {
        string nombre = campoNombre.text.Trim();

        if (nombre == "")
        {
            textoAviso.text = "DEBE INGRESAR UN NOMBRE PARA CONTINUAR";
            return;
        }

        gestor.nombreOperador = nombre;
        PlayerPrefs.SetString("NombreOperadorActual", nombre);
        PlayerPrefs.Save();

        recordGuardado = false;
        panelMenu.SetActive(false);
        panelResultados.SetActive(false);
        hud.SetActive(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        gestor.ReanudarJuego();
    }

    public void MostrarVictoria()
    {
        ReproducirSonido(sonidoVictoria);
        MostrarResultados("MISIÓN CUMPLIDA");
    }

    public void MostrarDerrota()
    {
        ReproducirSonido(sonidoDerrota);
        MostrarResultados("MISIÓN FALLIDA");
    }

    void ReproducirSonido(AudioClip sonido)
    {
        if (sonido == null)
            return;

        Vector3 posicion = Camera.main != null
            ? Camera.main.transform.position
            : transform.position;

        AudioSource.PlayClipAtPoint(sonido, posicion, volumenSonidos);
    }

    void MostrarResultados(string resultado)
    {
        hud.SetActive(false);
        panelMenu.SetActive(false);
        panelResultados.SetActive(true);

        textoResultado.text = resultado;
        textoResultado.color = resultado == "MISIÓN CUMPLIDA"
            ? new Color(0.2f, 0.85f, 0.4f)
            : new Color(0.95f, 0.2f, 0.2f);

        textoEnemigos.text = "ENEMIGOS ELIMINADOS: " + gestor.enemigosEliminados;
        textoArchivos.text = "ARCHIVOS RECUPERADOS: " + gestor.archivosRecogidos + "/4";
        textoPuntuacionFinal.text = "PUNTUACIÓN FINAL: " + gestor.puntuacion;

        float tiempoUsado = temporizador.tiempoInicial - temporizador.tiempoRestante;
        int minutos = Mathf.FloorToInt(tiempoUsado / 60);
        int segundos = Mathf.FloorToInt(tiempoUsado % 60);
        string tiempoTexto = minutos.ToString("00") + ":" + segundos.ToString("00");

        textoTiempo.text = "TIEMPO EMPLEADO: " + tiempoTexto;
        textoPrecision.text = "PRECISIÓN: " + gestor.ObtenerPrecision().ToString("0") + "%";

        if (!recordGuardado)
        {
            records.AgregarRecord(gestor.nombreOperador, gestor.puntuacion, tiempoTexto);
            recordGuardado = true;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReiniciarPartida()
    {
        PlayerPrefs.SetInt("ReintentarDirecto", 1);
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Salir()
    {
        Application.Quit();
    }
}
