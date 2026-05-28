using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoTema4
{
    public class TarifaCFE : ITarifa
    {
        public double CalcularCosto(double consumoMensual)
        {
            double total = 0;

            if (consumoMensual <= 75)
            {
                total = consumoMensual * 0.85;
            }
            else if (consumoMensual <= 175)
            {
                total = (75 * 0.85) + ((consumoMensual - 75) * 1.05);
            }
            else
            {
                total = (75 * 0.85) + (100 * 1.05) + ((consumoMensual - 175) * 3.0);
            }
            return total;
        }
    }
}
