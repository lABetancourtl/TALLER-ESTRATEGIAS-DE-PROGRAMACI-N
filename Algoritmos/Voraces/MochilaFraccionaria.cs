using System;
using System.Collections.Generic;
using System.Linq;

namespace Voraces
{
    // mochila fraccionaria usando 
    public static class MochilaFraccionaria
    {




    public static double FractionalKnapsack(List<Program.Item> items, double capacity, out List<double> fractions)
        {

            var itemsSorted = items.OrderByDescending(it => it.Ratio).ToList();
            fractions = new List<double>(new double[itemsSorted.Count]);

            double remaining = capacity;
            double totalValue = 0.0;

            for (int i = 0; i < itemsSorted.Count && remaining > 0; i++)
            {
                var it = itemsSorted[i];
                if (it.Weight <= remaining)
                {

                    fractions[i] = 1.0;
                    totalValue += it.Value;
                    remaining -= it.Weight;
                }
                else
                {

                    double frac = remaining / it.Weight;
                    fractions[i] = frac;
                    totalValue += it.Value * frac;
                    remaining = 0;
                }
            }


            return totalValue;
        }

    }
}