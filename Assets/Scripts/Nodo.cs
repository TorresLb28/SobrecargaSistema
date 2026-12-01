using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Representa una celda individual dentro de la cuadrícula de navegación para el algoritmo Pathfinding A*.
/// Implementa la interfaz IComparable para permitir ordenar los nodos según su puntaje total (F = G + H).
/// Autor: Edgar Torres Nuñez
/// Fecha: 30-11-26
/// Versión: 1.0.0.1
/// Modificación: 30-11-26
/// </summary>
public class Nodo : IComparable
{
    private int distancia = 0;      //!< Costo acumulado desde el nodo inicial hasta este nodo (Costo G)
    private int heuristica = 0;     //!< Estimación de distancia mediante métrica Manhattan hacia el objetivo (Costo H)
    private int puntaje = 0;        //!< Costo total resultante de sumar distancia y heurística (Puntaje F = G + H)
    private Nodo anterior = null;   //!< Referencia al nodo padre en la trayectoria para reconstruir la ruta final
    private int x;                  //!< Coordenada entera de fila o índice horizontal dentro de la matriz del mapa
    private int y;                  //!< Coordenada entera de columna o índice vertical dentro de la matriz del mapa
    private int tipo;               //!< Clasificación de la celda (0: espacio transitable, 1: obstáculo/muro, 2: camino trazado)
    public Vector3 posicionMundo;   //!< Coordenada tridimensional equivalente en el espacio mundial de Unity

    /// <summary>
    /// Obtiene o establece el costo acumulado de desplazamiento desde el origen (G).
    /// </summary>
    /// <returns>Valor resultante de la operación documentada.</returns>
    public int Distancia { get { return distancia; } set { distancia = value; } }

    /// <summary>
    /// Obtiene o establece el valor heurístico estimado hasta el nodo objetivo (H).
    /// </summary>
    /// <returns>Valor resultante de la operación documentada.</returns>
    public int Heuristica { get { return heuristica; } set { heuristica = value; } }

    /// <summary>
    /// Obtiene o establece el puntaje total de evaluación del nodo (F).
    /// </summary>
    /// <returns>Valor resultante de la operación documentada.</returns>
    public int Puntaje { get { return puntaje; } set { puntaje = value; } }

    /// <summary>
    /// Obtiene o establece el índice X dentro de la cuadrícula de nodos.
    /// </summary>
    /// <returns>Valor resultante de la operación documentada.</returns>
    public int X { get { return x; } set { x = value; } }

    /// <summary>
    /// Obtiene o establece el índice Y dentro de la cuadrícula de nodos.
    /// </summary>
    /// <returns>Valor resultante de la operación documentada.</returns>
    public int Y { get { return y; } set { y = value; } }

    /// <summary>
    /// Obtiene o establece el nodo predecesor en la ruta calculada.
    /// </summary>
    /// <returns>Valor resultante de la operación documentada.</returns>
    public Nodo Anterior { get { return anterior; } set { anterior = value; } }

    /// <summary>
    /// Obtiene o establece el estado o tipo de terreno de la celda.
    /// </summary>
    /// <returns>Valor resultante de la operación documentada.</returns>
    public int Tipo { get { return tipo; } set { tipo = value; } }

    /// <summary>
    /// Constructor que inicializa una instancia de Nodo con sus coordenadas lógicas, tipo y posición espacial.
    /// </summary>
    /// <param name="pX">Índice X dentro de la matriz de nodos</param>
    /// <param name="pY">Índice Y dentro de la matriz de nodos</param>
    /// <param name="pTipo">Tipo inicial de la celda (0 libre, 1 obstáculo)</param>
    /// <param name="pPosMundo">Posición tridimensional correspondiente en la escena</param>
    /// <returns>Inicializa una instancia de Nodo.</returns>
    public Nodo(int pX, int pY, int pTipo, Vector3 pPosMundo)
    {
        x = pX;
        y = pY;
        tipo = pTipo;
        posicionMundo = pPosMundo;
    }

    /// <summary>
    /// Calcula la heurística hacia el nodo destino utilizando la distancia Manhattan.
    /// </summary>
    /// <param name="pObjetivo">Nodo meta hacia el cual se estima la distancia</param>
    /// <returns>No devuelve valor.</returns>
    public void CalcularHeuristica(Nodo pObjetivo)
    {
        if (pObjetivo != null)
            heuristica = Math.Abs(x - pObjetivo.X) + Math.Abs(y - pObjetivo.Y);
    }

    /// <summary>
    /// Calcula el costo acumulado (distancia) y actualiza el puntaje total (F = G + H) del nodo.
    /// </summary>
    /// <returns>No devuelve valor.</returns>
    public void CalculaCosto()
    {
        if (anterior == null)
            distancia = 0;
        else
            distancia = anterior.Distancia + 1;

        puntaje = distancia + heuristica;
    }

    /// <summary>
    /// Compara el puntaje total de este nodo con otro objeto Nodo para ordenar la lista abierta.
    /// </summary>
    /// <param name="o">Objeto de tipo Nodo a comparar</param>
    /// <returns>1 si este nodo tiene mayor puntaje, -1 si tiene menor puntaje, 0 si son iguales</returns>
    public int CompareTo(object o)
    {
        Nodo temp = (Nodo)o;
        if (puntaje > temp.Puntaje) return 1;
        if (puntaje < temp.Puntaje) return -1;
        return 0;
    }

    /// <summary>
    /// Devuelve una representación en cadena legible con las coordenadas y el tipo del nodo.
    /// </summary>
    /// <returns>Cadena formateada con la información básica del nodo</returns>
    public override string ToString()
    {
        return string.Format("({0},{1}), {2}", x, y, tipo);
    }
}