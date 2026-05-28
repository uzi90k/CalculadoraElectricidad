namespace ProyectoTema4
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lblTitulo = new Label();
            cmbTV = new ComboBox();
            lblTV = new Label();
            lblRefri = new Label();
            cmbRefri = new ComboBox();
            btnTV = new Button();
            btnRefri = new Button();
            btnLapTop = new Button();
            lblLap = new Label();
            cmbLaptop = new ComboBox();
            btnVenti = new Button();
            cmbVenti = new ComboBox();
            lblVenti = new Label();
            btnClima = new Button();
            lblClima = new Label();
            cmbClima = new ComboBox();
            btnLavadora = new Button();
            lblLavadora = new Label();
            cmbLavadora = new ComboBox();
            btnMicro = new Button();
            cmbMicro = new ComboBox();
            lblMicro = new Label();
            btnPlancha = new Button();
            btnLicuadora = new Button();
            cmbPlancha = new ComboBox();
            cmbLicuadora = new ComboBox();
            lblPlancha = new Label();
            lblLicuadora = new Label();
            label1 = new Label();
            pnlMenu2 = new Panel();
            button1 = new Button();
            btnCancelar = new Button();
            btnBorrar = new Button();
            btnCalcular = new Button();
            label4 = new Label();
            txtElectrodomestico = new TextBox();
            lblResultado = new TextBox();
            label3 = new Label();
            txtDias = new TextBox();
            label2 = new Label();
            txtHoras = new TextBox();
            ElectrodomésticosAgregados = new ListBox();
            btnTotal = new Button();
            btnTerminar = new Button();
            btnExportar = new Button();
            pnlMenu2.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Microsoft YaHei", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(616, 102);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(700, 46);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Calculadora de consumo de luz";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbTV
            // 
            cmbTV.Font = new Font("Microsoft YaHei", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbTV.FormattingEnabled = true;
            cmbTV.Items.AddRange(new object[] { "LED", "OLED", "QLED", "PLASMA" });
            cmbTV.Location = new Point(633, 171);
            cmbTV.Name = "cmbTV";
            cmbTV.Size = new Size(196, 32);
            cmbTV.TabIndex = 1;
            // 
            // lblTV
            // 
            lblTV.AutoSize = true;
            lblTV.BackColor = Color.Transparent;
            lblTV.Font = new Font("Microsoft YaHei", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTV.ForeColor = Color.White;
            lblTV.Location = new Point(656, 381);
            lblTV.Name = "lblTV";
            lblTV.Size = new Size(118, 30);
            lblTV.TabIndex = 3;
            lblTV.Text = "Televisión";
            // 
            // lblRefri
            // 
            lblRefri.AutoSize = true;
            lblRefri.BackColor = Color.Transparent;
            lblRefri.Font = new Font("Microsoft YaHei", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRefri.ForeColor = Color.White;
            lblRefri.Location = new Point(878, 378);
            lblRefri.Name = "lblRefri";
            lblRefri.Size = new Size(143, 30);
            lblRefri.TabIndex = 5;
            lblRefri.Text = "Refrigerador";
            // 
            // cmbRefri
            // 
            cmbRefri.Font = new Font("Microsoft YaHei", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbRefri.FormattingEnabled = true;
            cmbRefri.Items.AddRange(new object[] { "Refrigerador Pequeño", "Refrigerador Mediano", "Refrigerador Grande", "Mini Refrigerador" });
            cmbRefri.Location = new Point(860, 171);
            cmbRefri.Name = "cmbRefri";
            cmbRefri.Size = new Size(196, 32);
            cmbRefri.TabIndex = 6;
            // 
            // btnTV
            // 
            btnTV.BackgroundImage = Properties.Resources._1496676738_rounded_high_ultra_colour05_television_84626;
            btnTV.BackgroundImageLayout = ImageLayout.Zoom;
            btnTV.ImageAlign = ContentAlignment.TopCenter;
            btnTV.Location = new Point(632, 210);
            btnTV.Name = "btnTV";
            btnTV.Size = new Size(197, 168);
            btnTV.TabIndex = 7;
            btnTV.UseVisualStyleBackColor = true;
            btnTV.Click += btnTV_Click;
            // 
            // btnRefri
            // 
            btnRefri.BackgroundImage = Properties.Resources.refri;
            btnRefri.BackgroundImageLayout = ImageLayout.Zoom;
            btnRefri.ImageAlign = ContentAlignment.TopCenter;
            btnRefri.Location = new Point(860, 210);
            btnRefri.Name = "btnRefri";
            btnRefri.Size = new Size(196, 168);
            btnRefri.TabIndex = 8;
            btnRefri.UseVisualStyleBackColor = true;
            btnRefri.Click += btnRefri_Click;
            // 
            // btnLapTop
            // 
            btnLapTop.BackgroundImage = Properties.Resources.laptop;
            btnLapTop.BackgroundImageLayout = ImageLayout.Zoom;
            btnLapTop.ImageAlign = ContentAlignment.TopCenter;
            btnLapTop.Location = new Point(1095, 210);
            btnLapTop.Name = "btnLapTop";
            btnLapTop.Size = new Size(196, 168);
            btnLapTop.TabIndex = 9;
            btnLapTop.UseVisualStyleBackColor = true;
            btnLapTop.Click += btnLapTop_Click;
            // 
            // lblLap
            // 
            lblLap.AutoSize = true;
            lblLap.BackColor = Color.Transparent;
            lblLap.Font = new Font("Microsoft YaHei", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLap.ForeColor = Color.White;
            lblLap.Location = new Point(1145, 381);
            lblLap.Name = "lblLap";
            lblLap.Size = new Size(86, 30);
            lblLap.TabIndex = 10;
            lblLap.Text = "Laptop";
            // 
            // cmbLaptop
            // 
            cmbLaptop.Font = new Font("Microsoft YaHei", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbLaptop.FormattingEnabled = true;
            cmbLaptop.Items.AddRange(new object[] { "Laptop" });
            cmbLaptop.Location = new Point(1095, 171);
            cmbLaptop.Name = "cmbLaptop";
            cmbLaptop.Size = new Size(196, 32);
            cmbLaptop.TabIndex = 11;
            // 
            // btnVenti
            // 
            btnVenti.BackgroundImage = Properties.Resources.venti;
            btnVenti.BackgroundImageLayout = ImageLayout.Zoom;
            btnVenti.ImageAlign = ContentAlignment.TopCenter;
            btnVenti.Location = new Point(632, 486);
            btnVenti.Name = "btnVenti";
            btnVenti.Size = new Size(197, 168);
            btnVenti.TabIndex = 12;
            btnVenti.UseVisualStyleBackColor = true;
            btnVenti.Click += btnVenti_Click;
            // 
            // cmbVenti
            // 
            cmbVenti.Font = new Font("Microsoft YaHei", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbVenti.FormattingEnabled = true;
            cmbVenti.Items.AddRange(new object[] { "Venti personal", "Venti de pie", "Venti de techo" });
            cmbVenti.Location = new Point(632, 432);
            cmbVenti.Name = "cmbVenti";
            cmbVenti.Size = new Size(197, 32);
            cmbVenti.TabIndex = 13;
            // 
            // lblVenti
            // 
            lblVenti.AutoSize = true;
            lblVenti.BackColor = Color.Transparent;
            lblVenti.Font = new Font("Microsoft YaHei", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVenti.ForeColor = Color.White;
            lblVenti.Location = new Point(664, 657);
            lblVenti.Name = "lblVenti";
            lblVenti.Size = new Size(132, 31);
            lblVenti.TabIndex = 14;
            lblVenti.Text = "Ventilador";
            // 
            // btnClima
            // 
            btnClima.BackgroundImage = Properties.Resources.clima;
            btnClima.BackgroundImageLayout = ImageLayout.Zoom;
            btnClima.ImageAlign = ContentAlignment.TopCenter;
            btnClima.Location = new Point(860, 486);
            btnClima.Name = "btnClima";
            btnClima.Size = new Size(196, 168);
            btnClima.TabIndex = 15;
            btnClima.UseVisualStyleBackColor = true;
            btnClima.Click += btnClima_Click;
            // 
            // lblClima
            // 
            lblClima.BackColor = Color.Transparent;
            lblClima.Font = new Font("Microsoft YaHei", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblClima.ForeColor = Color.White;
            lblClima.Location = new Point(913, 657);
            lblClima.Name = "lblClima";
            lblClima.Size = new Size(86, 36);
            lblClima.TabIndex = 16;
            lblClima.Text = "Clima";
            // 
            // cmbClima
            // 
            cmbClima.Font = new Font("Microsoft YaHei", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbClima.FormattingEnabled = true;
            cmbClima.Items.AddRange(new object[] { "Clima de 1 Tonelada", "Clima de 2 Toneladas" });
            cmbClima.Location = new Point(860, 432);
            cmbClima.Name = "cmbClima";
            cmbClima.Size = new Size(196, 32);
            cmbClima.TabIndex = 17;
            // 
            // btnLavadora
            // 
            btnLavadora.BackgroundImage = Properties.Resources.lavadora;
            btnLavadora.BackgroundImageLayout = ImageLayout.Zoom;
            btnLavadora.ImageAlign = ContentAlignment.TopCenter;
            btnLavadora.Location = new Point(1086, 486);
            btnLavadora.Name = "btnLavadora";
            btnLavadora.Size = new Size(205, 168);
            btnLavadora.TabIndex = 18;
            btnLavadora.UseVisualStyleBackColor = true;
            btnLavadora.Click += btnLavadora_Click;
            // 
            // lblLavadora
            // 
            lblLavadora.BackColor = Color.Transparent;
            lblLavadora.Font = new Font("Microsoft YaHei", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLavadora.ForeColor = Color.White;
            lblLavadora.Location = new Point(1130, 670);
            lblLavadora.Name = "lblLavadora";
            lblLavadora.Size = new Size(111, 36);
            lblLavadora.TabIndex = 19;
            lblLavadora.Text = "Lavadora";
            // 
            // cmbLavadora
            // 
            cmbLavadora.Font = new Font("Microsoft YaHei", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbLavadora.FormattingEnabled = true;
            cmbLavadora.Items.AddRange(new object[] { "Lavadora (5kg)" });
            cmbLavadora.Location = new Point(1086, 432);
            cmbLavadora.Name = "cmbLavadora";
            cmbLavadora.Size = new Size(205, 32);
            cmbLavadora.TabIndex = 20;
            // 
            // btnMicro
            // 
            btnMicro.BackgroundImage = Properties.Resources.micro;
            btnMicro.BackgroundImageLayout = ImageLayout.Zoom;
            btnMicro.ImageAlign = ContentAlignment.TopCenter;
            btnMicro.Location = new Point(633, 763);
            btnMicro.Name = "btnMicro";
            btnMicro.Size = new Size(196, 168);
            btnMicro.TabIndex = 21;
            btnMicro.UseVisualStyleBackColor = true;
            btnMicro.Click += btnMicro_Click;
            // 
            // cmbMicro
            // 
            cmbMicro.Font = new Font("Microsoft YaHei", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbMicro.FormattingEnabled = true;
            cmbMicro.Items.AddRange(new object[] { "Microondas" });
            cmbMicro.Location = new Point(632, 718);
            cmbMicro.Name = "cmbMicro";
            cmbMicro.Size = new Size(197, 32);
            cmbMicro.TabIndex = 22;
            // 
            // lblMicro
            // 
            lblMicro.AutoSize = true;
            lblMicro.BackColor = Color.Transparent;
            lblMicro.Font = new Font("Microsoft YaHei", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMicro.ForeColor = Color.White;
            lblMicro.Location = new Point(656, 946);
            lblMicro.Name = "lblMicro";
            lblMicro.Size = new Size(138, 30);
            lblMicro.TabIndex = 23;
            lblMicro.Text = "Microondas";
            // 
            // btnPlancha
            // 
            btnPlancha.BackgroundImage = Properties.Resources.plancha;
            btnPlancha.BackgroundImageLayout = ImageLayout.Zoom;
            btnPlancha.ImageAlign = ContentAlignment.TopCenter;
            btnPlancha.Location = new Point(860, 765);
            btnPlancha.Name = "btnPlancha";
            btnPlancha.Size = new Size(196, 166);
            btnPlancha.TabIndex = 24;
            btnPlancha.UseVisualStyleBackColor = true;
            btnPlancha.Click += btnPlancha_Click;
            // 
            // btnLicuadora
            // 
            btnLicuadora.BackgroundImage = Properties.Resources.licuadora;
            btnLicuadora.BackgroundImageLayout = ImageLayout.Zoom;
            btnLicuadora.ImageAlign = ContentAlignment.TopCenter;
            btnLicuadora.Location = new Point(1086, 765);
            btnLicuadora.Name = "btnLicuadora";
            btnLicuadora.Size = new Size(205, 166);
            btnLicuadora.TabIndex = 25;
            btnLicuadora.UseVisualStyleBackColor = true;
            btnLicuadora.Click += btnLicuadora_Click;
            // 
            // cmbPlancha
            // 
            cmbPlancha.Font = new Font("Microsoft YaHei", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbPlancha.FormattingEnabled = true;
            cmbPlancha.Items.AddRange(new object[] { "Plancha" });
            cmbPlancha.Location = new Point(860, 717);
            cmbPlancha.Name = "cmbPlancha";
            cmbPlancha.Size = new Size(196, 32);
            cmbPlancha.TabIndex = 26;
            // 
            // cmbLicuadora
            // 
            cmbLicuadora.Font = new Font("Microsoft YaHei", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbLicuadora.FormattingEnabled = true;
            cmbLicuadora.Items.AddRange(new object[] { "Licuadora" });
            cmbLicuadora.Location = new Point(1086, 717);
            cmbLicuadora.Name = "cmbLicuadora";
            cmbLicuadora.Size = new Size(205, 32);
            cmbLicuadora.TabIndex = 27;
            // 
            // lblPlancha
            // 
            lblPlancha.AutoSize = true;
            lblPlancha.BackColor = Color.Transparent;
            lblPlancha.Font = new Font("Microsoft YaHei", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPlancha.ForeColor = Color.White;
            lblPlancha.Location = new Point(913, 946);
            lblPlancha.Name = "lblPlancha";
            lblPlancha.Size = new Size(95, 30);
            lblPlancha.TabIndex = 28;
            lblPlancha.Text = "Plancha";
            // 
            // lblLicuadora
            // 
            lblLicuadora.AutoSize = true;
            lblLicuadora.BackColor = Color.Transparent;
            lblLicuadora.Font = new Font("Microsoft YaHei", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLicuadora.ForeColor = Color.White;
            lblLicuadora.Location = new Point(1130, 946);
            lblLicuadora.Name = "lblLicuadora";
            lblLicuadora.Size = new Size(115, 30);
            lblLicuadora.TabIndex = 29;
            lblLicuadora.Text = "Licuadora";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft YaHei", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(75, 160);
            label1.Name = "label1";
            label1.Size = new Size(241, 27);
            label1.TabIndex = 31;
            label1.Text = "¿Cuántas horas por día?";
            // 
            // pnlMenu2
            // 
            pnlMenu2.BackColor = Color.Indigo;
            pnlMenu2.Controls.Add(button1);
            pnlMenu2.Controls.Add(btnCancelar);
            pnlMenu2.Controls.Add(btnBorrar);
            pnlMenu2.Controls.Add(btnCalcular);
            pnlMenu2.Controls.Add(label4);
            pnlMenu2.Controls.Add(txtElectrodomestico);
            pnlMenu2.Controls.Add(lblResultado);
            pnlMenu2.Controls.Add(label3);
            pnlMenu2.Controls.Add(txtDias);
            pnlMenu2.Controls.Add(label2);
            pnlMenu2.Controls.Add(txtHoras);
            pnlMenu2.Controls.Add(label1);
            pnlMenu2.Location = new Point(761, 193);
            pnlMenu2.Name = "pnlMenu2";
            pnlMenu2.Size = new Size(417, 684);
            pnlMenu2.TabIndex = 32;
            pnlMenu2.Visible = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(192, 255, 255);
            button1.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(127, 599);
            button1.Name = "button1";
            button1.Size = new Size(160, 65);
            button1.TabIndex = 45;
            button1.Text = "Mostrar desarrollo";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(192, 255, 255);
            btnCancelar.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Location = new Point(151, 392);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(122, 34);
            btnCancelar.TabIndex = 44;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnBorrar
            // 
            btnBorrar.BackColor = Color.FromArgb(192, 255, 255);
            btnBorrar.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBorrar.Location = new Point(277, 392);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(112, 34);
            btnBorrar.TabIndex = 43;
            btnBorrar.Text = "Agregar";
            btnBorrar.UseVisualStyleBackColor = false;
            btnBorrar.Click += btnBorrar_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.BackColor = Color.FromArgb(192, 255, 255);
            btnCalcular.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCalcular.Location = new Point(20, 392);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(125, 34);
            btnCalcular.TabIndex = 42;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = false;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft YaHei", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(56, 34);
            label4.Name = "label4";
            label4.Size = new Size(311, 27);
            label4.TabIndex = 41;
            label4.Text = "Electrodoméstico seleccionado:";
            // 
            // txtElectrodomestico
            // 
            txtElectrodomestico.BackColor = Color.FromArgb(192, 255, 255);
            txtElectrodomestico.Font = new Font("Microsoft YaHei", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtElectrodomestico.Location = new Point(87, 83);
            txtElectrodomestico.Multiline = true;
            txtElectrodomestico.Name = "txtElectrodomestico";
            txtElectrodomestico.ReadOnly = true;
            txtElectrodomestico.Size = new Size(224, 74);
            txtElectrodomestico.TabIndex = 37;
            // 
            // lblResultado
            // 
            lblResultado.BackColor = Color.FromArgb(192, 255, 255);
            lblResultado.Font = new Font("Microsoft YaHei", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResultado.Location = new Point(123, 484);
            lblResultado.Multiline = true;
            lblResultado.Name = "lblResultado";
            lblResultado.ReadOnly = true;
            lblResultado.Size = new Size(167, 95);
            lblResultado.TabIndex = 36;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft YaHei", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(151, 436);
            label3.Name = "label3";
            label3.Size = new Size(103, 27);
            label3.TabIndex = 35;
            label3.Text = "kWh/mes";
            // 
            // txtDias
            // 
            txtDias.BackColor = Color.FromArgb(192, 255, 255);
            txtDias.Font = new Font("Microsoft YaHei", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDias.Location = new Point(123, 317);
            txtDias.Multiline = true;
            txtDias.Name = "txtDias";
            txtDias.Size = new Size(167, 46);
            txtDias.TabIndex = 34;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft YaHei", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(66, 268);
            label2.Name = "label2";
            label2.Size = new Size(271, 27);
            label2.TabIndex = 33;
            label2.Text = "¿Cuántos días a la semana?";
            // 
            // txtHoras
            // 
            txtHoras.BackColor = Color.FromArgb(192, 255, 255);
            txtHoras.Font = new Font("Microsoft YaHei", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHoras.Location = new Point(123, 206);
            txtHoras.Multiline = true;
            txtHoras.Name = "txtHoras";
            txtHoras.Size = new Size(167, 46);
            txtHoras.TabIndex = 32;
            // 
            // ElectrodomésticosAgregados
            // 
            ElectrodomésticosAgregados.BackColor = Color.Indigo;
            ElectrodomésticosAgregados.Font = new Font("Microsoft YaHei", 10F, FontStyle.Italic, GraphicsUnit.Point, 0);
            ElectrodomésticosAgregados.ForeColor = Color.White;
            ElectrodomésticosAgregados.FormattingEnabled = true;
            ElectrodomésticosAgregados.Location = new Point(656, 1006);
            ElectrodomésticosAgregados.Name = "ElectrodomésticosAgregados";
            ElectrodomésticosAgregados.ScrollAlwaysVisible = true;
            ElectrodomésticosAgregados.Size = new Size(585, 112);
            ElectrodomésticosAgregados.TabIndex = 39;
            // 
            // btnTotal
            // 
            btnTotal.BackColor = Color.FromArgb(192, 255, 255);
            btnTotal.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTotal.Location = new Point(1320, 456);
            btnTotal.Name = "btnTotal";
            btnTotal.Size = new Size(139, 92);
            btnTotal.TabIndex = 44;
            btnTotal.Text = "Consumo Total";
            btnTotal.UseVisualStyleBackColor = false;
            btnTotal.Click += btnTotal_Click;
            // 
            // btnTerminar
            // 
            btnTerminar.BackColor = Color.FromArgb(192, 255, 255);
            btnTerminar.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTerminar.Location = new Point(1320, 338);
            btnTerminar.Name = "btnTerminar";
            btnTerminar.Size = new Size(139, 92);
            btnTerminar.TabIndex = 44;
            btnTerminar.Text = "Terminar Calculo";
            btnTerminar.UseVisualStyleBackColor = false;
            btnTerminar.Click += btnTerminar_Click_1;
            // 
            // btnExportar
            // 
            btnExportar.BackColor = Color.FromArgb(192, 255, 255);
            btnExportar.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportar.Location = new Point(1320, 572);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(139, 92);
            btnExportar.TabIndex = 45;
            btnExportar.Text = "Ver Grafica";
            btnExportar.UseVisualStyleBackColor = false;
            btnExportar.Click += btnExportar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            BackgroundImage = Properties.Resources.space;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1878, 1144);
            Controls.Add(btnExportar);
            Controls.Add(btnTerminar);
            Controls.Add(btnTotal);
            Controls.Add(ElectrodomésticosAgregados);
            Controls.Add(pnlMenu2);
            Controls.Add(lblLicuadora);
            Controls.Add(lblPlancha);
            Controls.Add(cmbLicuadora);
            Controls.Add(cmbPlancha);
            Controls.Add(btnLicuadora);
            Controls.Add(btnPlancha);
            Controls.Add(lblMicro);
            Controls.Add(cmbMicro);
            Controls.Add(btnMicro);
            Controls.Add(cmbLavadora);
            Controls.Add(lblLavadora);
            Controls.Add(btnLavadora);
            Controls.Add(cmbClima);
            Controls.Add(lblClima);
            Controls.Add(btnClima);
            Controls.Add(lblVenti);
            Controls.Add(cmbVenti);
            Controls.Add(btnVenti);
            Controls.Add(cmbLaptop);
            Controls.Add(lblLap);
            Controls.Add(btnLapTop);
            Controls.Add(btnRefri);
            Controls.Add(btnTV);
            Controls.Add(cmbRefri);
            Controls.Add(lblRefri);
            Controls.Add(lblTV);
            Controls.Add(cmbTV);
            Controls.Add(lblTitulo);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            HelpButton = true;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CALCULADORA DE CONSUMO DE LUZ";
            WindowState = FormWindowState.Maximized;
            HelpButtonClicked += Form1_HelpButtonClicked;
            FormClosed += Form1_FormClosed;
            Load += Form1_Load;
            pnlMenu2.ResumeLayout(false);
            pnlMenu2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private ComboBox cmbTV;
        private Label lblTV;
        private Label lblRefri;
        private ComboBox cmbRefri;
        private Button btnTV;
        private Button btnRefri;
        private Button btnLapTop;
        private Label lblLap;
        private ComboBox cmbLaptop;
        private Button btnVenti;
        private ComboBox cmbVenti;
        private Label lblVenti;
        private Button btnClima;
        private Label lblClima;
        private ComboBox cmbClima;
        private Button btnLavadora;
        private Label lblLavadora;
        private ComboBox cmbLavadora;
        private Button btnMicro;
        private ComboBox cmbMicro;
        private Label lblMicro;
        private Button btnPlancha;
        private Button btnLicuadora;
        private ComboBox cmbPlancha;
        private ComboBox cmbLicuadora;
        private Label lblPlancha;
        private Label lblLicuadora;
        private Label label1;
        private Panel pnlMenu2;
        private TextBox lblResultado;
        private Label label3;
        private TextBox txtDias;
        private Label label2;
        private TextBox txtHoras;
        private TextBox txtElectrodomestico;
        private ListBox ElectrodomésticosAgregados;
        private Label label4;
        private Button btnCalcular;
        private Button btnBorrar;
        private Button btnTotal;
        private Button btnTerminar;
        private Button btnCancelar;
        private Button button1;
        private Button btnExportar;
    }
}
