using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Esta clase se encarga de la detección espacial cilíndrica del jugador mediante proyección vectorial.
/// Autor: Edgar Torres Nuñez
/// Fecha: 02-11-26
/// Versión: 1.0.0.1
/// Modificación: 02-11-26
/// </summary>
public class Deteccion : MonoBehaviour
{
    public Transform jugador; //!< Referencia al Transform del jugador objetivo
    public float distDeteccion = 10f; //!< Alcance longitudinal máximo del volumen de visión
    public float radio = 3.5f; //!< Radio cilíndrico lateral para la amplitud del área de visión
    public bool detectado = false; //!< Bandera que indica si el jugador se encuentra dentro del rango de visión

    private Vector3 v; //!< Vector de orientación frontal escalado a la distancia de detección
    private Vector3 a; //!< Vector desde el enemigo hacia la posición actual del jugador
    private Vector3 p; //!< Vector de proyección de 'a' sobre el eje central 'v'
    private Vector3 b; //!< Vector ortogonal/perpendicular que mide la desviación lateral del jugador

    /// <summary>
    /// Método de inicialización que se llama antes de la actualización del primer frame
    /// </summary>
    void Start()
    {

    }

    /// <summary>
    /// Método que se ejecuta una vez por cada frame
    /// Calcula los vectores de proyección espacial para evaluar si el jugador está dentro del volumen cilíndrico
    /// </summary>
    void Update()
    {
        if (jugador == null) return;

        // Vector de orientación frontal del enemigo escalado al alcance de detección
        v = transform.forward * distDeteccion;

        // Vector directo que apunta desde el enemigo hacia el jugador
        a = jugador.position - transform.position;

        // Proyección matemática del vector 'a' sobre la línea de vista 'v'
        p = Vector3.Project(a, v);

        // Vector de separación perpendicular con respecto al eje de vista central
        b = a - p;

        // Visualización del eje central de detección en la pestaña Scene (amarillo)
        Debug.DrawRay(transform.position, v, Color.yellow);

        // Verificación de las tres condiciones geométricas cilíndricas:
        // 1. Vector3.Dot(v, a) > 0: El jugador está al frente (no a espaldas del enemigo)
        // 2. p.magnitude <= v.magnitude: El jugador no supera la distancia máxima
        // 3. b.magnitude <= radio: El jugador se encuentra dentro del ancho del cilindro
        if (Vector3.Dot(v, a) > 0 && p.magnitude <= v.magnitude && b.magnitude <= radio)
        {
            detectado = true;
        }
        else
        {
            detectado = false;
        }
    }
}