using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Clase estática que actúa como administrador global del estado de la partida
/// Almacena variables accesibles desde cualquier otro script, como el progreso, las vidas y los estados especiales
/// Autor: Edgar Torres Nuñez
/// Fecha: 05-09-26
/// Versión: 1.0.0.4
/// Modificación: 08-09-26
/// </summary>
public static class EstadoJuego
{
    public static bool jugadorPoderoso = false; //!< Indica si el jugador ha recogido un power-up, lo que provoca que los enemigos huyan en lugar de perseguir
    public static int glitchesRecolectados = 0; //!< Contador actual de los objetos (glitches) que el jugador ha recolectado
    public static int glitchesParaGanar = 3;    //!< Cantidad total de glitches requerida para superar el nivel o ganar el juego
    public static int vidas = 3;                //!< Número de oportunidades o vidas restantes que tiene el jugador antes de perder
}