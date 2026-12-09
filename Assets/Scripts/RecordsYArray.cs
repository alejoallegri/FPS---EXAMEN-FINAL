
using UnityEngine;

public class RecordsYArray : MonoBehaviour
{
    // Cada fila es un record y cada columna guarda un dato.
    // 0 = puesto, 1 = nombre, 2 = puntos, 3 = tiempo.
    public string[,] records = new string[5, 4];

    // Clave nueva para inicializar los récords actualizados.
    private const string claveInicializado = "RecordsInicializados_v2";

    void Awake()
    {
        CargarRecords();
    }

    public void CargarRecords()
    {
        if (PlayerPrefs.GetInt(claveInicializado, 0) == 0)
        {
            CargarRecordsIniciales();
            GuardarRecords();

            PlayerPrefs.SetInt(claveInicializado, 1);
            PlayerPrefs.Save();
            return;
        }

        for (int i = 0; i < 5; i++)
        {
            records[i, 0] = (i + 1).ToString();
            records[i, 1] = PlayerPrefs.GetString("RecordNombre" + i, "OPERADOR");
            records[i, 2] = PlayerPrefs.GetString("RecordPuntos" + i, "0");
            records[i, 3] = PlayerPrefs.GetString("RecordTiempo" + i, "00:00");
        }
    }

    void CargarRecordsIniciales()
    {
        records[0, 0] = "1";
        records[0, 1] = "THE BOSS";
        records[0, 2] = "6000";
        records[0, 3] = "04:38";

        records[1, 0] = "2";
        records[1, 1] = "SPECTRE";
        records[1, 2] = "5250";
        records[1, 3] = "05:12";

        records[2, 0] = "3";
        records[2, 1] = "BLACKWOLF";
        records[2, 2] = "4622";
        records[2, 3] = "06:05";

        records[3, 0] = "4";
        records[3, 1] = "PHANTOM";
        records[3, 2] = "3841";
        records[3, 3] = "07:21";

        records[4, 0] = "5";
        records[4, 1] = "RAVEN";
        records[4, 2] = "3130";
        records[4, 3] = "08:14";
    }

    public void AgregarRecord(string nombre, int puntos, string tiempo)
    {
        // Solo entra al ranking si supera al quinto puesto.
        int ultimoPuntaje = int.Parse(records[4, 2]);
        int ultimoTiempo = ConvertirTiempoASegundos(records[4, 3]);
        int nuevoTiempo = ConvertirTiempoASegundos(tiempo);

        if (puntos < ultimoPuntaje ||
            (puntos == ultimoPuntaje && nuevoTiempo >= ultimoTiempo))
            return;

        // El resultado nuevo se coloca temporalmente en la última fila.
        records[4, 0] = "5";
        records[4, 1] = nombre;
        records[4, 2] = puntos.ToString();
        records[4, 3] = tiempo;

        // Ordenamos de mayor a menor puntaje.
        // Si hay empate, queda primero quien tardó menos.
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                int puntosActuales = int.Parse(records[j, 2]);
                int puntosSiguientes = int.Parse(records[j + 1, 2]);

                bool intercambiar = puntosSiguientes > puntosActuales;

                if (puntosSiguientes == puntosActuales)
                {
                    int tiempoActual = ConvertirTiempoASegundos(records[j, 3]);
                    int tiempoSiguiente = ConvertirTiempoASegundos(records[j + 1, 3]);

                    if (tiempoSiguiente < tiempoActual)
                        intercambiar = true;
                }

                if (intercambiar)
                    IntercambiarFilas(j, j + 1);
            }
        }

        for (int i = 0; i < 5; i++)
            records[i, 0] = (i + 1).ToString();

        GuardarRecords();
    }

    void IntercambiarFilas(int filaA, int filaB)
    {
        for (int columna = 0; columna < 4; columna++)
        {
            string temporal = records[filaA, columna];
            records[filaA, columna] = records[filaB, columna];
            records[filaB, columna] = temporal;
        }
    }

    int ConvertirTiempoASegundos(string tiempo)
    {
        string[] partes = tiempo.Split(':');

        int minutos = int.Parse(partes[0]);
        int segundos = int.Parse(partes[1]);

        return minutos * 60 + segundos;
    }

    public void GuardarRecords()
    {
        for (int i = 0; i < 5; i++)
        {
            PlayerPrefs.SetString("RecordNombre" + i, records[i, 1]);
            PlayerPrefs.SetString("RecordPuntos" + i, records[i, 2]);
            PlayerPrefs.SetString("RecordTiempo" + i, records[i, 3]);
        }

        PlayerPrefs.Save();
    }
}
