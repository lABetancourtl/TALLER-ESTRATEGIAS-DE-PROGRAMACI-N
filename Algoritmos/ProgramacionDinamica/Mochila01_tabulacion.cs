using System;

namespace ProgramacionDinamica
{
    class Mochila_01_tabulacion
    {
        // Método que resuelve el problema de la mochila 0/1 usando tabulación (bottom-up)
        public static int Mochila01(int[] valores, int[] pesos, int capacidad)
        {
            int n = valores.Length;
            int[,] dp = new int[n + 1, capacidad + 1];

            // Llenar la tabla dp iterativamente
            for (int i = 1; i <= n; i++)
            {
                for (int w = 1; w <= capacidad; w++)
                {
                    if (pesos[i - 1] <= w)
                    {
                        // Se puede incluir el objeto
                        int incluir = valores[i - 1] + dp[i - 1, w - pesos[i - 1]];
                        int excluir = dp[i - 1, w];
                        dp[i, w] = Math.Max(incluir, excluir);
                    }
                    else
                    {
                        // No se puede incluir el objeto
                        dp[i, w] = dp[i - 1, w];
                    }
                }
            }

            // El valor máximo está en dp[n, capacidad]
            return dp[n, capacidad];
        }
    }
}
