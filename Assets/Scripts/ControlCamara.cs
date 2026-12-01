using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Esta clase se encarga de controlar la rotación de la cámara para que siempre apunte hacia un objetivo específico
/// Autor: Edgar Torres Nuñez
/// Fecha: 05-09-26
/// Versión: 1.0.0.1
/// Modificación: 05-09-26
/// </summary>
public class ControlCamara : MonoBehaviour
{
    public Transform objetivo; //!< Aquí guardamos la referencia del objeto al que la cámara debe mirar

    /// <summary>
    /// Método de inicialización que se llama antes de la actualización del primer frame
    /// </summary>
    void Start()
    {

    }

    /// <summary>
    /// Método que se ejecuta una vez por cada frame
    /// Actualiza constantemente la rotación para mantener la vista en el objetivo
    /// </summary>
    void Update()
    {
        // Apuntamos el eje frontal de la cámara directamente hacia la posición del objetivo
        this.transform.LookAt(objetivo);
    }
}