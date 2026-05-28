using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoTema4
{
    public class RegistrarConsumo : IRegistroConsumo
    {
        public Electrodomestico Electrodomestico { get; set; }
        public int HorasDia { get; set; }
        public int DiasSemana { get; set; }
        public double Calcular()
        {
            Electrodomestico.HorasDeUso = HorasDia;
            Electrodomestico.DiasDeUso = DiasSemana;
            return Electrodomestico.CalcularConsumoMensual();
        }
    }
}
