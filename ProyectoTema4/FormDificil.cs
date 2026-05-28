using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Media;
using System.Text;
using System.Windows.Forms;

namespace ProyectoTema4
{
    public partial class FormDificil : Form
    {
        int PuntajeD;
        string NombreF;
        public FormDificil(string nombre)
        {
            InitializeComponent();
            NombreF = nombre;
        }
        List<PreguntasC> preguntas;
        int indice = 0;
        public List<PreguntasC> CargarPreguntasDificilesCSV()
        {
            try
            {
                string ruta = Path.Combine(Application.StartupPath, "PreguntasDificiles.csv");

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

                    if (datos.Length < 2)
                    {
                        MessageBox.Show($"Error en la línea {i + 1}");
                        continue;
                    }
                    PreguntasC p = new PreguntasC()
                    {
                        Texto = datos[0],
                        Correcta = datos[1]
                    };
                    lista.Add(p);
                }
                return lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las preguntas: " + ex.Message);
                return new List<PreguntasC>();
            }
        }
        public void MostrarPregunta()
        {
            if (indice >= preguntas.Count)
            {

                tiempoFinal = segundos;

                int min = tiempoFinal / 60;
                int seg = tiempoFinal % 60;
                if (PuntajeD == 5)
                {
                    MessageBox.Show("Felicidades " + NombreF + "\r\nPuntaje final: " + PuntajeD + "\r\nTiempo total: " + $"{min:D2}:{seg:D2}");
                }
                else
                {
                    MessageBox.Show("Buen Intento " + NombreF + "\r\nPuntaje final: " + PuntajeD + "\r\nTiempo total: " + $"{min:D2}:{seg:D2}");
                }

                timer1.Stop();
                segundos = 0;
                labelTiempo.Text = "Tiempo: 0 s";

                this.Hide();
                FormQuizz formQuizz2 = new FormQuizz(NombreF);
                formQuizz2.ShowDialog();
                this.Close();
                return;
            }

            var p = preguntas[indice];
            lblContadorPreguntas.Text = "Pregunta " + (indice + 1) + " de " + preguntas.Count;
            labelPregunta.Text = p.Texto;

        }
        private void timer1_Tick_1(object sender, EventArgs e)
        {
            segundos++;

            int min = segundos / 60;
            int seg = segundos % 60;

            labelTiempo.Text = $"Tiempo: {min:D2}:{seg:D2}";
        }

        private void FormDificil_Load(object sender, EventArgs e)
        {
            preguntas = CargarPreguntasDificilesCSV();

            if (preguntas.Count == 0)
            {
                MessageBox.Show("No hay preguntas disponibles");
                this.Close();
                return;
            }
            MostrarPregunta();
            timer1.Interval = 1000;
            timer1.Start();
        }
        private void btnSiguiente_Click_1(object sender, EventArgs e)
        {
            try
            {
                string rutaIncorrecto = Path.Combine(Application.StartupPath, "Resources", "incorrecto.wav");

                string rutaCorrecto = Path.Combine(Application.StartupPath, "Resources", "correcto.wav");

                SoundPlayer incorrecto = new SoundPlayer(rutaIncorrecto);

                SoundPlayer correcto = new SoundPlayer(rutaCorrecto);

                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("coloca una respuesta");
                    return;
                }

                if (!double.TryParse(textBox1.Text,out double numero))
                {
                    MessageBox.Show("Solo se permiten números");
                    return;
                }
                string respuesta = numero.ToString();

                var correcta = preguntas[indice].Correcta;

                if (respuesta == correcta)
                {
                    PuntajeD++;
                    MessageBox.Show("✅ Correcto");
                    try
                    {
                        correcto.Play();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al reproducir el sonido: " + ex.Message);
                    }
                }
                else
                {
                    string textoCorrecto = "";

                    if (respuesta != correcta) textoCorrecto = preguntas[indice].Correcta;

                    MessageBox.Show("❌ Incorrecto\nRespuesta correcta: " + textoCorrecto);
                    try
                    {
                        incorrecto.Play();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al reproducir el sonido: " + ex.Message);
                    }
                }

                indice++;
                MostrarPregunta();
                textBox1.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al procesar la respuesta: " + ex.Message);
            }
        }
        int segundos = 0;
        int tiempoFinal = 0;
    }
}
