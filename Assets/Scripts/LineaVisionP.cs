using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Esta clase implementa un comportamiento de persecución básica en línea recta
/// El objeto orienta su frente directamente hacia el objetivo y avanza hacia él constantemente
/// Autor: Edgar Torres Nuñez
/// Fecha: 05-09-26
/// Versión: 1.0.0.1
/// Modificación: 05-09-26
/// </summary>
public class LineaVisionP : MonoBehaviour
{
    public float velocidad = 5; //!< Define la velocidad de desplazamiento hacia el objetivo
    public Transform objetivo;  //!< Referencia del transform del objetivo al que se va a seguir

    /// <summary>
    /// Método de inicialización.
    /// Se ejecuta antes de la primera actualización del frame.
    /// </summary>
    void Start()
    {

    }

    /// <summary>
    /// Método que se ejecuta en cada frame.
    /// Actualiza la rotación y la posición del objeto para mantener la persecución.
    /// </summary>
    void Update()
    {
        // Orientamos el personaje hacia donde se encuentra el objetivo
        // Nota: Hay que hacer ajustes (bloquear ejes) cuando no trabajemos sobre un plano estrictamente 2D/horizontal
        transform.LookAt(objetivo);

        // Nos movemos hacia el objetivo avanzando constantemente sobre el eje Z local (hacia adelante)
        transform.Translate(Vector3.forward * velocidad * Time.deltaTime);
    }
}