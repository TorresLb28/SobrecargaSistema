using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Esta clase implementa la forma más sencilla de persecución, ideal para mundos discretos o sobre un plano plano
/// El objeto se acerca al objetivo modificando sus coordenadas X y Z de forma independiente
/// Autor: Edgar Torres Nuñez
/// Fecha: 05-09-26
/// Versión: 1.0.0.6
/// Modificación: 08-09-26
/// </summary>
public class Persecucion01 : MonoBehaviour
{
    public float velocidad = 5;   //!< Define la velocidad a la que el enemigo persigue al objetivo
    public Transform objetivo;    //!< Referencia del transform del objeto (jugador) que será perseguido
    public float limiteMapa = 10; //!< Distancia máxima desde el origen, evita que el enemigo atraviese los muros
    private float x = 0;          //!< Guarda la coordenada calculada en el eje X
    private float y = 0;          //!< Guarda la coordenada inicial en el eje Y para mantener una altura constante
    private float z = 0;          //!< Guarda la coordenada calculada en el eje Z
    private Vector3 direccion;    //!< Vector horizontal que apunta desde el enemigo hacia el objetivo
    /// <summary>
    /// Método de inicialización.
    /// Registra la altura inicial del objeto para asegurar que el movimiento ocurra únicamente en el plano horizontal
    /// </summary>
    void Start()
    {
        y = transform.position.y;
    }
    /// <summary>
    /// Método que se ejecuta en cada frame
    /// Compara las coordenadas actuales con las del objetivo y realiza los ajustes necesarios para acercarse a él
    /// </summary>
    void Update()
    {
        x = transform.position.x;
        z = transform.position.z;
        // Evaluamos en qué dirección está el objetivo sobre el eje X y nos acercamos
        if (objetivo.position.x > x)
            x += velocidad * Time.deltaTime;
        if (objetivo.position.x < x)
            x -= velocidad * Time.deltaTime;
        // Evaluamos en qué dirección está el objetivo sobre el eje Z y nos acercamos
        if (objetivo.position.z > z)
            z += velocidad * Time.deltaTime;
        if (objetivo.position.z < z)
            z -= velocidad * Time.deltaTime;
        // Limitamos las coordenadas al área jugable ya que el movimiento por posición ignora los colliders
        x = Mathf.Clamp(x, -limiteMapa, limiteMapa);
        z = Mathf.Clamp(z, -limiteMapa, limiteMapa);
        // Actualizamos la posición del objeto aplicando los nuevos valores 
        // (es el equivalente manual a utilizar transform.Translate)
        transform.position = new Vector3(x, y, z);
        // Orientamos el frente hacia el objetivo para que el cono de visión siga siendo válido durante la persecución
        direccion = new Vector3(objetivo.position.x - x, 0, objetivo.position.z - z);
        if (direccion.sqrMagnitude > 0.001f)
            transform.LookAt(transform.position + direccion);
    }
}