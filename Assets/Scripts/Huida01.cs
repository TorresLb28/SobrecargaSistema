using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Esta clase implementa un algoritmo de inteligencia artificial básico para huida
/// El objeto que tenga este script se moverá en dirección opuesta a su objetivo
/// Autor: Edgar Torres Nuñez
/// Fecha: 05-09-26
/// Versión: 1.0.0.8
/// Modificación: 08-09-26
/// </summary>
public class Huida01 : MonoBehaviour
{
    public float velocidad = 5;   //!< Define la velocidad de movimiento al huir
    public Transform objetivo;    //!< Referencia del objeto (jugador/enemigo) del cual se va a escapar
    public float limiteMapa = 10; //!< Distancia máxima desde el origen a la que el enemigo puede alejarse al huir
    private float x = 0;          //!< Guarda la posición calculada en el eje X
    private float y = 0;          //!< Guarda la posición inicial en el eje Y para mantener la altura constante
    private float z = 0;          //!< Guarda la posición calculada en el eje Z
    private Vector3 direccion;    //!< Vector horizontal que apunta en sentido contrario al objetivo
    /// <summary>
    /// Método de inicialización. 
    /// Registra la altura inicial del objeto para que no se entierre ni flote al moverse.
    /// </summary>
    void Start()
    {
        y = transform.position.y;
    }
    /// <summary>
    /// Método que se ejecuta en cada frame
    /// Compara la posición actual con la del objetivo y aleja al objeto en los ejes X y Z
    /// </summary>
    void Update()
    {
        x = transform.position.x;
        z = transform.position.z;
        // Evaluamos la posición del objetivo y nos movemos en la dirección contraria restando o sumando velocidad
        if (objetivo.position.x > x)
            x -= velocidad * Time.deltaTime;
        if (objetivo.position.x < x)
            x += velocidad * Time.deltaTime;
        if (objetivo.position.z > z)
            z -= velocidad * Time.deltaTime;
        if (objetivo.position.z < z)
            z += velocidad * Time.deltaTime;
        // Limitamos las coordenadas para que el enemigo no escape fuera del área jugable
        x = Mathf.Clamp(x, -limiteMapa, limiteMapa);
        z = Mathf.Clamp(z, -limiteMapa, limiteMapa);
        // Aplicamos las nuevas coordenadas para actualizar la posición del objeto en la escena
        transform.position = new Vector3(x, y, z);
        // Orientamos el frente en sentido opuesto al objetivo para que la huida sea coherente con el modelo
        direccion = new Vector3(x - objetivo.position.x, 0, z - objetivo.position.z);
        if (direccion.sqrMagnitude > 0.001f)
            transform.LookAt(transform.position + direccion);
    }
}