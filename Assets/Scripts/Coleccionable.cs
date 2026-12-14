
using UnityEngine;

public class Coleccionable : MonoBehaviour
{
    public enum TipoColeccionable
    {
        Archivo,
        Municion,
        Botiquin
    }

    [Header("Tipo de coleccionable")]
    public TipoColeccionable tipo;

    public int cantidad = 25;

    [Header("Sonidos de recogida")]
    public AudioClip sonidoArchivo;
    public AudioClip sonidoMunicion;
    public AudioClip sonidoBotiquin;
    [Range(0f, 1f)]
    public float volumenSonidos = 1f;

    [Header("Animacion")]
    public bool animarObjeto = false;
    public float velocidadRotacion = 90f;
    public float alturaFlotacion = 0.25f;
    public float velocidadFlotacion = 2f;

    private bool recogido = false;
    private Vector3 posicionInicial;

    [Header("Generador de drops")]
    public bool esGeneradorDrops = false;
    public GameObject plantillaBotiquin;
    public GameObject plantillaMunicion;

    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        if (!animarObjeto)
            return;

        // Rotacion de 360 grados.
        transform.Rotate(
            Vector3.up * velocidadRotacion * Time.deltaTime
        );

        // Movimiento suave hacia arriba y abajo.
        float movimiento = Mathf.Sin(
            Time.time * velocidadFlotacion
        ) * alturaFlotacion;

        transform.position = posicionInicial + Vector3.up * movimiento;
    }

    void OnTriggerEnter(Collider otro)
    {
        if (recogido || !otro.CompareTag("Player"))
            return;

        bool aplicado = false;
        AudioClip sonidoRecogida = null;

        switch (tipo)
        {
            case TipoColeccionable.Archivo:

                GestorJuego gestor =
                    FindFirstObjectByType<GestorJuego>();

                if (gestor != null && gestor.archivosRecogidos < 4)
                {
                    gestor.RecogerArchivo();
                    aplicado = true;
                    sonidoRecogida = sonidoArchivo;
                }

                break;

            case TipoColeccionable.Municion:

                ControlArma arma =
                    FindFirstObjectByType<ControlArma>();

                if (arma != null)
                {
                    arma.AgregarMunicion(cantidad);
                    aplicado = true;
                    sonidoRecogida = sonidoMunicion;
                }

                break;

            case TipoColeccionable.Botiquin:

                SistemaVida vida =
                    otro.GetComponent<SistemaVida>();

                if (vida != null && vida.vidaActual < vida.vidaMaxima)
                {
                    vida.RecibirCuracion(cantidad);
                    aplicado = true;
                    sonidoRecogida = sonidoBotiquin;
                }

                break;
        }

        if (aplicado)
        {
            recogido = true;

            if (sonidoRecogida != null)
            {
                AudioSource.PlayClipAtPoint(
                    sonidoRecogida,
                    transform.position,
                    volumenSonidos
                );
            }

            Destroy(gameObject);
        }
    }

    // Genera los objetos que dejan caer los enemigos.
    public void GenerarDrop(Vector3 posicion)
    {
        if (!esGeneradorDrops)
            return;

        // Cuatro resultados con 25% de probabilidad cada uno.
        int resultado = Random.Range(0, 4);

        // 0 = nada.
        // 1 = botiquin.
        // 2 = municion.
        // 3 = ambos.

        if (resultado == 1 || resultado == 3)
        {
            CrearDrop(
                plantillaBotiquin,
                posicion + Vector3.left * 0.5f
            );
        }

        if (resultado == 2 || resultado == 3)
        {
            CrearDrop(
                plantillaMunicion,
                posicion + Vector3.right * 0.5f
            );
        }
    }

    void CrearDrop(GameObject plantilla, Vector3 posicion)
    {
        if (plantilla == null)
            return;

        GameObject objeto = Instantiate(
            plantilla,
            posicion + Vector3.up * 0.5f,
            plantilla.transform.rotation
        );

        objeto.name = plantilla.name + " (Drop)";
        objeto.SetActive(true);
    }
}
