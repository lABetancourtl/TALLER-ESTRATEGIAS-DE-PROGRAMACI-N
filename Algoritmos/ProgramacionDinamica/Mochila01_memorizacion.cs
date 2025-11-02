using System;

namespace ProgramacionDinamica
{
    class Mochila_01_memorizacion
    {
        // Método que resuelve el problema de la mochila 0/1 usando memoización
        public static int Mochila01(int[] valores, int[] pesos, int capacidad)
        {
            int n = valores.Length;
            // Crear una tabla para almacenar los resultados de subproblemas
            int[,] memo = new int[n + 1, capacidad + 1];

            // Llamar al método recursivo con memoización
            return Mochila01Recursivo(valores, pesos, capacidad, n, memo);
        }

        // Método recursivo que utiliza memoización
        private static int Mochila01Recursivo(int[] valores, int[] pesos, int capacidad, int n, int[,] memo)
        {
            // Caso base: si no hay objetos o capacidad es 0
            if (n == 0 || capacidad == 0)
                return 0;

            // Si ya se ha calculado el resultado, devolverlo
            if (memo[n, capacidad] != 0)
                return memo[n, capacidad];

            // Si el peso del objeto actual es mayor que la capacidad, no se puede incluir
            if (pesos[n - 1] > capacidad)
            {
                memo[n, capacidad] = Mochila01Recursivo(valores, pesos, capacidad, n - 1, memo);
            }
            else
            {
                // Calcular el valor máximo incluyendo o excluyendo el objeto actual
                int incluir = valores[n - 1] + Mochila01Recursivo(valores, pesos, capacidad - pesos[n - 1], n - 1, memo);
                int excluir = Mochila01Recursivo(valores, pesos, capacidad, n - 1, memo);
                memo[n, capacidad] = Math.Max(incluir, excluir);
            }

            return memo[n, capacidad];
        }
    }
}