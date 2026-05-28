using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProyectoTema4
{
    public partial class FormQuizz : Form
    {
        string Nombre;
        public FormQuizz(string nombre)
        {
            InitializeComponent();
            Nombre = nombre;
        }
        public FormQuizz()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                FormNivel1 form3 = new FormNivel1();
                this.Hide();
                form3.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al iniciar el nivel básico: " + ex.Message);
            }
        }

        private void btnContinuar_Click(object sender, EventArgs e)
        {
            if (Progreso.puntajeNivel1 != 5)
            {
                MessageBox.Show("¡Para acceder al nivel intermedio tu puntaje debe de ser 5");
            }
            else
            {
                try
                {
                    FormIntermedio formI = new FormIntermedio(Nombre);
                    this.Hide();
                    formI.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al iniciar el nivel intermedio: " + ex.Message);
                }
            }
        }
        int puntajeIntermedio;
        public FormQuizz(int puntajeInter, string nombre)
        {
            InitializeComponent();
            Nombre = nombre;
            puntajeIntermedio = puntajeInter;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnDesafiar_Click(object sender, EventArgs e)
        {
            if (Progreso.puntajeNivel2 != 5)
            {
                MessageBox.Show("¡Para acceder al nivel difícil deberás haber pasado el nivel intermedio!");
            }
            else
            {
                try
                {
                    FormDificil formI = new FormDificil(Nombre);
                    this.Hide();
                    formI.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al iniciar el nivel difícil: " + ex.Message);
                }
            }
        }
    }
}
