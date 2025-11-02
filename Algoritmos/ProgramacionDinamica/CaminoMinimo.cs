using System;
using System.Collections.Generic;

public class CaminoMinimo
{
    public static (int costoMinimo, List<int[]> camino) Calcular(int[,] grid)
    {
        int filas = grid.GetLength(0);
        int cols = grid.GetLength(1);

        int[,] dp = new int[filas, cols];
        int[,] parentR = new int[filas, cols];
        int[,] parentC = new int[filas, cols];

        for (int i = 0; i < filas; i++)
            for (int j = 0; j < cols; j++)
            {
                parentR[i, j] = -1;
                parentC[i, j] = -1;
            }

        dp[0, 0] = grid[0, 0];

        for (int j = 1; j < cols; j++)
        {
            dp[0, j] = dp[0, j - 1] + grid[0, j];
            parentR[0, j] = 0;
            parentC[0, j] = j - 1;
        }

        for (int i = 1; i < filas; i++)
        {
            dp[i, 0] = dp[i - 1, 0] + grid[i, 0];
            parentR[i, 0] = i - 1;
            parentC[i, 0] = 0;
        }

        for (int i = 1; i < filas; i++)
        {
            for (int j = 1; j < cols; j++)
            {
                int desdeArriba = dp[i - 1, j] + grid[i, j];
                int desdeIzquierda = dp[i, j - 1] + grid[i, j];

                if (desdeArriba <= desdeIzquierda)
                {
                    dp[i, j] = desdeArriba;
                    parentR[i, j] = i - 1;
                    parentC[i, j] = j;
                }
                else
                {
                    dp[i, j] = desdeIzquierda;
                    parentR[i, j] = i;
                    parentC[i, j] = j - 1;
                }
            }
        }

        int costoMinimo = dp[filas - 1, cols - 1];
        List<int[]> caminoReverso = new List<int[]>();
        int r = filas - 1, c = cols - 1;

        while (r != -1 && c != -1)
        {
            caminoReverso.Add(new int[] { r, c });
            int pr = parentR[r, c];
            int pc = parentC[r, c];
            r = pr;
            c = pc;
        }

        caminoReverso.Reverse();

        return (costoMinimo, caminoReverso);
    }
}
