namespace ProyectoTema4
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            txtExplicacion = new TextBox();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // txtExplicacion
            // 
            txtExplicacion.BackColor = Color.Indigo;
            txtExplicacion.Font = new Font("Microsoft YaHei", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtExplicacion.ForeColor = Color.Gainsboro;
            txtExplicacion.Location = new Point(178, 123);
            txtExplicacion.Multiline = true;
            txtExplicacion.Name = "txtExplicacion";
            txtExplicacion.ScrollBars = ScrollBars.Vertical;
            txtExplicacion.Size = new Size(576, 480);
            txtExplicacion.TabIndex = 0;
            txtExplicacion.Text = "Presiona cualquier tecla para ver el desarrollo";
            txtExplicacion.TextChanged += textBox1_TextChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(128, 255, 255);
            button1.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(273, 628);
            button1.Name = "button1";
            button1.Size = new Size(208, 68);
            button1.TabIndex = 1;
            button1.Text = "Iniciar Quizz";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(128, 255, 255);
            button2.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.Black;
            button2.Location = new Point(513, 628);
            button2.Name = "button2";
            button2.Size = new Size(119, 68);
            button2.TabIndex = 2;
            button2.Text = "Volver";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Violet;
            BackgroundImage = Properties.Resources.space;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(923, 736);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtExplicacion);
            ForeColor = SystemColors.ControlDarkDark;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "¡Tu tambien puedes hacerlo!";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtExplicacion;
        private Button button1;
        private Button button2;
    }
}