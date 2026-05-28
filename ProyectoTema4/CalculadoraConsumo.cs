using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoTema4
{
    public class CalculadoraConsumo
    {
        public double CalcularTotal(IRegistroConsumo registro)
        {
            return registro.Calcular();
        }
        public double CalcularTotal(List<IRegistroConsumo> registros)
        {
            double total = 0;

            foreach (var r in registros)
            {
                total += r.Calcular();
            }

            return total;
        }
    }
}
