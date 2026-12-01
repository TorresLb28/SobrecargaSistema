using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Máquina de Estados Finitos (MEF) que coordina los comportamientos del enemigo.
/// Administra los estados de Patrullaje, Persecución y Huida, integrando la visión cilíndrica (Detección),
/// la evasión por Raycast (Rayos) y la conducta colectiva (Personaje / Flocking).
/// Autor: Edgar Torres Nuñez
/// Fecha: 30-11-26
/// Versión: 1.0.0.1
/// Modificación: 30-11-26
/// </summary>
public enum EstadosMEF { Patrullar, Perseguir, Huir }

/// <summary>
/// Coordina navegación A*, percepción, evasión y conducta colectiva del Antivirus.
/// Autor: Edgar Torres Nuñez
/// Fecha: 30-11-26
/// Versión: 1.0.0.1
/// Modificación: 30-11-26
/// </summary>
public class MEF : MonoBehaviour
{
    public Transform objetivo; //!< Referencia al Transform del jugador objetivo
    public Transform[] waypoints; //!< Arreglo de puntos de control que conforman la ruta de patrullaje

    public float velocidad = 5f; //!< Velocidad base de desplazamiento cinemático
    public float factorPatrulla = 0.6f; //!< Multiplicador de velocidad aplicable durante el estado Patrullar
    public float distanciaLlegada = 1.5f; //!< Tolerancia o distancia mínima para considerar alcanzado un waypoint
    public float velocidadEscaneo = 40f; //!< Velocidad angular de rotación en ausencia de waypoints asignados
    public float tiempoOlvido = 2.5f; //!< Temporizador de tolerancia sin línea de vista antes de retornar a patrullar
    public float distanciaSeguro = 12f; //!< Distancia mínima con respecto al jugador para dar por terminada la huida
    public float limiteMapa = 14f; //!< Límite físico en XZ para evitar la salida del escenario

    public Color colorAlerta = Color.red; //!< Color aplicado a los materiales al entrar en estado Perseguir
    public Color colorHuida = Color.cyan; //!< Color aplicado a los materiales al entrar en estado Huir

    private Mapa mapa; //!< Cuadrícula global de navegación.
    private List<Vector3> rutaAStar = new List<Vector3>(); //!< Ruta activa en orden de avance.
    private int indiceRuta; //!< Índice del siguiente nodo de ruta.
    private float temporizadorRuta; //!< Tiempo restante antes de recalcular.
    private const float IntervaloRuta = 0.35f; //!< Intervalo entre búsquedas.
    private const float UmbralNodo = 0.8f; //!< Distancia para avanzar de nodo.
    private const float MargenColision = 0.03f; //!< Separación mínima respecto a sólidos.
    private Rigidbody cuerpo; //!< Cuerpo cinemático del enemigo.
    private BoxCollider volumen; //!< Volumen del Antivirus, aunque sea trigger.
    private Vector3 semiextensiones; //!< Volumen conservador del agente girado.
    private EstadosMEF estado; //!< Estado actual en ejecución dentro de la máquina finita
    private Deteccion vision; //!< Componente del sensor de visión por proyección cilíndrica
    private Rayos sensorRayos; //!< Componente del sensor de evasión de muros por Raycast
    private Personaje flock; //!< Componente calculador de fuerzas colectivas de Flocking

    private int indice = 0; //!< Índice del waypoint actual seleccionado como destino
    private float tiempoSinVer = 0f; //!< Acumulador de tiempo transcurrido desde la última pérdida de vista del jugador
    private Renderer[] visuales; //!< Renderizadores detectados en el modelo 3D para la gestión de color
    private Color[] coloresNormales; //!< Colores originales capturados de los materiales base

    /// <summary>
    /// Propiedad pública de solo lectura para consultar el estado activo de la MEF.
    /// </summary>
    /// <returns>Valor resultante de la operación documentada.</returns>
    public EstadosMEF Estado { get { return estado; } }

    /// <summary>
    /// Inicialización de componentes, captura de colores originales y arranque en estado Patrullar.
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    void Start()
    {
        mapa = FindFirstObjectByType<Mapa>();
        cuerpo = GetComponent<Rigidbody>();
        volumen = GetComponent<BoxCollider>();
        Vector3 mitad = volumen != null ? Vector3.Scale(volumen.size, transform.lossyScale) * 0.5f : Vector3.one * 0.5f;
        float radio = new Vector2(mitad.x, mitad.z).magnitude;
        semiextensiones = new Vector3(radio, mitad.y * 0.95f, radio);
        if (mapa == null) Debug.LogWarning("MEF: falta GestorMapa con Mapa; navegación limitada a segmentos libres.", this);
        vision = GetComponent<Deteccion>();
        sensorRayos = GetComponent<Rayos>();
        flock = GetComponent<Personaje>();

        // Asignación de la referencia del jugador a los componentes sensores
        if (objetivo != null)
        {
            if (vision != null) vision.jugador = objetivo;
            if (sensorRayos != null) sensorRayos.jugador = objetivo;
        }

        // Resguardo de los colores base de cada Renderer en la jerarquía del modelo
        visuales = GetComponentsInChildren<Renderer>();
        coloresNormales = new Color[visuales.Length];
        for (int i = 0; i < visuales.Length; i++)
        {
            coloresNormales[i] = visuales[i].material.color;
        }

        CambiarEstado(EstadosMEF.Patrullar);
    }

    /// <summary>
    /// Evaluación continua frame a frame de transiciones globales y comportamientos según el estado activo.
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    void FixedUpdate()
    {
        if (objetivo == null || EstadoJuego.juegoTerminado) return;
        temporizadorRuta -= Time.fixedDeltaTime;

        // Transición global: Si el jugador activa el PowerUp (Glitch), se fuerza el estado Huir
        if (EstadoJuego.jugadorPoderoso && estado != EstadosMEF.Huir)
        {
            CambiarEstado(EstadosMEF.Huir);
            return;
        }

        switch (estado)
        {
            case EstadosMEF.Patrullar:
                Patrullar();
                // Transición a Perseguir al detectar al jugador mediante visión cilíndrica
                if (JugadorVisible())
                {
                    CambiarEstado(EstadosMEF.Perseguir);
                }
                break;

            case EstadosMEF.Perseguir:
                MoverHacia(objetivo.position, velocidad);

                float distJugador = Vector3.Distance(transform.position, objetivo.position);

                // Mantiene el objetivo si la visión cilíndrica lo confirma o si permanece dentro de la distancia de detección
                if (JugadorVisible())
                {
                    tiempoSinVer = 0f;
                }
                else
                {
                    tiempoSinVer += Time.deltaTime;
                }

                // Abandona la persecución y retorna a Patrullar si se sobrepasa el tiempo límite de tolerancia
                if (tiempoSinVer >= tiempoOlvido)
                {
                    CambiarEstado(EstadosMEF.Patrullar);
                }
                break;

            case EstadosMEF.Huir:
                // Dirección opuesta al jugador para el cálculo de huida
                Vector3 dirHuida = transform.position + (transform.position - objetivo.position);
                MoverHacia(dirHuida, velocidad);

                // Finaliza la huida al terminar el PowerUp y estar a una distancia segura
                if (!EstadoJuego.jugadorPoderoso && Vector3.Distance(transform.position, objetivo.position) >= distanciaSeguro)
                {
                    CambiarEstado(EstadosMEF.Patrullar);
                }
                break;
        }
    }

    /// <summary>
    /// Cambia el estado actual, reinicia temporizadores, reasigna waypoints y actualiza la apariencia visual.
    /// </summary>
    /// <param name="nuevo">Nuevo estado a aplicar</param>
    /// <returns>No devuelve valor.</returns>
    void CambiarEstado(EstadosMEF nuevo)
    {
        estado = nuevo;
        tiempoSinVer = 0f;
        rutaAStar.Clear();
        indiceRuta = 0;
        temporizadorRuta = 0f;

        // Reasigna el punto de ruta más cercano al retornar a patrullaje
        if (nuevo == EstadosMEF.Patrullar)
        {
            indice = WaypointMasCercano();
        }

        // Actualización cromática de los materiales según el nuevo estado
        for (int i = 0; i < visuales.Length; i++)
        {
            if (!visuales[i].enabled) continue;

            if (nuevo == EstadosMEF.Perseguir)
                visuales[i].material.color = colorAlerta;
            else if (nuevo == EstadosMEF.Huir)
                visuales[i].material.color = colorHuida;
            else
                visuales[i].material.color = coloresNormales[i];
        }
    }

    /// <summary>
    /// Orquesta el avance entre waypoints o ejecuta un giro de exploración si no existen puntos asignados.
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    void Patrullar()
    {
        if (waypoints == null || waypoints.Length == 0)
        {
            transform.Rotate(new Vector3(0, velocidadEscaneo * Time.deltaTime, 0));
            return;
        }

        if (waypoints[indice] == null) { indice = WaypointMasCercano(); if (waypoints[indice] == null) return; }
        Vector3 destino = waypoints[indice].position;
        destino.y = transform.position.y;

        // Evaluación de distancia de llegada al waypoint actual
        if ((destino - transform.position).sqrMagnitude <= distanciaLlegada * distanciaLlegada && SegmentoLibre(destino))
        {
            indice = (indice + 1) % waypoints.Length;
            rutaAStar.Clear(); indiceRuta = 0; temporizadorRuta = 0f;
            return;
        }

        float velPatrulla = velocidad * factorPatrulla;
        MoverHacia(destino, velPatrulla);
    }

    /// <summary>
    /// Integra la dirección deseada, el Flocking (con cancelación a corta distancia) y la evasión por Raycast.
    /// </summary>
    /// <param name="meta">Punto tridimensional de destino deseado</param>
    /// <param name="vel">Velocidad de avance a aplicar</param>
    /// <returns>No devuelve valor.</returns>
    void MoverHacia(Vector3 meta, float vel)
    {
        if (estado != EstadosMEF.Huir && mapa != null)
        {
            if (temporizadorRuta <= 0f)
            {
                rutaAStar = mapa.CalcularRutaAStar(transform.position, meta);
                indiceRuta = 0;
                temporizadorRuta = IntervaloRuta;
            }
            while (indiceRuta < rutaAStar.Count)
            {
                Vector3 nodo = rutaAStar[indiceRuta]; nodo.y = transform.position.y;
                Vector3 siguiente = indiceRuta + 1 < rutaAStar.Count ? rutaAStar[indiceRuta + 1] : meta;
                siguiente.y = transform.position.y;
                if (Vector3.Distance(transform.position, nodo) >= UmbralNodo || !SegmentoLibre(siguiente)) break;
                indiceRuta++;
            }
            if (indiceRuta < rutaAStar.Count) meta = rutaAStar[indiceRuta];
            else
            {
                Nodo actual = mapa.MundoANodo(transform.position);
                Nodo destino = mapa.MundoANodo(meta);
                bool mismaCelda = actual.X == destino.X && actual.Y == destino.Y;
                if ((rutaAStar.Count == 0 && !mismaCelda) || !SegmentoLibre(meta)) return;
            }
        }
        // 1. Vector de dirección hacia la meta proyectado sobre el plano horizontal
        Vector3 dirMeta = (meta - transform.position);
        dirMeta.y = 0;
        float distMeta = dirMeta.magnitude;

        if (distMeta > 0.1f) dirMeta.Normalize();

        // 2. Fuerza de Flocking: Se desactiva si está persiguiendo a menos de 3m para evitar giros en 8
        Vector3 fuerzaFlock = Vector3.zero;
        if (flock != null && (estado != EstadosMEF.Perseguir || Vector3.Distance(transform.position, objetivo.position) > 3.0f))
        {
            fuerzaFlock = flock.ObtenerFuerzaFlock();
        }

        // 3. Dirección intencional uniendo la Meta y el Flocking
        Vector3 direccionDeseada = (dirMeta + fuerzaFlock * 0.2f).normalized;
        Vector3 puntoIntencional = transform.position + (direccionDeseada * Mathf.Min(distMeta, 2.5f));

        // 4. Evasión de muros por Raycast aplicada al final sobre la trayectoria deseada
        Vector3 destinoEvitado = sensorRayos != null ? sensorRayos.ObtenerPuntoEvitado(puntoIntencional) : puntoIntencional;
        Vector3 direccionFinal = ((SegmentoLibre(puntoIntencional) ? puntoIntencional : destinoEvitado) - transform.position).normalized;
        direccionFinal.y = 0;

        // 5. Aplicación del giro cinemático y desplazamiento frontal
        if (direccionFinal != Vector3.zero)
        {
            float paso = Mathf.Min(vel * Time.fixedDeltaTime, distMeta);
            float libre = DistanciaLibre(direccionFinal, paso);
            if (libre + MargenColision < paso && SegmentoLibre(transform.position + dirMeta * paso))
            {
                direccionFinal = dirMeta;
                libre = DistanciaLibre(direccionFinal, paso);
            }
            Vector3 siguiente = transform.position + direccionFinal * Mathf.Min(paso, libre);
            siguiente.x = Mathf.Clamp(siguiente.x, -limiteMapa, limiteMapa);
            siguiente.z = Mathf.Clamp(siguiente.z, -limiteMapa, limiteMapa);
            Quaternion giro = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direccionFinal), Time.fixedDeltaTime * 8f);
            if (cuerpo != null) { cuerpo.MoveRotation(giro); cuerpo.MovePosition(siguiente); }
            else { transform.rotation = giro; transform.position = siguiente; }
        }
    }

    /// <summary>
    /// Busca y calcula el índice del waypoint más próximo a la posición actual del agente.
    /// </summary>
    /// <returns>Índice entero dentro del arreglo de waypoints</returns>
    int WaypointMasCercano()
    {
        int mejor = 0;
        float menor = float.MaxValue;
        if (waypoints == null || waypoints.Length == 0) return 0;

        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null) continue;
            float d = (waypoints[i].position - transform.position).sqrMagnitude;
            if (d < menor)
            {
                menor = d;
                mejor = i;
            }
        }
        return mejor;
    }

    /// <summary>
    /// Dibuja los segmentos restantes sin recalcular la búsqueda.
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    void Update()
    {
        Vector3 anterior = transform.position;
        for (int i = indiceRuta; i < rutaAStar.Count; i++)
        {
            Vector3 punto = rutaAStar[i]; punto.y = transform.position.y;
            Debug.DrawLine(anterior, punto, Color.magenta);
            anterior = punto;
        }
    }

    /// <summary>
    /// Comprueba el volumen cilíndrico y la oclusión física por paredes.
    /// </summary>
    /// <returns>Verdadero si el jugador es visible.</returns>
    bool JugadorVisible()
    {
        if (vision == null || !vision.detectado || objetivo == null) return false;
        Vector3 desplazamiento = objetivo.position - transform.position;
        foreach (RaycastHit impacto in Physics.RaycastAll(transform.position, desplazamiento.normalized, desplazamiento.magnitude, ~0, QueryTriggerInteraction.Ignore))
        {
            Collider c = impacto.collider;
            if (c.transform.IsChildOf(transform) || c.CompareTag("Player") || c.CompareTag("Enemy") || c.name == "Piso") continue;
            return false;
        }
        return true;
    }

    /// <summary>
    /// Evalúa si el volumen del agente puede recorrer un segmento recto.
    /// </summary>
    /// <param name="destino">Extremo en el plano XZ.</param>
    /// <returns>Verdadero si no hay muros en el trayecto.</returns>
    bool SegmentoLibre(Vector3 destino)
    {
        destino.y = transform.position.y;
        Vector3 delta = destino - transform.position;
        return delta.sqrMagnitude < 0.0001f || DistanciaLibre(delta.normalized, delta.magnitude) >= delta.magnitude;
    }

    /// <summary>
    /// Barre el volumen conservador y obtiene el avance sin penetración.
    /// </summary>
    /// <param name="direccion">Dirección horizontal normalizada.</param>
    /// <param name="distancia">Longitud máxima del paso.</param>
    /// <returns>Distancia libre antes de un sólido.</returns>
    float DistanciaLibre(Vector3 direccion, float distancia)
    {
        Vector3 centro = volumen != null ? transform.TransformPoint(volumen.center) : transform.position;
        float libre = distancia;
        foreach (RaycastHit impacto in Physics.BoxCastAll(centro, semiextensiones, direccion, Quaternion.identity, distancia + MargenColision, ~0, QueryTriggerInteraction.Ignore))
        {
            Collider c = impacto.collider;
            if (c.transform.IsChildOf(transform) || c.CompareTag("Player") || c.CompareTag("Enemy") || c.name == "Piso") continue;
            libre = Mathf.Min(libre, Mathf.Max(0f, impacto.distance - MargenColision));
        }
        return libre;
    }

    /// <summary>
    /// Invalida la ruta anterior después de un teletransporte de reaparición.
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    public void ReiniciarNavegacion()
    {
        if (visuales != null) CambiarEstado(EstadosMEF.Patrullar);
        else { rutaAStar.Clear(); indiceRuta = 0; temporizadorRuta = 0f; }
    }
}