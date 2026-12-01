using UnityEngine;

/// <summary>
/// Entrega cien puntos al Player al entrar en el nodo y elimina el objeto una sola vez.
/// Autor: Edgar Torres Nuñez
/// Fecha: 30-11-26
/// Versión: 1.0.0.1
/// Modificación: 30-11-26
/// </summary>
[RequireComponent(typeof(SphereCollider))]
public class RecolectarDato : MonoBehaviour
{
    private bool recogido; //!< Impide que varios eventos sumen el mismo nodo.
    private SphereCollider volumen; //!< Trigger del nodo de datos.
    private const int PuntosDato = 100; //!< Recompensa fija por nodo.

    /// <summary>
    /// Cachea el volumen de recolección.
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    void Awake()
    {
        volumen = GetComponent<SphereCollider>();
    }

    /// <summary>
    /// Valida al Player, actualiza la puntuación y retira el nodo.
    /// </summary>
    /// <param name="other">Collider que entra al trigger.</param>
    /// <returns>No devuelve valor.</returns>
    void OnTriggerEnter(Collider other)
    {
        if (recogido || EstadoJuego.juegoTerminado || other == null) return;
        Rigidbody cuerpo = other.attachedRigidbody;
        if (!other.CompareTag("Player") && (cuerpo == null || !cuerpo.CompareTag("Player"))) return;
        recogido = true;
        volumen.enabled = false;
        EstadoJuego.puntuacion += PuntosDato;
        Destroy(gameObject);
    }
}