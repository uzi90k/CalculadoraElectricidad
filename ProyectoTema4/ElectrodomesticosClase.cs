using System;
using System.Collections.Generic;
using System.Text;
namespace ProyectoTema4
{
    public abstract class Electrodomestico
    {
        public string Nombre { get; protected set; }
        public int HorasDeUso { get; set; }
        public int DiasDeUso { get; set; }
        protected double FactorConsumo { get; set; }
        protected Electrodomestico(string nombre, int diasDeUso, int horasDeUso, double factor)
        {
            Nombre = nombre;
            DiasDeUso = diasDeUso;
            HorasDeUso = horasDeUso;
            FactorConsumo = factor;
        }

        public double CalcularConsumoMensual()
        {
            double horasMes = HorasDeUso * DiasDeUso * 4;
            return FactorConsumo * horasMes;
        }
    }
    public class TelevisorLED : Electrodomestico
    {
        public TelevisorLED(int dias, int horas)
            : base("Televisor LED", dias, horas, 0.1) { }
    }
    public class TelevisorOLED : Electrodomestico
    {
        public TelevisorOLED(int dias, int horas)
            : base("Televisor OLED", dias, horas, 0.15) { }
    }
    public class TelevisorQLED : Electrodomestico
    {
        public TelevisorQLED(int dias, int horas)
            : base("Televisor QLED", dias, horas, 0.2) { }
    }
    public class TelevisorPlasma : Electrodomestico
    {
        public TelevisorPlasma(int dias, int horas)
            : base("Televisor Plasma", dias, horas, 0.3) { }
    }
    public class MiniRefrigerador : Electrodomestico
    {
        public MiniRefrigerador(int dias, int horas)
            : base("Refrigerador Mini", dias, horas, 0.1) { }
    }
    public class RefrigeradorPequeño : Electrodomestico
    {
        public RefrigeradorPequeño(int dias, int horas)
            : base("Refrigerador Pequeño", dias, horas, 0.15) { }
    }
    public class RefrigeradorMediano : Electrodomestico
    {
        public RefrigeradorMediano(int dias, int horas)
            : base("Refrigerador Mediano", dias, horas, 0.2) { }
    }
    public class RefrigeradorGrande : Electrodomestico
    {
        public RefrigeradorGrande(int dias, int horas)
            : base("Refrigerador Grande", dias, horas, 0.25) { }
    }
    public class Laptop : Electrodomestico
    {
        public Laptop(int dias, int horas)
            : base("Laptop", dias, horas, 0.06) { }
    }
    public class VentiladorPersonal : Electrodomestico
    {
        public VentiladorPersonal(int dias, int horas)
            : base("Ventilador Personal", dias, horas, 0.05) { }
    }
    public class VentiladorDePie : Electrodomestico
    {
        public VentiladorDePie(int dias, int horas)
            : base("Ventilador de Pie", dias, horas, 0.1) { }
    }
    public class VentiladorDeTecho : Electrodomestico
    {
        public VentiladorDeTecho(int dias, int horas)
            : base("Ventilador de Techo", dias, horas, 0.075) { }
    }
    public class ClimaUnaTonelada : Electrodomestico
    {
        public ClimaUnaTonelada(int dias, int horas)
            : base("Clima 1 Tonelada", dias, horas, 1.2) { }
    }
    public class ClimaDosToneladas : Electrodomestico
    {
        public ClimaDosToneladas(int dias, int horas)
            : base("Clima 2 Toneladas", dias, horas, 2.5) { }
    }
    public class Lavadora : Electrodomestico
    {
        public Lavadora(int dias, int horas)
            : base("Lavadora (5kg)", dias, horas, 2.5) { }
    }
    public class Microondas : Electrodomestico
    {
        public Microondas(int dias, int horas)
            : base("Microondas", dias, horas, 1.3) { }
    }
    public class Plancha : Electrodomestico
    {
        public Plancha(int dias, int horas)
            : base("Plancha", dias, horas, 1.5) { }
    }
    public class Licuadora : Electrodomestico
    {
        public Licuadora(int dias, int horas)
            : base("Licuadora", dias, horas, 0.6) { }
    }
}