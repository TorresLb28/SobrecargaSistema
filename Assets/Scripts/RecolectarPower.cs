using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Esta clase gestiona la recolección de power-ups (glitches) por parte del jugador.
/// Activa un estado de sobrecarga temporal, aumenta progresivamente la dificultad de los enemigos y evalúa la condición de victoria.
/// Autor: Edgar Torres Nuñez
/// Fecha: 30-11-26
/// Versión: 1.0.0.1
/// Modificación: 30-11-26
/// </summary>
public class RecolectarPower : MonoBehaviour
{
    public float duracionPoder = 5f; //!< Tiempo en segundos que dura el efecto del power-up
    public float incrementoVelocidad = 1f; //!< Velocidad extra para los enemigos al recolectar un glitch
    public float incrementoVision = 3f; //!< Rango de visión extra para los enemigos por cada glitch recolectado
    private float tiempoRestantePoder = 0f; //!< Segundos restantes del estado de sobrecarga

    /// <summary>
    /// Reinicia los valores globales del estado del juego y asegura la escala de tiempo normal.
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    void Start()
    {
        EstadoJuego.puntuacion = 0;
        EstadoJuego.juegoTerminado = false;
        EstadoJuego.jugadorPoderoso = false;
        EstadoJuego.glitchesRecolectados = 0;
        tiempoRestantePoder = 0f;
        Time.timeScale = 1f;
    }

    /// <summary>
    /// Detecta la recolección de glitches/PowerUps, actualiza estados y evalúa la victoria.
    /// </summary>
    /// <param name="other">El colisionador del objeto interactuable</param>
    /// <returns>No devuelve valor.</returns>
    void OnTriggerEnter(Collider other)
    {
        if (EstadoJuego.juegoTerminado || other == null || !other.enabled) return;
        if (other.CompareTag("PowerUp"))
        {
            other.enabled = false;
            Destroy(other.gameObject);
            EstadoJuego.glitchesRecolectados++;
            UnityEngine.Debug.Log("Glitches: " + EstadoJuego.glitchesRecolectados + "/" + EstadoJuego.glitchesParaGanar);

            tiempoRestantePoder = duracionPoder;
            if (!EstadoJuego.jugadorPoderoso) StartCoroutine(ActivarSobrecarga());
            SubirDificultad();

            if (EstadoJuego.glitchesRecolectados >= EstadoJuego.glitchesParaGanar)
            {
                UnityEngine.Debug.Log("GANASTE! Sobrecarga completa.");
                EstadoJuego.juegoTerminado = true;
                Time.timeScale = 0f;
            }
        }
    }

    /// <summary>
    /// Incrementa las estadísticas de los enemigos en escena (visión y velocidad).
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    void SubirDificultad()
    {
        // Incrementamos el rango de visión en los componentes Deteccion
        Deteccion[] visiones = FindObjectsByType<Deteccion>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Deteccion v in visiones) v.distDeteccion += incrementoVision;

        // Incrementamos la velocidad base en las MEF
        MEF[] mefs = FindObjectsByType<MEF>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (MEF m in mefs) m.velocidad += incrementoVelocidad;
    }

    /// <summary>
    /// Maneja el estado temporal de sobrecarga donde los enemigos huyen.
    /// </summary>
    /// <returns>Iterador de ejecución de la corrutina.</returns>
    IEnumerator ActivarSobrecarga()
    {
        EstadoJuego.jugadorPoderoso = true;
        while (tiempoRestantePoder > 0f)
        {
            tiempoRestantePoder -= Time.deltaTime;
            yield return null;
        }
        EstadoJuego.jugadorPoderoso = false;
    }
}