
using UnityEngine;

public class SistemaVida : MonoBehaviour
{
    public float vidaMaxima = 100f;
    public float vidaActual;

    public GestorJuego gestorJuego;

    private Animator animador;

    [Header("Efectos de muerte")]
    public GameObject particulasMuerte;

    [Header("Sonido de muerte")]
    public AudioClip sonidoMuerte;

    [Range(0f, 1f)]
    public float volumenMuerte = 1f;

    void Start()
    {
        vidaActual = vidaMaxima;
        animador = GetComponentInChildren<Animator>();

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
            // Generar chispas
            if (particulasMuerte != null)
            {
                GameObject efecto = Instantiate(
                    particulasMuerte,
                    transform.position,
                    Quaternion.identity
                );

                ParticleSystem particulas =
                    efecto.GetComponentInChildren<ParticleSystem>();

                if (particulas != null)
                {
                    particulas.Play();
                }
            }

            // Reproducir sonido de muerte
            if (sonidoMuerte != null)
            {
                AudioSource.PlayClipAtPoint(
                    sonidoMuerte,
                    transform.position,
                    volumenMuerte
                );
            }

            GeneradorDrops generador =
                FindFirstObjectByType<GeneradorDrops>();

            if (generador != null)
            {
                generador.GenerarDrop(transform.position);
            }

            if (animador != null)
            {
                GetComponent<IAEnemigo>().enabled = false;
                GetComponent<AtaqueEnemigo>().enabled = false;
                GetComponent<UnityEngine.AI.NavMeshAgent>().isStopped = true;
                GetComponent<Collider>().enabled = false;

                animador.SetInteger("Estado", 3);
                Invoke(nameof(FinalizarMuerte), 2f);
                return;
            }
        }

        if (gestorJuego != null)
        {
            gestorJuego.ProcesarMuerte(gameObject);
        }
    }

    void FinalizarMuerte()
    {
        if (gestorJuego != null)
        {
            gestorJuego.ProcesarMuerte(gameObject);
        }
    }
}
