
using UnityEngine;

public class GeneradorDrops : MonoBehaviour
{
    public GameObject plantillaBotiquin;
    public GameObject plantillaMunicion;

    public void GenerarDrop(Vector3 posicion)
    {
        // Tres resultados equiprobables.
        int resultado = Random.Range(0, 3);

        // 0 = nada.
        // 1 = botiquin.
        // 2 = municion.

        if (resultado == 1)
        {
            CrearDrop(plantillaBotiquin, posicion);
        }
        else if (resultado == 2)
        {
            CrearDrop(plantillaMunicion, posicion);
        }
    }

    void CrearDrop(GameObject plantilla, Vector3 posicion)
    {
        if (plantilla == null)
            return;

        GameObject nuevoObjeto = Instantiate(
            plantilla,
            posicion + Vector3.up * 0.5f,
            plantilla.transform.rotation
        );

        nuevoObjeto.SetActive(true);
    }
}
