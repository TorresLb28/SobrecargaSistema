using UnityEngine;

/// <summary>
/// Presenta el estado de la partida y permite reiniciar la escena al terminar.
/// Autor: Edgar Torres Nuñez
/// Fecha: 30-11-26
/// Versión: 1.0.0.1
/// Modificación: 30-11-26
/// </summary>
public class ControladorHUD : MonoBehaviour
{
    [SerializeField] private MovimientoJugador jugador; //!< Referencia al controlador de turbo.
    [SerializeField] private UnityEngine.UI.Text textoVidas; //!< Etiqueta de vidas restantes.
    [SerializeField] private UnityEngine.UI.Text textoGlitches; //!< Etiqueta de progreso de Glitches.
    [SerializeField] private UnityEngine.UI.Text textoPuntuacion; //!< Etiqueta de puntos acumulados.
    [SerializeField] private UnityEngine.UI.Text textoDash; //!< Etiqueta de disponibilidad del dash.
    [SerializeField] private GameObject avisoSobrecarga; //!< Aviso visible durante el poder.
    [SerializeField] private GameObject panelResultado; //!< Fondo y panel final de la partida.
    [SerializeField] private UnityEngine.UI.Text tituloResultado; //!< Texto Victoria o Game Over.
    [SerializeField] private UnityEngine.UI.Text puntuacionFinal; //!< Puntuación final de la partida.

    private UnityEngine.InputSystem.InputAction reiniciar; //!< Acción de tecla R, habilitada durante pausa.
    private bool reinicioSolicitado; //!< Impide solicitar varias cargas simultáneas.
    private int vidasAnterior = -1; //!< Últimas vidas mostradas.
    private int glitchesAnterior = -1; //!< Último progreso mostrado.
    private int metaAnterior = -1; //!< Última meta de Glitches mostrada.
    private int puntosAnterior = -1; //!< Última puntuación mostrada.
    private bool dashAnterior; //!< Último estado de disponibilidad mostrado.
    private bool inicializado; //!< Fuerza la primera actualización de todos los textos.

    /// <summary>
    /// Crea la acción de reinicio y registra su callback.
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    void Awake()
    {
        reiniciar = new UnityEngine.InputSystem.InputAction("Reiniciar", UnityEngine.InputSystem.InputActionType.Button, "<Keyboard>/r");
        reiniciar.performed += ReiniciarEscena;
    }

    /// <summary>
    /// Habilita R con independencia del estado visible del panel.
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    void OnEnable() { reiniciar.Enable(); }

    /// <summary>
    /// Deshabilita la acción al retirar el controlador.
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    void OnDisable() { reiniciar.Disable(); }

    /// <summary>
    /// Libera la acción y su suscripción al destruir el HUD.
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    void OnDestroy() { reiniciar.performed -= ReiniciarEscena; reiniciar.Dispose(); }

    /// <summary>
    /// Actualiza únicamente los valores cambiados y la visibilidad de avisos.
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    void LateUpdate()
    {
        bool listo = jugador != null && jugador.DashListo;
        if (!inicializado || vidasAnterior != EstadoJuego.vidas)
        { vidasAnterior = EstadoJuego.vidas; textoVidas.text = $"Vidas: {vidasAnterior}"; }
        if (!inicializado || glitchesAnterior != EstadoJuego.glitchesRecolectados || metaAnterior != EstadoJuego.glitchesParaGanar)
        { glitchesAnterior = EstadoJuego.glitchesRecolectados; metaAnterior = EstadoJuego.glitchesParaGanar; textoGlitches.text = $"Glitches: {glitchesAnterior}/{metaAnterior}"; }
        if (!inicializado || puntosAnterior != EstadoJuego.puntuacion)
        { puntosAnterior = EstadoJuego.puntuacion; textoPuntuacion.text = $"Puntuación: {puntosAnterior}"; puntuacionFinal.text = $"Puntuación final: {puntosAnterior}"; }
        if (!inicializado || dashAnterior != listo)
        { dashAnterior = listo; textoDash.text = listo ? "Dash: Listo" : "Dash: Recargando"; textoDash.color = listo ? new Color(0.3f, 1f, 0.85f) : new Color(1f, 0.8f, 0.25f); }
        bool poder = EstadoJuego.jugadorPoderoso;
        if (avisoSobrecarga.activeSelf != poder) avisoSobrecarga.SetActive(poder);
        bool terminado = EstadoJuego.juegoTerminado;
        if (panelResultado.activeSelf != terminado)
        {
            panelResultado.SetActive(terminado);
            if (terminado)
            {
                bool victoria = EstadoJuego.vidas > 0 && EstadoJuego.glitchesRecolectados >= EstadoJuego.glitchesParaGanar;
                tituloResultado.text = victoria ? "VICTORIA" : "GAME OVER";
                tituloResultado.color = victoria ? new Color(0.3f, 1f, 0.85f) : new Color(1f, 0.3f, 0.45f);
            }
        }
        inicializado = true;
    }

    /// <summary>
    /// Restaura el tiempo y recarga la escena activa si la partida terminó.
    /// </summary>
    /// <param name="contexto">Evento de pulsación de R.</param>
    /// <returns>No devuelve valor.</returns>
    void ReiniciarEscena(UnityEngine.InputSystem.InputAction.CallbackContext contexto)
    {
        if (!EstadoJuego.juegoTerminado || reinicioSolicitado) return;
        reinicioSolicitado = true;
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().path);
    }
}