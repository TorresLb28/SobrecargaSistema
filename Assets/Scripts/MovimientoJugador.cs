using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Esta clase controla el movimiento y la rotación del jugador mediante las teclas WASD
/// Permite al personaje desplazarse hacia adelante, hacia atrás y girar sobre su propio eje Y
/// Autor: Edgar Torres Nuñez
/// Fecha: 30-11-26
/// Versión: 1.0.0.1
/// Modificación: 30-11-26
/// </summary>
public class MovimientoJugador : MonoBehaviour
{
    public float velocidad = 15;   //!< Define la velocidad de desplazamiento lineal del jugador
    public float velAngular = 60;  //!< Define la velocidad de rotación (giro) del jugador
    public float limiteMapa = 14;  //!< Distancia máxima desde el origen, mantiene al jugador dentro de los muros
    [SerializeField] private float duracionDash = 0.25f; //!< Duración del turbo.
    [SerializeField] private float cooldownDash = 2.5f; //!< Tiempo entre activaciones.
    [SerializeField] private float multiplicadorDash = 2f; //!< Multiplicador temporal de velocidad.
    [SerializeField] private float margenColision = 0.03f; //!< Separación respecto al muro.
    private float finDash; //!< Instante de finalización del turbo.
    private float siguienteDash; //!< Próxima activación permitida.
    private float entradaMovimiento; //!< Eje W/S recibido por evento.
    private float entradaGiro; //!< Eje A/D recibido por evento.
    private Rigidbody cuerpo; //!< Cuerpo dinámico existente del jugador.
    private SphereCollider esfera; //!< Volumen físico del jugador.
    private UnityEngine.InputSystem.InputAction mover; //!< Acción de avance y retroceso.
    private UnityEngine.InputSystem.InputAction girar; //!< Acción de giro.
    private UnityEngine.InputSystem.InputAction dash; //!< Acción de turbo.
    private Vector3 posicion;      //!< Posición temporal usada para aplicar los límites del escenario

    /// <summary>
    /// Informa si el turbo puede activarse en la partida actual.
    /// </summary>
    /// <returns>Verdadero cuando no hay recarga ni fin de partida.</returns>
    public bool DashListo { get { return !EstadoJuego.juegoTerminado && Time.time >= siguienteDash; } }

    /// <summary>
    /// Método de inicialización
    /// Se ejecuta una vez antes de la primera actualización del frame
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    void Start()
    {
    }

    /// <summary>
    /// Método que se ejecuta en cada frame
    /// Verifica de manera continua las pulsaciones del teclado para aplicar movimiento y rotación
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    void Update()
    {
        // La entrada se recibe por eventos y la física se aplica en FixedUpdate.
    }

    /// <summary>
    /// Crea las acciones y cachea los componentes físicos del jugador.
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    void Awake()
    {
        cuerpo = GetComponent<Rigidbody>();
        esfera = GetComponent<SphereCollider>();
        mover = new UnityEngine.InputSystem.InputAction("Avanzar", UnityEngine.InputSystem.InputActionType.Value);
        mover.AddCompositeBinding("1DAxis").With("Negative", "<Keyboard>/s").With("Positive", "<Keyboard>/w");
        girar = new UnityEngine.InputSystem.InputAction("Girar", UnityEngine.InputSystem.InputActionType.Value);
        girar.AddCompositeBinding("1DAxis").With("Negative", "<Keyboard>/a").With("Positive", "<Keyboard>/d");
        dash = new UnityEngine.InputSystem.InputAction("Dash", UnityEngine.InputSystem.InputActionType.Button, "<Keyboard>/leftShift");
        mover.performed += LeerMovimiento; mover.canceled += LeerMovimiento;
        girar.performed += LeerGiro; girar.canceled += LeerGiro;
        dash.performed += ActivarDash;
    }

    /// <summary>
    /// Habilita las acciones mientras el componente está activo.
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    void OnEnable() { mover.Enable(); girar.Enable(); dash.Enable(); }

    /// <summary>
    /// Deshabilita acciones y descarta entradas retenidas.
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    void OnDisable() { mover.Disable(); girar.Disable(); dash.Disable(); entradaMovimiento = 0f; entradaGiro = 0f; }

    /// <summary>
    /// Libera suscripciones y recursos de las acciones locales.
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    void OnDestroy()
    {
        mover.performed -= LeerMovimiento; mover.canceled -= LeerMovimiento;
        girar.performed -= LeerGiro; girar.canceled -= LeerGiro; dash.performed -= ActivarDash;
        mover.Dispose(); girar.Dispose(); dash.Dispose();
    }

    /// <summary>
    /// Recibe el eje de avance y retroceso.
    /// </summary>
    /// <param name="contexto">Evento de la acción de movimiento.</param>
    /// <returns>No devuelve valor.</returns>
    void LeerMovimiento(UnityEngine.InputSystem.InputAction.CallbackContext contexto) { entradaMovimiento = contexto.ReadValue<float>(); }

    /// <summary>
    /// Recibe el eje de giro conservando el control A/D.
    /// </summary>
    /// <param name="contexto">Evento de la acción de giro.</param>
    /// <returns>No devuelve valor.</returns>
    void LeerGiro(UnityEngine.InputSystem.InputAction.CallbackContext contexto) { entradaGiro = contexto.ReadValue<float>(); }

    /// <summary>
    /// Activa un turbo temporal si ha finalizado la recarga.
    /// </summary>
    /// <param name="contexto">Pulsación de LeftShift.</param>
    /// <returns>No devuelve valor.</returns>
    void ActivarDash(UnityEngine.InputSystem.InputAction.CallbackContext contexto)
    {
        if (!DashListo) return;
        finDash = Time.time + duracionDash;
        siguienteDash = Time.time + cooldownDash;
    }

    /// <summary>
    /// Aplica giro, turbo y avance físico sin atravesar muros.
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    void FixedUpdate()
    {
        if (cuerpo == null || esfera == null) return;
        if (EstadoJuego.juegoTerminado) { cuerpo.linearVelocity = Vector3.zero; return; }
        Quaternion rotacion = cuerpo.rotation * Quaternion.Euler(0f, entradaGiro * velAngular * Time.fixedDeltaTime, 0f);
        cuerpo.MoveRotation(rotacion);
        float velocidadActual = velocidad * (Time.time < finDash ? multiplicadorDash : 1f);
        Vector3 desplazamiento = rotacion * Vector3.forward * entradaMovimiento * velocidadActual * Time.fixedDeltaTime;
        float distancia = desplazamiento.magnitude;
        if (distancia > 0f)
        {
            float radio = esfera.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.y, transform.lossyScale.z);
            Vector3 centro = transform.TransformPoint(esfera.center);
            foreach (RaycastHit impacto in Physics.SphereCastAll(centro, radio, desplazamiento.normalized, distancia + margenColision, ~0, QueryTriggerInteraction.Ignore))
            {
                Collider c = impacto.collider;
                if (c.transform.IsChildOf(transform) || c.CompareTag("Enemy") || c.name == "Piso") continue;
                distancia = Mathf.Min(distancia, Mathf.Max(0f, impacto.distance - margenColision));
            }
            desplazamiento = desplazamiento.normalized * distancia;
        }
        posicion = cuerpo.position + desplazamiento;
        posicion.x = Mathf.Clamp(posicion.x, -limiteMapa, limiteMapa);
        posicion.z = Mathf.Clamp(posicion.z, -limiteMapa, limiteMapa);
        Vector3 velocidadFisica = (posicion - cuerpo.position) / Time.fixedDeltaTime;
        velocidadFisica.y = cuerpo.linearVelocity.y;
        cuerpo.linearVelocity = velocidadFisica;
    }
}