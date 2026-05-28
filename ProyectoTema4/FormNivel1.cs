using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Media;

namespace ProyectoTema4
{
    public partial class FormNivel1 : Form
    {
        List<PreguntasC> preguntas;
        int indice = 0;
        int puntajeBasico = 0;
        public List<PreguntasC> CargarPreguntasCSV()
        {
            try
            {
                string ruta = Path.Combine(Application.StartupPath, "Preguntas.csv");

                var lista = new List<PreguntasC>();

                if (!File.Exists(ruta))
                {
                    MessageBox.Show("No se encontró el archivo CSV");
                    return lista;
                }

                var lineas = File.ReadAllLines(ruta);

                for (int i = 1; i < lineas.Length; i++)
                {
                    var datos = lineas[i].Split(';');

                    if (datos.Length < 5)
                    {
                        MessageBox.Show($"Error en la línea {i + 1} del CSV");
                        continue;
                    }

                    PreguntasC p = new PreguntasC()
                    {
                        Texto = datos[0],
                        OpcionA = datos[1],
                        OpcionB = datos[2],
                        OpcionC = datos[3],
                        Correcta = datos[4]
                    };

                    lista.Add(p);
                }

                return lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar preguntas: " + ex.Message);
                return new List<PreguntasC>();
            }
        }
        public FormNivel1()
        {
            InitializeComponent();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        string nombre;
        private void btnIniciar_Click(object sender, EventArgs e)
        {
            nombre = txtUsuario.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Ingresa un nombre");
                return;
            }
            pnlLogin2.Visible = false;
            panel1.Visible = true;
            timer1.Start();
        }
        public void MostrarPregunta()
        {
            if (indice >= preguntas.Count)
            {

                tiempoFinal = segundos;

                int min = tiempoFinal / 60;
                int seg = tiempoFinal % 60;
                if (puntajeBasico == 5)
                {
                    MessageBox.Show("Felicidades " + nombre + "\r\nPuntaje final: " + puntajeBasico + "\r\nTiempo total: " + $"{min:D2}:{seg:D2}");
                }
                else
                {
                    MessageBox.Show("Buen Intento " + nombre + "\r\nPuntaje final: " + puntajeBasico + "\r\nTiempo total: " + $"{min:D2}:{seg:D2}");
                }
                Progreso.puntajeNivel1 = puntajeBasico;
                timer1.Stop();
                segundos = 0;
                labelTiempo.Text = "Tiempo: 0 s";

                FormQuizz formQuizz = new FormQuizz(nombre);
                formQuizz.ShowDialog();
                this.Close();
                return;
            }

            var p = preguntas[indice];
            lblContadorPreguntas.Text = "Pregunta " + (indice + 1) + " de " + preguntas.Count;
            labelPregunta.Text = p.Texto;
            radioA.Text = p.OpcionA;
            radioB.Text = p.OpcionB;
            radioC.Text = p.OpcionC;

            radioA.Checked = false;
            radioB.Checked = false;
            radioC.Checked = false;
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            string rutaIncorrecto = Path.Combine(Application.StartupPath, "Resources", "incorrecto.wav");

            string rutaCorrecto = Path.Combine(Application.StartupPath, "Resources", "correcto.wav");

            SoundPlayer incorrecto = new SoundPlayer(rutaIncorrecto);

            SoundPlayer correcto = new SoundPlayer(rutaCorrecto);

            if (!radioA.Checked && !radioB.Checked && !radioC.Checked)
            {
                MessageBox.Show("Selecciona una respuesta");
                return;
            }

            string respuesta = "";

            if (radioA.Checked) respuesta = "A";
            if (radioB.Checked) respuesta = "B";
            if (radioC.Checked) respuesta = "C";

            var correcta = preguntas[indice].Correcta;

            if (respuesta == correcta)
            {
                puntajeBasico++;
                MessageBox.Show("✅ Correcto");
                try
                {
                    correcto.Play();
                }
                catch
                {
                    MessageBox.Show("No se pudo reproducir el sonido");
                }
            }
            else
            {
                string textoCorrecto = "";

                if (correcta == "A") textoCorrecto = preguntas[indice].OpcionA;
                if (correcta == "B") textoCorrecto = preguntas[indice].OpcionB;
                if (correcta == "C") textoCorrecto = preguntas[indice].OpcionC;

                MessageBox.Show("❌ Incorrecto\nRespuesta correcta: " + textoCorrecto);
                try
                {
                    incorrecto.Play();
                }
                catch
                {
                    MessageBox.Show("No se pudo reproducir el sonido");
                }
            }

            indice++;
            MostrarPregunta();
        }
        int segundos = 0;
        int tiempoFinal = 0;
        private void FormNivel1_Load(object sender, EventArgs e)
        {
            preguntas = CargarPreguntasCSV();

            if (preguntas.Count == 0)
            {
                MessageBox.Show("No hay preguntas disponibles");
                this.Close();
                return;
            }
            MostrarPregunta();
            timer1.Interval = 1000;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            segundos++;

            int min = segundos / 60;
            int seg = segundos % 60;

            labelTiempo.Text = $"Tiempo: {min:D2}:{seg:D2}";
        }
    }
}
