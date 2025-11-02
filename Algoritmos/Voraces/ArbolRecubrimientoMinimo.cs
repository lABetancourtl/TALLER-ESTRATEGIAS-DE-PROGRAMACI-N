using System;
using System.Collections.Generic;

public class ArbolRecubrimientoMinimo
{
    // Número de vértices en el grafo
    private int V;

    // Constructor
    public ArbolRecubrimientoMinimo(int v)
    {
        V = v;
    }

    // Método para encontrar el vértice con la distancia mínima
    private int EncontrarMinimo(int[] distancia, bool[] visitado)
    {
        int min = int.MaxValue;
        int minIndex = -1;

        for (int v = 0; v < V; v++)
        {
            if (!visitado[v] && distancia[v] < min)
            {
                min = distancia[v];
                minIndex = v;
            }
        }

        return minIndex;
    }

    // Método principal que implementa el algoritmo de Prim
    public void AlgoritmoPrim(int[,] grafo)
    {
        // Array para almacenar el árbol resultante
        int[] padre = new int[V];
        
        // Array para almacenar los valores de distancia
        int[] distancia = new int[V];
        
        // Array para marcar los vértices visitados
        bool[] visitado = new bool[V];

        // Inicializar todos los valores
        for (int i = 0; i < V; i++)
        {
            distancia[i] = int.MaxValue;
            visitado[i] = false;
        }

        // El primer vértice siempre es la raíz
        distancia[0] = 0;
        padre[0] = -1;

        // Encontrar el árbol de recubrimiento mínimo
        for (int i = 0; i < V - 1; i++)
        {
            // Encontrar el vértice con la distancia mínima
            int u = EncontrarMinimo(distancia, visitado);
            visitado[u] = true;

            // Actualizar los valores de distancia de los vértices adyacentes
            for (int v = 0; v < V; v++)
            {
                if (grafo[u,v] != 0 && !visitado[v] && grafo[u,v] < distancia[v])
                {
                    padre[v] = u;
                    distancia[v] = grafo[u,v];
                }
            }
        }

        // Imprimir el árbol de recubrimiento mínimo
        ImprimirArbol(padre, grafo);
    }

    // Método para imprimir el árbol resultante
    private void ImprimirArbol(int[] padre, int[,] grafo)
    {
        Console.WriteLine("Arista \tPeso");
        for (int i = 1; i < V; i++)
        {
            Console.WriteLine($"{padre[i]} - {i} \t{grafo[i,padre[i]]}");
        }
    }
}