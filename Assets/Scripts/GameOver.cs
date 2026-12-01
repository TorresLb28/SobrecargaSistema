using UnityEngine;
using System.Collections;

/// <summary>
/// Gestiona las vidas del jugador, colisiones con enemigos, invulnerabilidad y el reinicio de la posición de los enemigos al perder una vida.
/// Autor: Edgar Torres Nuñez
/// Fecha: 30-11-26
/// Versión: 1.0.0.1
/// Modificación: 30-11-26
/// </summary>
public class GameOver : MonoBehaviour
{
    public int vidasIniciales = 3; //!< Cantidad de vidas con las que inicia el jugador
    public float tiempoInvulnerable = 2f; //!< Tiempo en segundos de protección tras reaparecer

    private Rigidbody cuerpoJugador; //!< Cuerpo cacheado para limpiar impulso al reaparecer.
    private Rigidbody[] cuerposEnemigos; //!< Cuerpos cinemáticos asociados a las MEF.
    private bool invulnerable = false; //!< Controla si el jugador puede recibir daño
    private MEF[] enemigos; //!< Referencias a todos los enemigos MEF presentes en la escena
    private Vector3[] posicionesIniciales; //!< Posición de arranque de cada enemigo, usada para devolverlos a su sitio
    private Vector3 posicionInicialJugador; //!< Posición de arranque del jugador, usada al perder una vida

    /// <summary>
    /// Configura las vidas globales al iniciar la partida.
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    void Start()
    {
        cuerpoJugador = GetComponent<Rigidbody>();
        invulnerable = false;
        EstadoJuego.vidas = vidasIniciales;
        posicionInicialJugador = transform.position;

        // Guardamos la posición inicial de cada enemigo (MEF) incluyendo los desactivados
        enemigos = FindObjectsByType<MEF>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        posicionesIniciales = new Vector3[enemigos.Length];
        cuerposEnemigos = new Rigidbody[enemigos.Length];
        for (int i = 0; i < enemigos.Length; i++)
        {
            posicionesIniciales[i] = enemigos[i].transform.position;
            cuerposEnemigos[i] = enemigos[i].GetComponent<Rigidbody>();
        }
    }

    /// <summary>
    /// Detecta colisiones con los enemigos para restar vidas o terminar el juego.
    /// </summary>
    /// <param name="other">Colisionador con el que se interactúa</param>
    /// <returns>No devuelve valor.</returns>
    void OnTriggerEnter(Collider other)
    {
        if (EstadoJuego.juegoTerminado || other == null || !other.CompareTag("Enemy")) return;

        // Durante la sobrecarga el enemigo alcanzado regresa a su posición inicial
        ReiniciarEnemigo(other.transform);

        if (EstadoJuego.jugadorPoderoso)
        {
            return;
        }

        if (!invulnerable)
        {
            EstadoJuego.vidas--;
            UnityEngine.Debug.Log("Vidas restantes: " + EstadoJuego.vidas);

            if (EstadoJuego.vidas <= 0)
            {
                UnityEngine.Debug.Log("GAME OVER");
                EstadoJuego.juegoTerminado = true;
                Time.timeScale = 0f;
            }
            else
            {
                // Reubicamos al jugador al centro de la escena
                transform.position = posicionInicialJugador;
                if (cuerpoJugador != null) { cuerpoJugador.position = posicionInicialJugador; cuerpoJugador.linearVelocity = Vector3.zero; cuerpoJugador.angularVelocity = Vector3.zero; }
                // Reiniciamos la posición de todos los enemigos en el mapa
                ReiniciarEnemigos();
                StartCoroutine(Invulnerabilidad());
            }
        }
    }

    /// <summary>
    /// Restablece la posición de los enemigos para evitar que ataquen inmediatamente al reaparecer.
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    void ReiniciarEnemigos()
    {
        for (int i = 0; i < enemigos.Length; i++)
        {
            if (enemigos[i] == null) continue;
            enemigos[i].transform.position = posicionesIniciales[i];
            if (cuerposEnemigos[i] != null) cuerposEnemigos[i].position = posicionesIniciales[i];
            enemigos[i].ReiniciarNavegacion();
        }
    }

    /// <summary>
    /// Devuelve un enemigo concreto a su posición de arranque
    /// </summary>
    /// <param name="enemigo">Transform del colisionador con el que se interactuó</param>
    /// <returns>No devuelve valor.</returns>
    void ReiniciarEnemigo(Transform enemigo)
    {
        MEF objetivo = enemigo.GetComponentInParent<MEF>();
        if (objetivo == null) return;

        for (int i = 0; i < enemigos.Length; i++)
        {
            if (enemigos[i] == objetivo)
            {
                enemigos[i].transform.position = posicionesIniciales[i];
                if (cuerposEnemigos[i] != null) cuerposEnemigos[i].position = posicionesIniciales[i];
                enemigos[i].ReiniciarNavegacion();
            }
        }
    }

    /// <summary>
    /// Corrutina que otorga invulnerabilidad temporal al jugador.
    /// </summary>
    /// <returns>Espera el tiempo definido de invulnerabilidad</returns>
    IEnumerator Invulnerabilidad()
    {
        invulnerable = true;
        yield return new WaitForSeconds(tiempoInvulnerable);
        invulnerable = false;
    }
}