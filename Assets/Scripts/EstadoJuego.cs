using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Clase estática que actúa como administrador global del estado de la partida
/// Almacena variables accesibles desde cualquier otro script, como el progreso, las vidas y los estados especiales
/// Autor: Edgar Torres Nuñez
/// Fecha: 30-11-26
/// Versión: 1.0.0.1
/// Modificación: 30-11-26
/// </summary>
public static class EstadoJuego
{
    public static int puntuacion = 0; //!< Puntuación acumulada al recolectar nodos de datos.
    public static bool juegoTerminado = false; //!< Indica que la victoria o derrota ha detenido la partida.
    public static bool jugadorPoderoso = false; //!< Indica si el jugador ha recogido un power-up, lo que provoca que los enemigos huyan en lugar de perseguir
    public static int glitchesRecolectados = 0; //!< Contador actual de los objetos (glitches) que el jugador ha recolectado
    public static int glitchesParaGanar = 3;    //!< Cantidad total de glitches requerida para superar el nivel o ganar el juego
    public static int vidas = 3;                //!< Número de oportunidades o vidas restantes que tiene el jugador antes de perder
}