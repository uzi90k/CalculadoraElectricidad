using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Numerics;
using System.Text;
using System.Windows.Forms;

namespace ProyectoTema4
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        int HorasDeUso;
        int DiasDeUso;
        double consumoMensual;
        int ConsumoSemanal;
        public Form2(int horas, int dias, double consumo)
        {
            InitializeComponent();
            HorasDeUso = horas;
            DiasDeUso = dias;
            ConsumoSemanal = HorasDeUso * DiasDeUso;
            consumoMensual = consumo;
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            txtExplicacion.Text =
                $"PASO 1.-  Debemos de multiplicar las horas de uso por los dias de uso para obtener el consumo semanal: {HorasDeUso}*{DiasDeUso} = {ConsumoSemanal}" +
                $"\r\n\r\nPASO 2.-  Multiplicaremos el consumo semanal por 4 para obtener el consumo mensual:{ConsumoSemanal}*4 = {ConsumoSemanal * 4}" +
                $"\r\n\r\nPASO 3.-  Finalmente, debemos de multiplicar el consumo mensual por la tarifa correspondiente del electrodoméstico para obtener el costo estimado: {ConsumoSemanal * 4}*Tarifa = {consumoMensual}" +
                $"\r\n\r\nNOTA: La tarifa correspondiente varia dependiendo de la potencia del electrodomestico";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                FormQuizz formQuizz = new FormQuizz();
                this.Hide();
                formQuizz.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
