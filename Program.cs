using DivideYVenceras;
using ProgramacionDinamica;
using Voraces;


public class Program
{
    public class Item
    {
        public double Value { get; }
        public double Weight { get; }
        public double Ratio => Weight == 0 ? 0 : Value / Weight;

        public Item(double value, double weight)
        {
            Value = value;
            Weight = weight;
        }

        public override string ToString() => $"(valor: {Value}, peso: {Weight}, ratio: {Ratio:F2})";
    }

    static void Main()
    {

        /*
        Divide y venceras  <------------------------------------------------
        */

        /*
        // Ejemplo de uso del algoritmo Majority Element
        int[] a = { 2, 2, 1, 1, 1, 2, 2 };
        int maj = MajorityElement.FindMajority(a);
        Console.WriteLine(maj); // imprime 2 (o -1 si no hay mayoría)
        */

        /*
        // Ejemplo de uso del algoritmo Smaller Elements Count
        int[] array = { 5, 2, 6, 1, 4 };
        int[] count = SmallerElementsCount.CountSmallerElements(array); // Llama al método para contar
        Console.WriteLine("Arreglo original: " + string.Join(", ", array));
        Console.WriteLine("Conteo de elementos más pequeños a la derecha: " + string.Join(", ", count));
        */



        /*
        Voraces  <------------------------------------------------
        */

        /*
        // Ejemplo de uso del algoritmo de mochila fraccionaria
        var items = new List<Item>
        {
            new Item(60, 10),
            new Item(100, 20),
            new Item(120, 30)
        };

        double capacity = 50;

        Console.WriteLine("Mochila fraccionaria (ejemplo):");
        Console.WriteLine($"Capacidad: {capacity}");
        Console.WriteLine("Ítems disponibles:");
        foreach (var it in items) Console.WriteLine("  " + it);

        var maxValue = MochilaFraccionaria.FractionalKnapsack(items, capacity, out var fractions);

        Console.WriteLine($"\nValor máximo obtenido: {maxValue:F2}");
        Console.WriteLine("Fracciones tomadas (en orden por ratio descendente):");
        // Para mostrar con los ítems ordenados por ratio:
        var itemsSorted = items.OrderByDescending(it => it.Ratio).ToList();
        for (int i = 0; i < itemsSorted.Count; i++)
        {
            Console.WriteLine($"  {itemsSorted[i]} -> fracción: {fractions[i]:F2}");
        }
        */

        // Ejemplo de uso del algoritmo de árbol de recubrimiento mínimo (Prim)
        // Definir el número de vértices
        int V = 5; // Por ejemplo, para un grafo de 5 vértices

        // Crear una instancia de la clase
        ArbolRecubrimientoMinimo arm = new ArbolRecubrimientoMinimo(V);

        // Crear la matriz de adyacencia que representa el grafo
        // El valor 0 indica que no hay conexión
        // Los demás valores representan los pesos de las aristas
        int[,] grafo = new int[,] {
            { 0, 2, 0, 6, 0 },
            { 2, 0, 3, 8, 5 },
            { 0, 3, 0, 0, 7 },
            { 6, 8, 0, 0, 9 },
            { 0, 5, 7, 9, 0 }
        };

        // Llamar al algoritmo de Prim
        arm.AlgoritmoPrim(grafo);


        /*
        Dinamica  <------------------------------------------------
        */

        /*
        // Ejemplo de uso del algoritmo de camino mínimo en una matriz
        int[,] grid = new int[,]
        {
            { 4, 7, 8, 6, 4 },
            { 6, 7, 3, 9, 2 },
            { 3, 8, 1, 2, 4 },
            { 7, 1, 7, 3, 7 },
            { 2, 9, 8, 9, 3 }
        };

        var (costoMinimo, camino) = CaminoMinimo.Calcular(grid);

        Console.WriteLine("Matriz de costos:");
        for (int i = 0; i < grid.GetLength(0); i++)
        {
            for (int j = 0; j < grid.GetLength(1); j++)
                Console.Write(grid[i, j].ToString().PadLeft(4));
            Console.WriteLine();
        }

        Console.WriteLine($"\nCosto mínimo: {costoMinimo}");

        Console.WriteLine("Camino (fila, columna):");
        for (int i = 0; i < camino.Count; i++)
        {
            Console.Write($"({camino[i][0]}, {camino[i][1]})");
            if (i < camino.Count - 1) Console.Write(" -> ");
        }
        Console.WriteLine();
        */

        /*
        // Ejemplo de uso del algoritmo de mochila 0-1 con memorización y tabulación
        int[] valores = { 60, 100, 120 }; // Valores de los objetos
        int[] pesos = { 10, 20, 30 }; // Pesos de los objetos
        int capacidad = 50; // Capacidad máxima de la mochila

        // Crear una instancia de la clase Mochila
        //Mochila mochila = new Mochila();
        int resultadoMemorizacion = Mochila_01_memorizacion.Mochila01(valores, pesos, capacidad);

        Console.WriteLine("El valor máximo que se puede obtener (memorizacion) es: " + resultadoMemorizacion);

        int resultadoTabulacion = Mochila_01_tabulacion.Mochila01(valores, pesos, capacidad);

        Console.WriteLine("El valor máximo que se puede obtener (tabulación) es: " + resultadoTabulacion);
        */




    }
}
