using System;
using System.Collections.Generic;

public class ArbolRecubrimientoMinimo
{

    private int V;


    public ArbolRecubrimientoMinimo(int v)
    {
        V = v;
    }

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


    public void AlgoritmoPrim(int[,] grafo)
    {

        int[] padre = new int[V];
        

        int[] distancia = new int[V];
        

        bool[] visitado = new bool[V];

        for (int i = 0; i < V; i++)
        {
            distancia[i] = int.MaxValue;
            visitado[i] = false;
        }


        distancia[0] = 0;
        padre[0] = -1;

        for (int i = 0; i < V - 1; i++)
        {
  
            int u = EncontrarMinimo(distancia, visitado);
            visitado[u] = true;


            for (int v = 0; v < V; v++)
            {
                if (grafo[u,v] != 0 && !visitado[v] && grafo[u,v] < distancia[v])
                {
                    padre[v] = u;
                    distancia[v] = grafo[u,v];
                }
            }
        }


        ImprimirArbol(padre, grafo);
    }


    private void ImprimirArbol(int[] padre, int[,] grafo)
    {
        Console.WriteLine("Arista \tPeso");
        int pesoTotal = 0;

        for (int i = 1; i < V; i++)
        {
            Console.WriteLine($"{padre[i]} - {i} \t{grafo[i, padre[i]]}");
            pesoTotal += grafo[i, padre[i]];
        }

        Console.WriteLine("Peso total del MST: " + pesoTotal);
    }
}