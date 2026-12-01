using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Esta clase controla el movimiento y la rotación del jugador mediante las teclas WASD
/// Permite al personaje desplazarse hacia adelante, hacia atrás y girar sobre su propio eje Y
/// Autor: Edgar Torres Nuñez
/// Fecha: 05-09-26
/// Versión: 1.0.0.4
/// Modificación: 08-09-26
/// </summary>
public class MovimientoJugador : MonoBehaviour
{
    public float velocidad = 15;   //!< Define la velocidad de desplazamiento lineal del jugador
    public float velAngular = 60;  //!< Define la velocidad de rotación (giro) del jugador
    public float limiteMapa = 14;  //!< Distancia máxima desde el origen, mantiene al jugador dentro de los muros
    private Vector3 posicion;      //!< Posición temporal usada para aplicar los límites del escenario
    /// <summary>
    /// Método de inicialización
    /// Se ejecuta una vez antes de la primera actualización del frame
    /// </summary>
    void Start()
    {
    }
    /// <summary>
    /// Método que se ejecuta en cada frame
    /// Verifica de manera continua las pulsaciones del teclado para aplicar movimiento y rotación
    /// </summary>
    void Update()
    {
        // Control de rotación sobre el eje Y usando las teclas A y D (izquierda / derecha)
        if (Input.GetKey(KeyCode.A))
        {
            transform.Rotate(new Vector3(0, -velAngular * Time.deltaTime, 0));
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.Rotate(new Vector3(0, velAngular * Time.deltaTime, 0));
        }
        // Control de traslación sobre el eje Z local usando las teclas W y S (adelante / atrás)
        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(new Vector3(0, 0, velocidad * Time.deltaTime));
        }
        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(new Vector3(0, 0, -velocidad * Time.deltaTime));
        }
        // Confinamos al jugador dentro del área delimitada por los muros
        posicion = transform.position;
        posicion.x = Mathf.Clamp(posicion.x, -limiteMapa, limiteMapa);
        posicion.z = Mathf.Clamp(posicion.z, -limiteMapa, limiteMapa);
        transform.position = posicion;
    }
}