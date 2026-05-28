using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoTema4
{
    public interface ITarifa
    {
        double CalcularCosto(double consumoMensual);
    }
    public interface IRegistroConsumo
    {
        Electrodomestico Electrodomestico { get; set; }
        int HorasDia { get; set; }
        int DiasSemana { get; set; }
        double Calcular();
    }
}
