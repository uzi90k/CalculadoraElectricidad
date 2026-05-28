namespace ProyectoTema4
{
    partial class FormNivel1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormNivel1));
            radioA = new RadioButton();
            pnlLogin2 = new Panel();
            btnIniciar = new Button();
            lblTitulo = new Label();
            txtUsuario = new TextBox();
            lblNombreUsuario = new Label();
            panel1 = new Panel();
            lblContadorPreguntas = new Label();
            labelTiempo = new Label();
            label1 = new Label();
            radioC = new RadioButton();
            radioB = new RadioButton();
            btnSiguiente = new Button();
            labelPregunta = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            pnlLogin2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // radioA
            // 
            radioA.AutoSize = true;
            radioA.Location = new Point(29, 270);
            radioA.Name = "radioA";
            radioA.Size = new Size(21, 20);
            radioA.TabIndex = 0;
            radioA.TabStop = true;
            radioA.UseVisualStyleBackColor = true;
            radioA.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // pnlLogin2
            // 
            pnlLogin2.BackColor = Color.FromArgb(128, 255, 255);
            pnlLogin2.Controls.Add(btnIniciar);
            pnlLogin2.Controls.Add(lblTitulo);
            pnlLogin2.Controls.Add(txtUsuario);
            pnlLogin2.Controls.Add(lblNombreUsuario);
            pnlLogin2.Location = new Point(332, 194);
            pnlLogin2.Name = "pnlLogin2";
            pnlLogin2.Size = new Size(419, 308);
            pnlLogin2.TabIndex = 1;
            // 
            // btnIniciar
            // 
            btnIniciar.BackColor = Color.FromArgb(255, 192, 255);
            btnIniciar.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnIniciar.Location = new Point(122, 236);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(174, 54);
            btnIniciar.TabIndex = 3;
            btnIniciar.Text = "INICIAR QUIZZ";
            btnIniciar.UseVisualStyleBackColor = false;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Showcard Gothic", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.FromArgb(64, 64, 64);
            lblTitulo.Location = new Point(3, 27);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(403, 64);
            lblTitulo.TabIndex = 2;
            lblTitulo.Text = "Quizz Explorador";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(43, 199);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(328, 31);
            txtUsuario.TabIndex = 1;
            // 
            // lblNombreUsuario
            // 
            lblNombreUsuario.Font = new Font("Showcard Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombreUsuario.ForeColor = Color.FromArgb(64, 64, 64);
            lblNombreUsuario.Location = new Point(3, 106);
            lblNombreUsuario.Name = "lblNombreUsuario";
            lblNombreUsuario.Size = new Size(403, 90);
            lblNombreUsuario.TabIndex = 0;
            lblNombreUsuario.Text = "INTRODUCE UN NOMBRE DE USUARIO";
            lblNombreUsuario.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Indigo;
            panel1.Controls.Add(lblContadorPreguntas);
            panel1.Controls.Add(labelTiempo);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(radioC);
            panel1.Controls.Add(radioB);
            panel1.Controls.Add(btnSiguiente);
            panel1.Controls.Add(labelPregunta);
            panel1.Controls.Add(radioA);
            panel1.Location = new Point(229, 160);
            panel1.Name = "panel1";
            panel1.Size = new Size(611, 469);
            panel1.TabIndex = 4;
            panel1.Visible = false;
            // 
            // lblContadorPreguntas
            // 
            lblContadorPreguntas.AutoSize = true;
            lblContadorPreguntas.BackColor = Color.Transparent;
            lblContadorPreguntas.Font = new Font("Microsoft YaHei", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblContadorPreguntas.ForeColor = Color.White;
            lblContadorPreguntas.Location = new Point(264, 140);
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
            label1.Location = new Point(162, 79);
            label1.Name = "label1";
            label1.Size = new Size(291, 46);
            label1.TabIndex = 6;
            label1.Text = "Nivel Explorador";
            // 
            // radioC
            // 
            radioC.AutoSize = true;
            radioC.Location = new Point(442, 270);
            radioC.Name = "radioC";
            radioC.Size = new Size(21, 20);
            radioC.TabIndex = 5;
            radioC.TabStop = true;
            radioC.UseVisualStyleBackColor = true;
            // 
            // radioB
            // 
            radioB.AutoSize = true;
            radioB.Location = new Point(225, 270);
            radioB.Name = "radioB";
            radioB.Size = new Size(21, 20);
            radioB.TabIndex = 4;
            radioB.TabStop = true;
            radioB.UseVisualStyleBackColor = true;
            // 
            // btnSiguiente
            // 
            btnSiguiente.BackColor = Color.FromArgb(255, 192, 255);
            btnSiguiente.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSiguiente.Location = new Point(225, 330);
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
            labelPregunta.Size = new Size(550, 80);
            labelPregunta.TabIndex = 2;
            labelPregunta.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // FormNivel1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Indigo;
            BackgroundImage = Properties.Resources.space;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1061, 716);
            Controls.Add(panel1);
            Controls.Add(pnlLogin2);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormNivel1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nivel Explorador";
            Load += FormNivel1_Load;
            pnlLogin2.ResumeLayout(false);
            pnlLogin2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private RadioButton radioA;
        private Panel pnlLogin2;
        private Label lblNombreUsuario;
        private Button btnIniciar;
        private Label lblTitulo;
        private TextBox txtUsuario;
        private Panel panel1;
        private Button btnSiguiente;
        private Label labelPregunta;
        private RadioButton radioC;
        private RadioButton radioB;
        private Label label1;
        private System.Windows.Forms.Timer timer1;
        private Label labelTiempo;
        private Label lblContadorPreguntas;
    }
}