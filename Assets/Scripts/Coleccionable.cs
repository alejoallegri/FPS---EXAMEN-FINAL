
using UnityEngine;

public class Coleccionable : MonoBehaviour
{
    public enum TipoColeccionable
    {
        Archivo,
        Municion,
        Botiquin
    }

    public TipoColeccionable tipo;
    public int cantidad = 25;

    private bool recogido = false;

    void OnTriggerEnter(Collider otro)
    {
        if (recogido || !otro.CompareTag("Player"))
            return;

        bool aplicado = false;

        switch (tipo)
        {
            case TipoColeccionable.Archivo:
                GestorJuego gestor = FindFirstObjectByType<GestorJuego>();

                if (gestor != null && gestor.archivosRecogidos < 4)
                {
                    gestor.RecogerArchivo();
                    aplicado = true;
                }
                break;

            case TipoColeccionable.Municion:
                ControlArma arma = FindFirstObjectByType<ControlArma>();

                if (arma != null)
                {
                    arma.AgregarMunicion(cantidad);
                    aplicado = true;
                }
                break;

            case TipoColeccionable.Botiquin:
                SistemaVida vida = otro.GetComponent<SistemaVida>();

                if (vida != null && vida.vidaActual < vida.vidaMaxima)
                {
                    vida.RecibirCuracion(cantidad);
                    aplicado = true;
                }
                break;
        }

        if (aplicado)
            Destroy(gameObject);
    }
}
