using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Módulo de Inteligencia Colectiva (Flocking / Boids).
/// Calcula y combina las tres fuerzas vectoriales clásicas (Cohesión, Separación y Alineación) 
/// con repulsión anti-empalme calibrada para patrullaje acoplado en parejas y compatibilidad con Unity 6.
/// Autor: Edgar Torres Nuñez
/// Fecha: 02-11-26
/// Versión: 1.0.0.7
/// Modificación: 02-11-26
/// </summary>
public class Personaje : MonoBehaviour
{
    public Vector3 posicion; //!< Almacena la posición tridimensional actual del agente en el espacio
    public Vector3 direccion; //!< Vector de orientación o dirección frontal activa del agente
    public Vector3 combinado; //!< Vector resultante final de la fuerza colectiva ponderada

    private float maxCombinado = 2.0f; //!< Magnitud máxima de fuerza combinada para no eclipsar la meta de la MEF

    public float factorCohesion = 0.6f; //!< Coeficiente de atracción magnética para marchar cerca del compañero
    public float factorSeparacion = 2.5f; //!< Coeficiente de repulsión personal dominante para evitar traslapes
    public float factorAlineacion = 0.5f; //!< Coeficiente de orientación de rumbo paralelo

    public float rangoCohesion = 8f; //!< Radio máximo de detección para buscar vecinos y calcular el centro de masa
    public float rangoSeparacion = 2.5f; //!< Radio personal límite para activar la fuerza de repulsión física
    public float rangoAlineacion = 4f; //!< Radio acotado para alinear orientación únicamente con la pareja del escuadrón

    private Personaje[] agentes; //!< Colección global de agentes con componente Personaje presentes en la escena

    /// <summary>
    /// Inicialización de referencias al cargar el componente en escena.
    /// </summary>
    void Start()
    {
        BuscarAgentes();
    }

    /// <summary>
    /// Actualización ejecutada por cada fotograma.
    /// Queda pasivo para delegar la ejecución a la MEF.
    /// </summary>
    void Update()
    {

    }

    /// <summary>
    /// Escanea y actualiza la lista de agentes en escena garantizando compatibilidad entre Unity 6 y versiones anteriores.
    /// </summary>
    private void BuscarAgentes()
    {
#if UNITY_6000_0_OR_NEWER
        agentes = Object.FindObjectsByType<Personaje>(FindObjectsSortMode.None);
#else
        agentes = FindObjectsOfType<Personaje>();
#endif
    }

    /// <summary>
    /// Calcula, pondera y acota la suma vectorial de las tres fuerzas colectivas (Cohesión, Separación y Alineación).
    /// </summary>
    /// <returns>Vector tridimensional de fuerza de bandada acotado sobre el plano horizontal XZ</returns>
    public Vector3 ObtenerFuerzaFlock()
    {
        // 1. Actualizamos la posición actual y refrescamos la lista de agentes en escena
        posicion = transform.position;
        BuscarAgentes();

        // 2. Calculamos individualmente los tres componentes vectoriales de la bandada
        Vector3 vCohesion = Cohesion();
        Vector3 vSeparacion = Separacion();
        Vector3 vAlineacion = Alineacion();

        // 3. Realizamos la suma vectorial ponderada por los factores del Inspector
        combinado = (factorCohesion * vCohesion) + (factorSeparacion * vSeparacion) + (factorAlineacion * vAlineacion);
        combinado.y = 0; // Anulamos componentes en el eje vertical Y

        // 4. Clampeamos/Limitamos la fuerza vectorial máxima para no desorientar el rumbo de la MEF
        return Vector3.ClampMagnitude(combinado, maxCombinado);
    }

    /// <summary>
    /// Fuerza de Atracción hacia el punto medio o promedio del grupo de vecinos cercanos.
    /// </summary>
    /// <returns>Vector unitario apuntando hacia la posición promedio de la pareja</returns>
    private Vector3 Cohesion()
    {
        Vector3 posProm = Vector3.zero;
        List<Personaje> vecinos = ObtieneVecinos(rangoCohesion);
        if (vecinos.Count == 0) return Vector3.zero;

        // Sumamos las posiciones de todos los agentes vecinos detectados
        foreach (Personaje v in vecinos)
        {
            posProm += v.transform.position;
        }

        // Calculamos la posición promedio (centro de masa)
        posProm /= vecinos.Count;
        return (posProm - transform.position).normalized;
    }

    /// <summary>
    /// Fuerza de Repulsión personal que evita colisiones y fusiones entre modelos 3D mediante distancia inversa.
    /// </summary>
    /// <returns>Vector acumulado de empuje anti-empalme</returns>
    private Vector3 Separacion()
    {
        Vector3 vSep = Vector3.zero;
        List<Personaje> vecinos = ObtieneVecinos(rangoSeparacion);
        if (vecinos.Count == 0) return Vector3.zero;

        foreach (Personaje v in vecinos)
        {
            // Vector de dirección opuesta desde el vecino hacia el agente actual
            Vector3 diff = transform.position - v.transform.position;
            float dist = diff.magnitude;

            if (dist > 0)
            {
                // Multiplicador dinámico: la repulsión aumenta exponencialmente si la distancia disminuye
                float fuerzaRepulsion = Mathf.Clamp(1.5f / dist, 1.0f, 4.0f);
                vSep += diff.normalized * fuerzaRepulsion;
            }
        }
        return vSep;
    }

    /// <summary>
    /// Fuerza de Ajuste de Rumbo para hacer que los agentes caminen mirando en la misma dirección.
    /// </summary>
    /// <returns>Vector unitario con el rumbo promedio de los vecinos</returns>
    private Vector3 Alineacion()
    {
        Vector3 vAli = Vector3.zero;
        List<Personaje> vecinos = ObtieneVecinos(rangoAlineacion);
        if (vecinos.Count == 0) return Vector3.zero;

        // Acumulamos la orientación frontal (forward) de cada vecino en rango
        foreach (Personaje v in vecinos)
        {
            vAli += v.transform.forward;
        }
        return vAli.normalized;
    }

    /// <summary>
    /// Explora y filtra la lista global de agentes identificando aquellos dentro de un radio específico.
    /// </summary>
    /// <param name="rango">Radio escalar de exploración</param>
    /// <returns>Lista de referencias a componentes Personaje dentro del rango</returns>
    private List<Personaje> ObtieneVecinos(float rango)
    {
        List<Personaje> vecinos = new List<Personaje>();
        if (agentes == null) return vecinos;

        foreach (Personaje a in agentes)
        {
            // Omitimos referencias nulas o al mismo agente
            if (a == null || a == this) continue;

            // Verificamos la distancia tridimensional entre agentes
            float d = Vector3.Distance(transform.position, a.transform.position);
            if (d <= rango)
            {
                vecinos.Add(a);
            }
        }
        return vecinos;
    }
}