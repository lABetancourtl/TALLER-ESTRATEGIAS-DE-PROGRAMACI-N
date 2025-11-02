using System;
using System.Collections.Generic;
using System.Linq;

namespace Voraces
{
    // Implementación sencilla de la mochila fraccionaria usando un algoritmo voraz.
    // Archivo: CaminoMinimo.cs (puedes cambiar el nombre si lo deseas)
    public static class MochilaFraccionaria
    {



        // Algoritmo voraz para la mochila fraccionaria.
        // items: lista de ítems disponibles
        // capacity: capacidad máxima de la mochila
        // Devuelve el valor máximo que se puede obtener. También llena la lista fractions
        // con la fracción usada de cada ítem (ordenado como itemsSorted).
    public static double FractionalKnapsack(List<Program.Item> items, double capacity, out List<double> fractions)
        {
            // ordenar por ratio descendente (valor/peso)
            var itemsSorted = items.OrderByDescending(it => it.Ratio).ToList();
            fractions = new List<double>(new double[itemsSorted.Count]);

            double remaining = capacity;
            double totalValue = 0.0;

            for (int i = 0; i < itemsSorted.Count && remaining > 0; i++)
            {
                var it = itemsSorted[i];
                if (it.Weight <= remaining)
                {
                    // tomar el ítem completo
                    fractions[i] = 1.0;
                    totalValue += it.Value;
                    remaining -= it.Weight;
                }
                else
                {
                    // tomar solo la fracción que cabe
                    double frac = remaining / it.Weight;
                    fractions[i] = frac;
                    totalValue += it.Value * frac;
                    remaining = 0;
                }
            }

            // opcional: si quieres saber qué fracciones pertenecen a los ítems en el orden original,
            // hay que mapearlas; aquí devolvemos en el orden ordenado por ratio.
            return totalValue;
        }

    }
}