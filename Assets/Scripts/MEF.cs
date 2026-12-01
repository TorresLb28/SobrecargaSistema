using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Máquina de Estados Finitos (MEF) que coordina los comportamientos del enemigo.
/// Administra los estados de Patrullaje, Persecución y Huida, integrando la visión cilíndrica (Detección),
/// la evasión por Raycast (Rayos) y la conducta colectiva (Personaje / Flocking).
/// Autor: Edgar Torres Nuñez
/// Fecha: 02-11-26
/// Versión: 1.0.0.5
/// Modificación: 02-11-26
/// </summary>
public enum EstadosMEF { Patrullar, Perseguir, Huir }
public class MEF : MonoBehaviour
{
    public Transform objetivo; //!< Referencia al Transform del jugador objetivo
    public Transform[] waypoints; //!< Arreglo de puntos de control que conforman la ruta de patrullaje

    public float velocidad = 5f; //!< Velocidad base de desplazamiento cinemático
    public float factorPatrulla = 0.6f; //!< Multiplicador de velocidad aplicable durante el estado Patrullar
    public float distanciaLlegada = 1.5f; //!< Tolerancia o distancia mínima para considerar alcanzado un waypoint
    public float velocidadEscaneo = 40f; //!< Velocidad angular de rotación en ausencia de waypoints asignados
    public float tiempoOlvido = 2.5f; //!< Temporizador de tolerancia sin línea de vista antes de retornar a patrullar
    public float distanciaSeguro = 12f; //!< Distancia mínima con respecto al jugador para dar por terminada la huida
    public float limiteMapa = 14f; //!< Límite físico en XZ para evitar la salida del escenario

    public Color colorAlerta = Color.red; //!< Color aplicado a los materiales al entrar en estado Perseguir
    public Color colorHuida = Color.cyan; //!< Color aplicado a los materiales al entrar en estado Huir

    private EstadosMEF estado; //!< Estado actual en ejecución dentro de la máquina finita
    private Deteccion vision; //!< Componente del sensor de visión por proyección cilíndrica
    private Rayos sensorRayos; //!< Componente del sensor de evasión de muros por Raycast
    private Personaje flock; //!< Componente calculador de fuerzas colectivas de Flocking

    private int indice = 0; //!< Índice del waypoint actual seleccionado como destino
    private float tiempoSinVer = 0f; //!< Acumulador de tiempo transcurrido desde la última pérdida de vista del jugador
    private Renderer[] visuales; //!< Renderizadores detectados en el modelo 3D para la gestión de color
    private Color[] coloresNormales; //!< Colores originales capturados de los materiales base

    /// <summary>
    /// Propiedad pública de solo lectura para consultar el estado activo de la MEF.
    /// </summary>
    public EstadosMEF Estado { get { return estado; } }

    /// <summary>
    /// Inicialización de componentes, captura de colores originales y arranque en estado Patrullar.
    /// </summary>
    void Start()
    {
        vision = GetComponent<Deteccion>();
        sensorRayos = GetComponent<Rayos>();
        flock = GetComponent<Personaje>();

        // Asignación de la referencia del jugador a los componentes sensores
        if (objetivo != null)
        {
            vision.jugador = objetivo;
            sensorRayos.jugador = objetivo;
        }

        // Resguardo de los colores base de cada Renderer en la jerarquía del modelo
        visuales = GetComponentsInChildren<Renderer>();
        coloresNormales = new Color[visuales.Length];
        for (int i = 0; i < visuales.Length; i++)
        {
            coloresNormales[i] = visuales[i].material.color;
        }

        CambiarEstado(EstadosMEF.Patrullar);
    }

    /// <summary>
    /// Evaluación continua frame a frame de transiciones globales y comportamientos según el estado activo.
    /// </summary>
    void Update()
    {
        if (objetivo == null) return;

        // Transición global: Si el jugador activa el PowerUp (Glitch), se fuerza el estado Huir
        if (EstadoJuego.jugadorPoderoso && estado != EstadosMEF.Huir)
        {
            CambiarEstado(EstadosMEF.Huir);
            return;
        }

        switch (estado)
        {
            case EstadosMEF.Patrullar:
                Patrullar();
                // Transición a Perseguir al detectar al jugador mediante visión cilíndrica
                if (vision != null && vision.detectado)
                {
                    CambiarEstado(EstadosMEF.Perseguir);
                }
                break;

            case EstadosMEF.Perseguir:
                MoverHacia(objetivo.position, velocidad);

                float distJugador = Vector3.Distance(transform.position, objetivo.position);

                // Mantiene el objetivo si la visión cilíndrica lo confirma o si permanece dentro de la distancia de detección
                if ((vision != null && vision.detectado) || distJugador <= (vision != null ? vision.distDeteccion : 10f))
                {
                    tiempoSinVer = 0f;
                }
                else
                {
                    tiempoSinVer += Time.deltaTime;
                }

                // Abandona la persecución y retorna a Patrullar si se sobrepasa el tiempo límite de tolerancia
                if (tiempoSinVer >= tiempoOlvido)
                {
                    CambiarEstado(EstadosMEF.Patrullar);
                }
                break;

            case EstadosMEF.Huir:
                // Dirección opuesta al jugador para el cálculo de huida
                Vector3 dirHuida = transform.position + (transform.position - objetivo.position);
                MoverHacia(dirHuida, velocidad);

                // Finaliza la huida al terminar el PowerUp y estar a una distancia segura
                if (!EstadoJuego.jugadorPoderoso && Vector3.Distance(transform.position, objetivo.position) >= distanciaSeguro)
                {
                    CambiarEstado(EstadosMEF.Patrullar);
                }
                break;
        }
    }

    /// <summary>
    /// Cambia el estado actual, reinicia temporizadores, reasigna waypoints y actualiza la apariencia visual.
    /// </summary>
    /// <param name="nuevo">Nuevo estado a aplicar</param>
    void CambiarEstado(EstadosMEF nuevo)
    {
        estado = nuevo;
        tiempoSinVer = 0f;

        // Reasigna el punto de ruta más cercano al retornar a patrullaje
        if (nuevo == EstadosMEF.Patrullar)
        {
            indice = WaypointMasCercano();
        }

        // Actualización cromática de los materiales según el nuevo estado
        for (int i = 0; i < visuales.Length; i++)
        {
            if (!visuales[i].enabled) continue;

            if (nuevo == EstadosMEF.Perseguir)
                visuales[i].material.color = colorAlerta;
            else if (nuevo == EstadosMEF.Huir)
                visuales[i].material.color = colorHuida;
            else
                visuales[i].material.color = coloresNormales[i];
        }
    }

    /// <summary>
    /// Orquesta el avance entre waypoints o ejecuta un giro de exploración si no existen puntos asignados.
    /// </summary>
    void Patrullar()
    {
        if (waypoints == null || waypoints.Length == 0)
        {
            transform.Rotate(new Vector3(0, velocidadEscaneo * Time.deltaTime, 0));
            return;
        }

        Vector3 destino = waypoints[indice].position;
        destino.y = transform.position.y;

        // Evaluación de distancia de llegada al waypoint actual
        if ((destino - transform.position).sqrMagnitude <= distanciaLlegada * distanciaLlegada)
        {
            indice = (indice + 1) % waypoints.Length;
            return;
        }

        float velPatrulla = velocidad * factorPatrulla;
        MoverHacia(destino, velPatrulla);
    }

    /// <summary>
    /// Integra la dirección deseada, el Flocking (con cancelación a corta distancia) y la evasión por Raycast.
    /// </summary>
    /// <param name="meta">Punto tridimensional de destino deseado</param>
    /// <param name="vel">Velocidad de avance a aplicar</param>
    void MoverHacia(Vector3 meta, float vel)
    {
        // 1. Vector de dirección hacia la meta proyectado sobre el plano horizontal
        Vector3 dirMeta = (meta - transform.position);
        dirMeta.y = 0;
        float distMeta = dirMeta.magnitude;

        if (distMeta > 0.1f) dirMeta.Normalize();

        // 2. Fuerza de Flocking: Se desactiva si está persiguiendo a menos de 3m para evitar giros en 8
        Vector3 fuerzaFlock = Vector3.zero;
        if (flock != null && (estado != EstadosMEF.Perseguir || distMeta > 3.0f))
        {
            fuerzaFlock = flock.ObtenerFuerzaFlock();
        }

        // 3. Dirección intencional uniendo la Meta y el Flocking
        Vector3 direccionDeseada = (dirMeta + fuerzaFlock).normalized;
        Vector3 puntoIntencional = transform.position + (direccionDeseada * 2.5f);

        // 4. Evasión de muros por Raycast aplicada al final sobre la trayectoria deseada
        Vector3 destinoEvitado = sensorRayos != null ? sensorRayos.ObtenerPuntoEvitado(puntoIntencional) : puntoIntencional;
        Vector3 direccionFinal = (destinoEvitado - transform.position).normalized;
        direccionFinal.y = 0;

        // 5. Aplicación del giro cinemático y desplazamiento frontal
        if (direccionFinal != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direccionFinal), Time.deltaTime * 8f);
            transform.Translate(Vector3.forward * vel * Time.deltaTime);
        }

        // 6. Restricción de seguridad dentro de los límites del mapa
        Vector3 posClampeada = transform.position;
        posClampeada.x = Mathf.Clamp(posClampeada.x, -limiteMapa, limiteMapa);
        posClampeada.z = Mathf.Clamp(posClampeada.z, -limiteMapa, limiteMapa);
        transform.position = posClampeada;
    }

    /// <summary>
    /// Busca y calcula el índice del waypoint más próximo a la posición actual del agente.
    /// </summary>
    /// <returns>Índice entero dentro del arreglo de waypoints</returns>
    int WaypointMasCercano()
    {
        int mejor = 0;
        float menor = float.MaxValue;
        if (waypoints == null || waypoints.Length == 0) return 0;

        for (int i = 0; i < waypoints.Length; i++)
        {
            float d = (waypoints[i].position - transform.position).sqrMagnitude;
            if (d < menor)
            {
                menor = d;
                mejor = i;
            }
        }
        return mejor;
    }
}