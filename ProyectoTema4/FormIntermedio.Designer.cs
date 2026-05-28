namespace ProyectoTema4
{
    partial class FormIntermedio
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormIntermedio));
            panel1 = new Panel();
            textBox1 = new TextBox();
            lblContadorPreguntas = new Label();
            labelTiempo = new Label();
            label1 = new Label();
            btnSiguiente = new Button();
            labelPregunta = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Indigo;
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(lblContadorPreguntas);
            panel1.Controls.Add(labelTiempo);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnSiguiente);
            panel1.Controls.Add(labelPregunta);
            panel1.Location = new Point(225, 124);
            panel1.Name = "panel1";
            panel1.Size = new Size(611, 469);
            panel1.TabIndex = 5;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Microsoft YaHei", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(133, 319);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(355, 31);
            textBox1.TabIndex = 9;
            // 
            // lblContadorPreguntas
            // 
            lblContadorPreguntas.AutoSize = true;
            lblContadorPreguntas.Font = new Font("Microsoft YaHei", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblContadorPreguntas.ForeColor = Color.White;
            lblContadorPreguntas.Location = new Point(252, 137);
            lblContadorPreguntas.Name = "lblContadorPreguntas";
            lblContadorPreguntas.Size = new Size(0, 27);
            lblContadorPreguntas.TabIndex = 8;
            // 
            // labelTiempo
            // 
            labelTiempo.BackColor = Color.Transparent;
            labelTiempo.Font = new Font("Microsoft YaHei", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTiempo.ForeColor = Color.White;
            labelTiempo.Location = new Point(209, 34);
            labelTiempo.Name = "labelTiempo";
            labelTiempo.Size = new Size(190, 38);
            labelTiempo.TabIndex = 7;
            // 
            // label1
            // 
            label1.BackColor = Color.FromArgb(128, 255, 128);
            label1.Font = new Font("Microsoft YaHei", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(160, 72);
            label1.Name = "label1";
            label1.Size = new Size(300, 46);
            label1.TabIndex = 6;
            label1.Text = "Nivel Intermedio";
            // 
            // btnSiguiente
            // 
            btnSiguiente.BackColor = Color.FromArgb(255, 192, 255);
            btnSiguiente.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSiguiente.Location = new Point(225, 356);
            btnSiguiente.Name = "btnSiguiente";
            btnSiguiente.Size = new Size(174, 81);
            btnSiguiente.TabIndex = 3;
            btnSiguiente.Text = "Siguiente Pregunta";
            btnSiguiente.UseVisualStyleBackColor = false;
            btnSiguiente.Click += btnSiguiente_Click;
            // 
            // labelPregunta
            // 
            labelPregunta.BackColor = Color.Transparent;
            labelPregunta.Font = new Font("Microsoft YaHei", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelPregunta.ForeColor = Color.White;
            labelPregunta.Location = new Point(29, 184);
            labelPregunta.Name = "labelPregunta";
            labelPregunta.Size = new Size(550, 97);
            labelPregunta.TabIndex = 2;
            labelPregunta.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // FormIntermedio
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Indigo;
            BackgroundImage = Properties.Resources.space;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1061, 716);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormIntermedio";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nivel Intermedio";
            Load += FormIntermedio_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblContadorPreguntas;
        private Label labelTiempo;
        private Label label1;
        private Button btnSiguiente;
        private Label labelPregunta;
        private System.Windows.Forms.Timer timer1;
        private TextBox textBox1;
    }
}