using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ProyectoTema4
{
    public partial class Splash : Form
    {
        int progreso = 0;
        public Splash()
        {
            InitializeComponent();
        }

        private void Splash_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            progreso++;
            
            progressBar1.Value = progreso;
            lblPorcentaje.Text = progreso + "%";


            if (progreso >= 100)
            {
                timer1.Stop();

                Form1 principal = new Form1();

                principal.FormClosed += (s, args) =>
                {
                    Application.Exit();
                };

                principal.Show();

                this.Hide();
            }
        }
    }
}
