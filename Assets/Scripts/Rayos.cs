using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Módulo sensor de evasión de obstáculos dinámico mediante proyección de Raycast.
/// Evalúa la trayectoria intencional enviada por la MEF y calcula un vector de desvío 
/// basado en la normal de la superficie detectada para evitar colisiones contra muros del laberinto.
/// Autor: Edgar Torres Nuñez
/// Fecha: 02-11-26
/// Versión: 1.0.0.3
/// Modificación: 02-11-26
/// </summary>
public class Rayos : MonoBehaviour
{
    #region Variables Públicas
    [Header("Configuración del Sensor")]
    public float distanciaDeteccion = 6f; //!< Alcance longitudinal máximo del rayo para explorar paredes u obstáculos
    public Transform jugador; //!< Referencia al Transform del jugador objetivo para omitir evasiones contra él
    #endregion

    #region Variables Privadas
    private RaycastHit hit; //!< Estructura de datos que almacena la información del impacto del Raycast
    private Vector3 puntoI; //!< Coordenada tridimensional exacta del punto de intersección con el obstáculo
    private Vector3 normal; //!< Vector normal perpendicular a la superficie impactada
    #endregion

    #region Métodos de Unity
    /// <summary>
    /// Inicialización de variables y referencias al cargar el script.
    /// </summary>
    void Start()
    {

    }

    /// <summary>
    /// Actualización ejecutada frame a frame.
    /// Se mantiene pasivo para delegar la sincronización cinemática exclusivamente a la MEF.
    /// </summary>
    void Update()
    {

    }
    #endregion

    #region Lógica de Evasión
    /// <summary>
    /// Proyecta un rayo en la dirección intencional del movimiento y devuelve una coordenada corregida
    /// bordeando el obstáculo mediante su vector normal en caso de detectar colisión.
    /// </summary>
    /// <param name="destinoDeseado">Posición intencional a la que el agente intenta desplazarse</param>
    /// <returns>Coordenada tridimensional corregida o la meta original si el trayecto está libre</returns>
    public Vector3 ObtenerPuntoEvitado(Vector3 destinoDeseado)
    {
        // 1. Calculamos el vector de dirección horizontal hacia el objetivo descartando el eje Y
        Vector3 direccion = destinoDeseado - transform.position;
        direccion.y = 0;

        // Si la magnitud de la dirección es nula o insignificante, retornamos la meta intencional
        if (direccion == Vector3.zero) return destinoDeseado;

        // 2. Proyectamos el origen del rayo ligeramente al frente del modelo para evitar colisionar con su propio Collider
        Vector3 origen = transform.position + transform.forward * 0.8f;

        // 3. Trazamos el Raycast omitiendo los volumenes de tipo Trigger en la escena
        if (Physics.Raycast(origen, direccion.normalized, out hit, distanciaDeteccion, ~0, QueryTriggerInteraction.Ignore))
        {
            // Filtro de seguridad: Ignoramos la evasión si el objeto detectado es el Jugador o un agente Enemigo
            if (hit.collider.CompareTag("Player") || hit.collider.CompareTag("Enemy"))
            {
                return destinoDeseado;
            }

            // 4. Capturamos los datos geométricos del impacto
            puntoI = hit.point;
            normal = hit.normal;
            normal.y = 0; // Bloqueamos la inclinación vertical en la normal para mantener movimiento sobre el plano horizontal XZ

            // 5. Calculamos la distancia escalar hacia el punto de contacto
            float dist = Vector3.Distance(transform.position, puntoI);

            // 6. Escalamos dinámicamente la fuerza de desvío y la limitamos entre 1.0 y 2.5 para evitar giros bruscos
            float escala = Mathf.Clamp(distanciaDeteccion / Mathf.Max(dist, 0.5f), 1f, 2.5f);

            // 7. Proyectamos el objetivo corregido sobre la dirección de la normal de la superficie
            Vector3 objetivoCorregido = puntoI + (normal * escala);
            objetivoCorregido.y = transform.position.y; // Sincronizamos la elevación con la del agente

            // 8. Dibujamos los rayos de inspección en la pestaña Scene para depuración (Rojo: Dirección intencional, Verde: Vector normal desviado)
            Debug.DrawRay(origen, direccion.normalized * distanciaDeteccion, Color.red);
            Debug.DrawRay(puntoI, normal * escala, Color.green);

            return objetivoCorregido;
        }

        // Si el rayo no impacta ningún obstáculo, se mantiene la trayectoria sin desvíos
        return destinoDeseado;
    }
    #endregion
}