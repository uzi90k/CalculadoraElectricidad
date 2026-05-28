namespace ProyectoTema4
{
    partial class FormQuizz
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormQuizz));
            pnlLogin = new Panel();
            button1 = new Button();
            pictureBox3 = new PictureBox();
            textBox1 = new TextBox();
            label1 = new Label();
            panel1 = new Panel();
            btnContinuar = new Button();
            textBox2 = new TextBox();
            label2 = new Label();
            pictureBox2 = new PictureBox();
            panel2 = new Panel();
            btnDesafiar = new Button();
            textBox3 = new TextBox();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            button2 = new Button();
            pnlLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pnlLogin
            // 
            pnlLogin.BackColor = Color.Indigo;
            pnlLogin.Controls.Add(button1);
            pnlLogin.Controls.Add(pictureBox3);
            pnlLogin.Controls.Add(textBox1);
            pnlLogin.Controls.Add(label1);
            pnlLogin.Location = new Point(139, 263);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(449, 637);
            pnlLogin.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.CornflowerBlue;
            button1.FlatAppearance.BorderColor = Color.Black;
            button1.FlatAppearance.BorderSize = 3;
            button1.FlatAppearance.MouseDownBackColor = Color.Lime;
            button1.FlatAppearance.MouseOverBackColor = Color.Lime;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Showcard Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(107, 537);
            button1.Name = "button1";
            button1.Size = new Size(217, 64);
            button1.TabIndex = 3;
            button1.Text = "Iniciar misión";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.BackgroundImage = Properties.Resources.ChatGPT_Image_5_may_2026__13_23_38;
            pictureBox3.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox3.Location = new Point(-13, 80);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(478, 210);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.Indigo;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Nirmala UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.ForeColor = Color.White;
            textBox1.Location = new Point(14, 296);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(417, 235);
            textBox1.TabIndex = 2;
            textBox1.Text = resources.GetString("textBox1.Text");
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(128, 255, 128);
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Showcard Gothic", 18F, FontStyle.Bold);
            label1.Location = new Point(26, 24);
            label1.Name = "label1";
            label1.Size = new Size(379, 46);
            label1.TabIndex = 0;
            label1.Text = "Nivel Explorador";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Indigo;
            panel1.Controls.Add(btnContinuar);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(pictureBox2);
            panel1.Location = new Point(734, 263);
            panel1.Name = "panel1";
            panel1.Size = new Size(449, 637);
            panel1.TabIndex = 1;
            // 
            // btnContinuar
            // 
            btnContinuar.BackColor = Color.CornflowerBlue;
            btnContinuar.FlatAppearance.BorderColor = Color.Black;
            btnContinuar.FlatAppearance.BorderSize = 3;
            btnContinuar.FlatAppearance.MouseDownBackColor = Color.Lime;
            btnContinuar.FlatAppearance.MouseOverBackColor = Color.Lime;
            btnContinuar.FlatStyle = FlatStyle.Popup;
            btnContinuar.Font = new Font("Showcard Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnContinuar.Location = new Point(90, 537);
            btnContinuar.Name = "btnContinuar";
            btnContinuar.Size = new Size(239, 64);
            btnContinuar.TabIndex = 5;
            btnContinuar.Text = "Continuar misión";
            btnContinuar.UseVisualStyleBackColor = false;
            btnContinuar.Click += btnContinuar_Click;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.Indigo;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = new Font("Nirmala UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox2.ForeColor = Color.White;
            textBox2.Location = new Point(14, 296);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(419, 235);
            textBox2.TabIndex = 4;
            textBox2.Text = "En este nivel no hay opción multiple, los resultados deberan ser presentados con dos decimales, por ejemplo: 6.50.\r\n\r\nCalcular el consumo mensual.\r\nCalcular el consumo semanal.";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(128, 255, 128);
            label2.BorderStyle = BorderStyle.Fixed3D;
            label2.Font = new Font("Showcard Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(47, 24);
            label2.Name = "label2";
            label2.Size = new Size(359, 46);
            label2.TabIndex = 3;
            label2.Text = "Nivel Intermedio";
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = Properties.Resources.ChatGPT_Image_5_may_2026__13_21_10;
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(-10, 80);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(467, 210);
            pictureBox2.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Indigo;
            panel2.Controls.Add(btnDesafiar);
            panel2.Controls.Add(textBox3);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(pictureBox1);
            panel2.Location = new Point(1325, 263);
            panel2.Name = "panel2";
            panel2.Size = new Size(449, 637);
            panel2.TabIndex = 1;
            // 
            // btnDesafiar
            // 
            btnDesafiar.BackColor = Color.CornflowerBlue;
            btnDesafiar.FlatAppearance.BorderColor = Color.Black;
            btnDesafiar.FlatAppearance.BorderSize = 3;
            btnDesafiar.FlatAppearance.MouseDownBackColor = Color.Lime;
            btnDesafiar.FlatAppearance.MouseOverBackColor = Color.Lime;
            btnDesafiar.FlatStyle = FlatStyle.Popup;
            btnDesafiar.Font = new Font("Showcard Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDesafiar.Location = new Point(115, 570);
            btnDesafiar.Name = "btnDesafiar";
            btnDesafiar.Size = new Size(217, 64);
            btnDesafiar.TabIndex = 6;
            btnDesafiar.Text = "Desafiar Misión";
            btnDesafiar.UseVisualStyleBackColor = false;
            btnDesafiar.Click += btnDesafiar_Click;
            // 
            // textBox3
            // 
            textBox3.BackColor = Color.Indigo;
            textBox3.BorderStyle = BorderStyle.None;
            textBox3.Font = new Font("Nirmala UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox3.ForeColor = Color.White;
            textBox3.Location = new Point(0, 286);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(446, 291);
            textBox3.TabIndex = 5;
            textBox3.Text = resources.GetString("textBox3.Text");
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.FromArgb(128, 255, 128);
            label4.BorderStyle = BorderStyle.Fixed3D;
            label4.Font = new Font("Showcard Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(79, 24);
            label4.Name = "label4";
            label4.Size = new Size(302, 46);
            label4.TabIndex = 3;
            label4.Text = "Nivel Experto";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.ChatGPT_Image_5_may_2026__13_14_43;
            pictureBox1.Location = new Point(-12, 80);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(469, 210);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // button2
            // 
            button2.BackColor = Color.CornflowerBlue;
            button2.FlatAppearance.BorderColor = Color.Black;
            button2.FlatAppearance.BorderSize = 3;
            button2.FlatAppearance.MouseDownBackColor = Color.Lime;
            button2.FlatAppearance.MouseOverBackColor = Color.Lime;
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Showcard Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(824, 1004);
            button2.Name = "button2";
            button2.Size = new Size(239, 75);
            button2.TabIndex = 6;
            button2.Text = "Volver a la calculadora";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // FormQuizz
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            BackgroundImage = Properties.Resources.space;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(1889, 1141);
            Controls.Add(button2);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(pnlLogin);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormQuizz";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CALCULADORA DE CONSUMO DE LUZ";
            WindowState = FormWindowState.Maximized;
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLogin;
        private Label label1;
        private TextBox textBox1;
        private PictureBox pictureBox1;
        private Panel panel1;
        private PictureBox pictureBox2;
        private Panel panel2;
        private PictureBox pictureBox3;
        private TextBox textBox2;
        private Label label2;
        private Label label4;
        private TextBox textBox3;
        private Button button1;
        private Button btnContinuar;
        private Button btnDesafiar;
        private Button button2;
    }
}