using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoTema4
{
    public class CalculadoraImpuestos
    {
        private const double IVA = 0.16;
        public double CalcularIVA(double monto)
        {
            return monto * IVA;
        }
        public double CalcularTotal(double monto)
        {
            return monto + CalcularIVA(monto);
        }
    }
}
