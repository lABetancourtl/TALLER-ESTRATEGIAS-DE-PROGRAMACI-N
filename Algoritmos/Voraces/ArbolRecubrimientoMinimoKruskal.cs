using System;
using System.Collections.Generic;


public class ArbolRecubrimientoMinimoKruskal
{
    private int V;


    public ArbolRecubrimientoMinimoKruskal(int v)
    {
        V = v;
    }


    private class Arista
    {
        public int Origen;
        public int Destino;
        public int Peso;

        public Arista(int o, int d, int p)
        {
            Origen = o;
            Destino = d;
            Peso = p;
        }
    }

      private class ConjuntoDisjunto
    {
        private int[] padre;
        private int[] rango;

        public ConjuntoDisjunto(int n)
        {
            padre = new int[n];
            rango = new int[n];
            for (int i = 0; i < n; i++)
            {
                padre[i] = i;
                rango[i] = 0;
            }
        }


        public int Encontrar(int x)
        {
            if (padre[x] != x)
                padre[x] = Encontrar(padre[x]);
            return padre[x];
        }


        public void Unir(int x, int y)
        {
            int rx = Encontrar(x);
            int ry = Encontrar(y);
            if (rx == ry)
                return;

            if (rango[rx] < rango[ry])
                padre[rx] = ry;
            else if (rango[rx] > rango[ry])
                padre[ry] = rx;
            else
            {
                padre[ry] = rx;
                rango[rx]++;
            }
        }
    }


    public void AlgoritmoKruskal(int[,] grafo)
    {

        List<Arista> aristas = new List<Arista>();
        for (int i = 0; i < V; i++)
        {
            for (int j = i + 1; j < V; j++)
            {
                int peso = grafo[i, j];
                if (peso != 0) 
                    aristas.Add(new Arista(i, j, peso));
            }
        }


        aristas.Sort((a, b) => a.Peso.CompareTo(b.Peso));


        ConjuntoDisjunto cd = new ConjuntoDisjunto(V);

        List<Arista> resultado = new List<Arista>();
        foreach (var ar in aristas)
        {
            int raizU = cd.Encontrar(ar.Origen);
            int raizV = cd.Encontrar(ar.Destino);

            if (raizU != raizV)
            {
                resultado.Add(ar);
                cd.Unir(raizU, raizV);

                if (resultado.Count == V - 1)
                    break;
            }
        }

        ImprimirArbol(resultado);
    }


    private void ImprimirArbol(List<Arista> aristas)
    {
        Console.WriteLine("Arista \tPeso");
        int pesoTotal = 0;
        foreach (var a in aristas)
        {
            Console.WriteLine($"{a.Origen} - {a.Destino} \t{a.Peso}");
            pesoTotal += a.Peso;
        }
        Console.WriteLine("Peso total del MST: " + pesoTotal);
    }
}
