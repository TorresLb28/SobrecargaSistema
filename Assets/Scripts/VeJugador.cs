using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Esta clase calcula el cono y rango de visión de un enemigo.
/// Utiliza operaciones vectoriales para determinar si el objetivo se encuentra dentro de la distancia y el ángulo de visión
/// Autor: Edgar Torres Nuñez
/// Fecha: 05-09-26
/// Versión: 1.0.0.3
/// Modificación: 08-09-26
/// </summary>
public class VeJugador : MonoBehaviour
{
    public float velocidad = 5;           //!< Velocidad general del objeto (puede usarse por otros scripts complementarios)
    public Transform objetivo;            //!< Referencia del jugador o elemento que se intenta detectar
    public float rangoVision = 50;        //!< Distancia máxima a la que el enemigo es capaz de detectar al objetivo
    public float rangoFOV = 30;           //!< Ángulo máximo de visión (Field of View) desde el centro hacia los lados
    public bool visto = false;            //!< Bandera pública que indica si el objetivo está actualmente dentro del campo de visión
    public bool mostrarDebug = false;     //!< Habilita los mensajes de consola, se deja apagado para no saturar el rendimiento
    private Vector3 JugadorDesdeIA;       //!< Vector direccional trazado desde la posición del enemigo hacia el jugador
    public float distanciaAJugador = 5;   //!< Almacena la distancia calculada entre el enemigo y el jugador
    private float angulo = 0;             //!< Almacena el ángulo actual entre el frente del enemigo y el jugador
    /// <summary>
    /// Método de inicialización
    /// Se ejecuta antes de la primera actualización del frame
    /// </summary>
    void Start()
    {
    }
    /// <summary>
    /// Método que se ejecuta en cada frame
    /// Realiza los cálculos matemáticos para verificar la distancia y el ángulo hacia el objetivo
    /// </summary>
    void Update()
    {
        // Reiniciamos la bandera de visión en cada frame antes de hacer los cálculos
        visto = false;
        // Si no hay objetivo asignado no tiene sentido continuar con los cálculos
        if (objetivo == null) return;
        // Calculamos la magnitud cuadrada (es más eficiente en rendimiento que usar Vector3.Distance)
        distanciaAJugador = Vector3.SqrMagnitude(transform.position - objetivo.position);
        // Verificamos si el jugador está lo suficientemente cerca (comparamos con el rango de visión al cuadrado)
        if (distanciaAJugador <= (rangoVision * rangoVision))
        {
            // Calculamos el vector direccional que apunta de la IA hacia el personaje
            JugadorDesdeIA = objetivo.position - transform.position;
            // Calculamos el ángulo entre el vector frontal del enemigo y el vector hacia el jugador
            angulo = Vector3.Angle(transform.forward, JugadorDesdeIA);
            // Si el ángulo es menor o igual a nuestro límite de visión periférica, entonces lo estamos viendo
            if (angulo <= rangoFOV)
            {
                visto = true;
            }
        }
        // Bloque de depuración para verificar la lógica en la consola de Unity
        if (mostrarDebug)
        {
            if (visto)
            {
                UnityEngine.Debug.Log("Veo al jugador");
                // Aquí colocamos lo que deseamos que ocurra cuando ve al jugador de forma local (si es necesario)
            }
            else
            {
                UnityEngine.Debug.Log("No lo veo");
            }
        }
    }
}