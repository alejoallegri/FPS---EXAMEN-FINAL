
using UnityEngine;

public class FlotacionRotacion : MonoBehaviour
{
    [Header("Rotacion")]
    public float velocidadRotacion = 90f;

    [Header("Flotacion")]
    public float alturaFlotacion = 0.25f;
    public float velocidadFlotacion = 2f;

    private Vector3 posicionInicial;

    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        // Girar sobre el eje vertical.
        transform.Rotate(
            Vector3.up * velocidadRotacion * Time.deltaTime
        );

        // Subir y bajar suavemente.
        float movimiento = Mathf.Sin(
            Time.time * velocidadFlotacion
        ) * alturaFlotacion;

        transform.position =
            posicionInicial + Vector3.up * movimiento;
    }
}
