
using UnityEngine;

public class GeneradorDrops : MonoBehaviour
{
    public GameObject plantillaBotiquin;
    public GameObject plantillaMunicion;

    public void GenerarDrop(Vector3 posicion)
    {
        int resultado = Random.Range(0, 4);

        // 0 = nada
        // 1 = botiquin
        // 2 = municion
        // 3 = ambos

        if (resultado == 1 || resultado == 3)
        {
            CrearDrop(plantillaBotiquin, posicion);
        }

        if (resultado == 2 || resultado == 3)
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
