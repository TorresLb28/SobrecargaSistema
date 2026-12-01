using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Clase encargada de discretizar el laberinto físico en una matriz de nodos y ejecutar el algoritmo A* (A-Star).
/// Escanea las colisiones del escenario para detectar muros y calcula rutas óptimas sin obstáculos.
/// Autor: Edgar Torres Nuñez
/// Fecha: 30-11-26
/// Versión: 1.0.0.1
/// Modificación: 30-11-26
/// </summary>
public class Mapa : MonoBehaviour
{
    public float limiteMapa = 14f;      //!< Distancia máxima desde el origen hacia los bordes del laberinto en XZ
    public float tamanoCelda = 1.0f;    //!< Resolución espacial en metros de cada celda de la cuadrícula de navegación
    [SerializeField] private float margenAgente = 0.75f; //!< Semiancho conservador para el volumen girado del Antivirus.
    private Nodo[,] mapaNodos;          //!< Matriz bidimensional que almacena todos los nodos generados del escenario
    private int ancho;                  //!< Cantidad total de celdas a lo largo del eje X
    private int alto;                   //!< Cantidad total de celdas a lo largo del eje Z

    /// <summary>
    /// Método de inicialización temprana que construye la cuadrícula antes del primer frame.
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    void Awake()
    {
        ConstruirGrid();
    }

    /// <summary>
    /// Escanea físicamente los colisionadores del laberinto para clasificar cada nodo como libre (0) u obstáculo (1).
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    public void ConstruirGrid()
    {
        tamanoCelda = Mathf.Max(0.1f, tamanoCelda);
        limiteMapa = Mathf.Max(tamanoCelda, limiteMapa);
        Physics.SyncTransforms();
        ancho = Mathf.RoundToInt((limiteMapa * 2f) / tamanoCelda);
        alto = Mathf.RoundToInt((limiteMapa * 2f) / tamanoCelda);
        mapaNodos = new Nodo[ancho, alto];

        for (int x = 0; x < ancho; x++)
        {
            for (int y = 0; y < alto; y++)
            {
                Vector3 posMundo = GridAMundo(x, y);

                // Evaluamos volúmenes físicos sólidos en la celda ignorando triggers
                Collider[] cols = Physics.OverlapBox(
                    posMundo + Vector3.up * 0.5f,
                    new Vector3(margenAgente, 0.42f, margenAgente),
                    Quaternion.identity,
                    ~0,
                    QueryTriggerInteraction.Ignore
                );

                int tipo = 0;
                foreach (Collider c in cols)
                {
                    // Ignoramos al jugador, enemigos y al suelo base para marcar únicamente muros sólidos
                    if (!c.CompareTag("Player") && !c.CompareTag("Enemy") && c.gameObject.name != "Piso")
                    {
                        tipo = 1;
                        break;
                    }
                }

                mapaNodos[x, y] = new Nodo(x, y, tipo, posMundo);
            }
        }
    }

    /// <summary>
    /// Convierte índices enteros de la matriz (X, Y) en coordenadas tridimensionales del mundo en Unity.
    /// </summary>
    /// <param name="x">Índice X en la cuadrícula</param>
    /// <param name="y">Índice Y en la cuadrícula</param>
    /// <returns>Vector3 centrado en la celda correspondiente sobre el plano XZ</returns>
    public Vector3 GridAMundo(int x, int y)
    {
        float wx = -limiteMapa + (x + 0.5f) * tamanoCelda;
        float wz = -limiteMapa + (y + 0.5f) * tamanoCelda;
        return new Vector3(wx, 0f, wz);
    }

    /// <summary>
    /// Convierte una posición tridimensional del mundo en el nodo más cercano dentro de la cuadrícula.
    /// </summary>
    /// <param name="posMundo">Coordenada espacial en la escena</param>
    /// <returns>Referencia al objeto Nodo correspondiente a esa posición</returns>
    public Nodo MundoANodo(Vector3 posMundo)
    {
        int x = Mathf.Clamp(Mathf.FloorToInt((posMundo.x + limiteMapa) / tamanoCelda), 0, ancho - 1);
        int y = Mathf.Clamp(Mathf.FloorToInt((posMundo.z + limiteMapa) / tamanoCelda), 0, alto - 1);
        return mapaNodos[x, y];
    }

    /// <summary>
    /// Ejecuta la búsqueda de caminos A* entre una posición inicial y un destino en el mundo.
    /// </summary>
    /// <param name="inicioMundo">Coordenada inicial del agente que solicita la ruta</param>
    /// <param name="destinoMundo">Coordenada objetivo hacia donde se desea trazar el camino</param>
    /// <returns>Lista ordenada de puntos Vector3 desde el origen hasta el destino</returns>
    public List<Vector3> CalcularRutaAStar(Vector3 inicioMundo, Vector3 destinoMundo)
    {
        List<Vector3> rutaFinal = new List<Vector3>();
        if (mapaNodos == null) ConstruirGrid();

        // Limpiamos los costos y referencias previas de todos los nodos antes de iniciar una nueva búsqueda
        for (int x = 0; x < ancho; x++)
        {
            for (int y = 0; y < alto; y++)
            {
                mapaNodos[x, y].Anterior = null;
                mapaNodos[x, y].Distancia = 0;
                mapaNodos[x, y].Puntaje = 0;
                if (mapaNodos[x, y].Tipo == 2) mapaNodos[x, y].Tipo = 0;
            }
        }

        Nodo nodoInicio = ObtenerNodoTransitableCercano(MundoANodo(inicioMundo));
        Nodo objetivo = ObtenerNodoTransitableCercano(MundoANodo(destinoMundo));

        if (nodoInicio == null || objetivo == null) return rutaFinal;

        // Precalculamos la distancia heurística Manhattan de cada nodo hacia el objetivo
        for (int x = 0; x < ancho; x++)
        {
            for (int y = 0; y < alto; y++)
            {
                mapaNodos[x, y].CalcularHeuristica(objetivo);
            }
        }

        List<Nodo> abierta = new List<Nodo>();
        List<Nodo> cerrada = new List<Nodo>();

        nodoInicio.CalculaCosto();
        abierta.Add(nodoInicio);

        Nodo actual = null;
        int iteracionesMax = ancho * alto;
        int iter = 0;

        // Ciclo principal de exploración de nodos con menor puntaje F
        while (abierta.Count > 0 && iter < iteracionesMax)
        {
            iter++;
            abierta.Sort();
            actual = abierta[0];

            // Si alcanzamos las coordenadas del objetivo, reconstruimos la trayectoria inversa
            if (actual.X == objetivo.X && actual.Y == objetivo.Y)
            {
                Nodo trabajo = actual;
                while (trabajo.Anterior != null)
                {
                    trabajo.Tipo = 2;
                    rutaFinal.Add(trabajo.posicionMundo);
                    trabajo = trabajo.Anterior;
                }
                rutaFinal.Reverse();
                return rutaFinal;
            }

            abierta.RemoveAt(0);
            cerrada.Add(actual);

            // Evaluamos los 4 vecinos ortogonales (Norte, Sur, Este, Oeste) para evitar atajos diagonales sobre esquinas
            int[] dx = { 1, -1, 0, 0 };
            int[] dy = { 0, 0, 1, -1 };

            for (int i = 0; i < 4; i++)
            {
                int nx = actual.X + dx[i];
                int ny = actual.Y + dy[i];

                if (nx < 0 || nx >= ancho || ny < 0 || ny >= alto) continue;

                Nodo vecino = mapaNodos[nx, ny];
                if (!cerrada.Contains(vecino) && vecino.Tipo != 1 &&
                    (!abierta.Contains(vecino) || actual.Distancia + 1 < vecino.Distancia))
                {
                    vecino.Anterior = actual;
                    vecino.CalculaCosto();
                    if (!abierta.Contains(vecino)) abierta.Add(vecino);
                }
            }
        }

        return rutaFinal;
    }

    /// <summary>
    /// Busca el nodo transitable más próximo en caso de que la posición consultada caiga dentro de un margen de pared.
    /// </summary>
    /// <param name="origen">Nodo inicial evaluado</param>
    /// <returns>El mismo nodo si es libre, o el vecino transitable más cercano</returns>
    private Nodo ObtenerNodoTransitableCercano(Nodo origen)
    {
        if (origen.Tipo != 1) return origen;

        for (int r = 1; r <= 3; r++)
        {
            for (int dx = -r; dx <= r; dx++)
            {
                for (int dy = -r; dy <= r; dy++)
                {
                    int nx = Mathf.Clamp(origen.X + dx, 0, ancho - 1);
                    int ny = Mathf.Clamp(origen.Y + dy, 0, alto - 1);
                    if (mapaNodos[nx, ny].Tipo != 1) return mapaNodos[nx, ny];
                }
            }
        }
        return null;
    }
}