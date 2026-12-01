using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Esta clase centraliza la toma de decisiones del enemigo, alternando entre
/// patrullar (rotar sobre su eje), perseguir al jugador o huir de él, 
/// dependiendo del estado del juego y de su campo de visión
/// Autor: Edgar Torres Nuñez
/// Fecha: 05-09-26
/// Versión: 1.0.0.6
/// Modificación: 08-09-26
/// </summary>
public class ControlEnemigo : MonoBehaviour
{
    public float velocidadEscaneo = 40f; //!< Velocidad de rotación cuando el enemigo busca al jugador en estado inactivo (idle)
    public Color colorAlerta = Color.red; //!< Color que el enemigo tomará al detectar al jugador
    public Transform objetivo;           //!< Objetivo único que se reparte a los scripts de visión, persecución y huida
    private VeJugador vision;            //!< Referencia al componente encargado de la línea de visión
    private Persecucion01 persecucion;   //!< Referencia al script de comportamiento de ataque/persecución
    private Huida01 huida;               //!< Referencia al script de comportamiento de escape
    private Renderer visual;             //!< Componente visual del modelo para modificar sus materiales
    private Color colorNormal;           //!< Almacena el color base original del enemigo
    private bool vistoAnterior = false;  //!< Controla el cambio de estado visual detectando si el jugador acaba de entrar o salir del campo de visión
    /// <summary>
    /// Método de inicialización
    /// Recupera las referencias a los componentes de comportamiento y establece el estado base.
    /// </summary>
    void Start()
    {
        vision = GetComponent<VeJugador>();
        persecucion = GetComponent<Persecucion01>();
        huida = GetComponent<Huida01>();
        // Repartimos un único objetivo a los tres comportamientos para no depender de referencias sueltas en el Inspector
        if (objetivo != null)
        {
            vision.objetivo = objetivo;
            persecucion.objetivo = objetivo;
            huida.objetivo = objetivo;
        }
        // Desactivamos los comportamientos de movimiento para que inicie en estado de escaneo
        persecucion.enabled = false;
        huida.enabled = false;
        // Obtenemos el renderizador y respaldamos el color original
        visual = GetComponentInChildren<Renderer>();
        if (visual != null) colorNormal = visual.material.color;
    }
    /// <summary>
    /// Método que se ejecuta en cada frame.
    /// Evalúa las reglas de inteligencia artificial para cambiar de estado y actualiza el indicador visual
    /// </summary>
    void Update()
    {
        // Máquina de estados básica: Prioriza huir si el jugador tiene power-up, luego perseguir si lo ve, o escanear
        if (EstadoJuego.jugadorPoderoso)
        {
            persecucion.enabled = false;
            huida.enabled = true;
        }
        else if (vision.visto)
        {
            persecucion.enabled = true;
            huida.enabled = false;
        }
        else
        {
            persecucion.enabled = false;
            huida.enabled = false;
            // Gira sobre su eje Y simulando una búsqueda mientras está inactivo
            transform.Rotate(new Vector3(0, velocidadEscaneo * Time.deltaTime, 0));
        }
        // Detecta el momento exacto (flanco) en que el jugador entra o sale de la visión para cambiar el color
        if (vision.visto != vistoAnterior)
        {
            if (visual != null) visual.material.color = vision.visto ? colorAlerta : colorNormal;
            vistoAnterior = vision.visto;
        }
    }
}