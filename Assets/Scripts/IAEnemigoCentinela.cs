using UnityEngine;

public class IAEnemigoCentinela : MonoBehaviour
{
    public Transform jugador;
    public Transform conoVision;

    public float velocidadGiro = 60f;
    public float distanciaVision = 12f;

    // Es la mitad del angulo total: 30 grados a cada lado = 60 grados.
    public float anguloVision = 30f;

    public float dañoPorSegundo = 10f;
    public float alturaConoVisual = 3f;

    private SistemaVida vidaJugador;
    private GameObject conoVisual;

    void Start()
    {
        if (jugador != null)
            vidaJugador = jugador.GetComponent<SistemaVida>();

        CrearConoVisual();
    }

    void Update()
    {
        GirarCono();
        DetectarJugador();
    }

    void GirarCono()
    {
        if (conoVision == null)
            return;

        // El cono gira continuamente sobre el eje vertical.
        conoVision.Rotate(0f, velocidadGiro * Time.deltaTime, 0f, Space.Self);
    }

    void DetectarJugador()
    {
        if (jugador == null || vidaJugador == null || conoVision == null)
            return;

        // Apuntamos al centro aproximado del cuerpo del jugador.
        Vector3 objetivo = jugador.position + Vector3.up;
        Vector3 direccion = objetivo - conoVision.position;

        float distancia = direccion.magnitude;

        if (distancia > distanciaVision)
            return;

        float angulo = Vector3.Angle(conoVision.forward, direccion);

        // Solo continúa si el jugador está dentro de los 60 grados del cono.
        if (angulo > anguloVision)
            return;

        // Empezamos el Raycast un poco por delante del centinela para no
        // detectar su propio cuerpo.
        Vector3 direccionNormalizada = direccion.normalized;
        float avanceInicial = 0.8f;
        Vector3 origen = conoVision.position + direccionNormalizada * avanceInicial;
        float distanciaRayo = distancia - avanceInicial;

        if (distanciaRayo <= 0f)
            return;

        RaycastHit impacto;

        // El Raycast comprueba qué objeto está entre el centinela y el jugador.
        if (Physics.Raycast(origen, direccionNormalizada, out impacto, distanciaRayo))
        {
            bool impactoAlJugador =
                impacto.transform == jugador ||
                impacto.transform.IsChildOf(jugador);

            // Si la primera cosa que toca el rayo es el jugador, no hay una
            // pared bloqueando la visión.
            if (impactoAlJugador)
            {
                vidaJugador.RecibirDaño(dañoPorSegundo * Time.deltaTime);
            }
        }
    }

    void CrearConoVisual()
    {
        if (conoVision == null)
            return;

        // El cono se crea como hijo del punto que gira, así acompaña su rotación.
        conoVisual = new GameObject("ConoVisual");
        conoVisual.transform.SetParent(conoVision, false);
        conoVisual.transform.localPosition = new Vector3(0f, -alturaConoVisual, 0f);
        conoVisual.transform.localRotation = Quaternion.identity;

        MeshFilter filtro = conoVisual.AddComponent<MeshFilter>();
        MeshRenderer renderizador = conoVisual.AddComponent<MeshRenderer>();

        Mesh malla = new Mesh();
        malla.name = "MallaConoVision";

        int segmentos = 40;
        Vector3[] vertices = new Vector3[segmentos + 2];
        int[] triangulos = new int[segmentos * 3];

        // Centro del abanico.
        vertices[0] = Vector3.zero;

        // Dibujamos el arco desde -30 hasta +30 grados.
        for (int i = 0; i <= segmentos; i++)
        {
            float angulo = Mathf.Lerp(-anguloVision, anguloVision, (float)i / segmentos);
            float radianes = angulo * Mathf.Deg2Rad;

            float x = Mathf.Sin(radianes) * distanciaVision;
            float z = Mathf.Cos(radianes) * distanciaVision;

            vertices[i + 1] = new Vector3(x, 0f, z);
        }

        // Unimos el centro con cada par de puntos del arco.
        for (int i = 0; i < segmentos; i++)
        {
            int indice = i * 3;
            triangulos[indice] = 0;
            triangulos[indice + 1] = i + 1;
            triangulos[indice + 2] = i + 2;
        }

        malla.vertices = vertices;
        malla.triangles = triangulos;
        malla.RecalculateNormals();
        filtro.mesh = malla;

        // Material transparente para que se vea el suelo a través del cono.
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");

        if (shader == null)
            shader = Shader.Find("Unlit/Color");

        Material material = new Material(shader);
        Color colorCono = new Color(1f, 0.1f, 0.1f, 0.22f);

        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", colorCono);
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", colorCono);

        material.SetInt("_Surface", 1);
        material.SetInt("_Blend", 0);
        material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        material.SetInt("_ZWrite", 0);
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.renderQueue = 3000;

        renderizador.material = material;
        renderizador.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderizador.receiveShadows = false;
    }

    void OnDestroy()
    {
        if (conoVisual != null)
        {
            MeshFilter filtro = conoVisual.GetComponent<MeshFilter>();
            MeshRenderer renderizador = conoVisual.GetComponent<MeshRenderer>();

            if (filtro != null && filtro.mesh != null)
                Destroy(filtro.mesh);

            if (renderizador != null && renderizador.material != null)
                Destroy(renderizador.material);
        }
    }
}
