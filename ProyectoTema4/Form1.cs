using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using System.IO;
using System.ComponentModel;
using System.Windows.Forms;
using OfficeOpenXml;
using OfficeOpenXml.Drawing.Chart;

namespace ProyectoTema4
{
    public partial class Form1 : Form
    {
        Repositorio<IRegistroConsumo> repo = new Repositorio<IRegistroConsumo>();

        bool calculado = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnTV_Click(object sender, EventArgs e)
        {
            txtElectrodomestico.Text = cmbTV.Text;
            pnlMenu2.Visible = true;
        }
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtHoras.Text, out int horasDeUso))
                {
                    MessageBox.Show("Ingresa un número válido en horas");
                    return;
                }
                if (horasDeUso < 1 || horasDeUso > 24)
                {
                    MessageBox.Show("Por favor ingresa un número de horas válido (entre 1 y 24)");
                    return;
                }

                if (!int.TryParse(txtDias.Text, out int diasDeUso))
                {
                    MessageBox.Show("Ingresa un número válido en días");
                    return;
                }

                if (diasDeUso < 1 || diasDeUso > 7)
                {
                    MessageBox.Show("Por favor ingresa un número de días válido (entre 1 y 7)");
                    return;
                }

                Electrodomestico seleccionado = null;

                string opcion = txtElectrodomestico.Text;

                switch (opcion)
                {
                    case $"LED":
                        seleccionado = new TelevisorLED(diasDeUso, horasDeUso);
                        break;
                    case "OLED":
                        seleccionado = new TelevisorOLED(diasDeUso, horasDeUso);
                        break;
                    case "QLED":
                        seleccionado = new TelevisorQLED(diasDeUso, horasDeUso);
                        break;
                    case "PLASMA":
                        seleccionado = new TelevisorPlasma(diasDeUso, horasDeUso);
                        break;
                    case "Refrigerador Pequeño":
                        seleccionado = new RefrigeradorPequeño(diasDeUso, horasDeUso);
                        break;
                    case "Refrigerador Mediano":
                        seleccionado = new RefrigeradorMediano(diasDeUso, horasDeUso);
                        break;
                    case "Refrigerador Grande":
                        seleccionado = new RefrigeradorGrande(diasDeUso, horasDeUso);
                        break;
                    case "Mini Refrigerador":
                        seleccionado = new MiniRefrigerador(diasDeUso, horasDeUso);
                        break;
                    case "Laptop":
                        seleccionado = new Laptop(diasDeUso, horasDeUso);
                        break;
                    case "Venti personal":
                        seleccionado = new VentiladorPersonal(diasDeUso, horasDeUso);
                        break;
                    case "Venti de pie":
                        seleccionado = new VentiladorDePie(diasDeUso, horasDeUso);
                        break;
                    case "Venti de techo":
                        seleccionado = new VentiladorDeTecho(diasDeUso, horasDeUso);
                        break;
                    case "Clima de 1 Tonelada":
                        seleccionado = new ClimaUnaTonelada(diasDeUso, horasDeUso);
                        break;
                    case "Clima de 2 Toneladas":
                        seleccionado = new ClimaDosToneladas(diasDeUso, horasDeUso);
                        break;
                    case "Lavadora (5kg)":
                        seleccionado = new Lavadora(diasDeUso, horasDeUso);
                        break;
                    case "Plancha":
                        seleccionado = new Plancha(diasDeUso, horasDeUso);
                        break;
                    case "Licuadora":
                        seleccionado = new Licuadora(diasDeUso, horasDeUso);
                        break;
                    case "Microondas":
                        seleccionado = new Microondas(diasDeUso, horasDeUso);
                        break;
                    default:
                        MessageBox.Show("Selecciona un electrodoméstico válido");
                        return;
                }
                IRegistroConsumo registro = new RegistrarConsumo()
                {
                    Electrodomestico = seleccionado,
                    HorasDia = horasDeUso,
                    DiasSemana = diasDeUso
                };

                CalculadoraConsumo calc = new CalculadoraConsumo();
                double consumo = calc.CalcularTotal(registro);

                lblResultado.Text = $"{consumo:F2}";
                calculado = true;
                repo.Agregar(registro);
                MessageBox.Show($"Consumo individual: {consumo:F2} kWh");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error: " + ex.Message);
            }
        }
        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (!calculado)
            {
                MessageBox.Show("Primero debes calcular un consumo");
                return;
            }
            calculado = false;
            string electro;
            electro = txtElectrodomestico.Text + ", " + lblResultado.Text;
            txtDias.Clear();
            txtHoras.Clear();
            pnlMenu2.Visible = false;
            lblResultado.Clear();
            ElectrodomésticosAgregados.Items.Add(electro);
            txtElectrodomestico.Clear();

            cmbClima.Text = "";
            cmbLaptop.Text = "";
            cmbLavadora.Text = "";
            cmbLicuadora.Text = "";
            cmbMicro.Text = "";
            cmbPlancha.Text = "";
            cmbRefri.Text = "";
            cmbTV.Text = "";
            cmbVenti.Text = "";
        }

        private void btnRefri_Click(object sender, EventArgs e)
        {
            txtElectrodomestico.Text = cmbRefri.Text;
            pnlMenu2.Visible = true;
        }

        private void btnLapTop_Click(object sender, EventArgs e)
        {
            txtElectrodomestico.Text = cmbLaptop.Text;
            pnlMenu2.Visible = true;
        }

        private void btnVenti_Click(object sender, EventArgs e)
        {
            txtElectrodomestico.Text = cmbVenti.Text;
            pnlMenu2.Visible = true;
        }

        private void btnClima_Click(object sender, EventArgs e)
        {
            txtElectrodomestico.Text = cmbClima.Text;
            pnlMenu2.Visible = true;
        }

        private void btnLavadora_Click(object sender, EventArgs e)
        {
            txtElectrodomestico.Text = cmbLavadora.Text;
            pnlMenu2.Visible = true;
        }

        private void btnMicro_Click(object sender, EventArgs e)
        {
            txtElectrodomestico.Text = cmbMicro.Text;
            pnlMenu2.Visible = true;
        }

        private void btnPlancha_Click(object sender, EventArgs e)
        {
            txtElectrodomestico.Text = cmbPlancha.Text;
            pnlMenu2.Visible = true;
        }

        private void btnLicuadora_Click(object sender, EventArgs e)
        {
            txtElectrodomestico.Text = cmbLicuadora.Text;
            pnlMenu2.Visible = true;
        }

        private void btnTotal_Click(object sender, EventArgs e)
        {
            try
            {
                CalculadoraConsumo calc = new CalculadoraConsumo();

                double total = calc.CalcularTotal(repo.ObtenerTodos());

                TarifaCFE tarifa = new TarifaCFE();

                double precioFinal = tarifa.CalcularCosto(total);

                CalculadoraImpuestos impuestos = new CalculadoraImpuestos();

                double totalImpuestos = impuestos.CalcularTotal(precioFinal);

                MessageBox.Show($"Consumo total: {total:F2} kWh\nCosto estimado sin IVA: ${precioFinal:F2} MXN\nCosto estimado con IVA: ${totalImpuestos:F2} MXN");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al calcular el total: " + ex.Message);
            }
        }
        private void btnTerminar_Click_1(object sender, EventArgs e)
        {
            repo.Limpiar();
            MessageBox.Show("Cálculo reiniciado correctamente");
            ElectrodomésticosAgregados.Items.Clear();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (calculado)
            {
                repo.EliminarUltimo();
            }
            calculado = false;
            pnlMenu2.Visible = false;
            txtDias.Clear();
            txtHoras.Clear();
            lblResultado.Clear();
            txtElectrodomestico.Clear();

            cmbClima.Text = "";
            cmbLaptop.Text = "";
            cmbLavadora.Text = "";
            cmbLicuadora.Text = "";
            cmbMicro.Text = "";
            cmbPlancha.Text = "";
            cmbRefri.Text = "";
            cmbTV.Text = "";
            cmbVenti.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!calculado)
            {
                MessageBox.Show("Primero debes calcular el consumo", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                int horas = int.Parse(txtHoras.Text);
                int dias = int.Parse(txtDias.Text);
                double consumo = double.Parse(lblResultado.Text);
                this.Hide();
                Form2 formDesarrollo = new Form2(horas, dias, consumo);
                formDesarrollo.ShowDialog();
                this.Show();
            }
            catch (FormatException)
            {
                MessageBox.Show("Los datos no tienen un formato válido");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        private void Form1_HelpButtonClicked(object sender, System.ComponentModel.CancelEventArgs e)
        {
            string ruta = Path.Combine(Application.StartupPath, "Resources", "Instrucciones.pdf");

            if (File.Exists(ruta))
            {
                try
                {
                    Process.Start(new ProcessStartInfo()
                    {
                        FileName = ruta,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo abrir el archivo PDF.\n\nDetalle: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("No se encontró el PDF.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (repo.ObtenerTodos().Count == 0)
            {
                MessageBox.Show("No hay datos para exportar");
                return;
            }
            try
            {
                ExcelPackage.License.SetNonCommercialPersonal("TuNombre");

                string archivoTemporal = Path.Combine(Path.GetTempPath(),"ConsumoTemporal.xlsx");

                using (ExcelPackage excel = new ExcelPackage())
                {
                    var hojaGrafica =excel.Workbook.Worksheets.Add("Gráfica");

                    var hojaDatos = excel.Workbook.Worksheets.Add("Datos");


                    hojaDatos.Cells[1, 1].Value =
                        "Electrodoméstico";

                    hojaDatos.Cells[1, 2].Value =
                        "Horas por día";

                    hojaDatos.Cells[1, 3].Value =
                        "Días por semana";

                    hojaDatos.Cells[1, 4].Value =
                        "Consumo mensual";

                    int fila = 2;

                    foreach (IRegistroConsumo registro
                             in repo.ObtenerTodos())
                    {
                        hojaDatos.Cells[fila, 1].Value =
                            registro.Electrodomestico.GetType().Name;

                        hojaDatos.Cells[fila, 2].Value =
                            registro.HorasDia;

                        hojaDatos.Cells[fila, 3].Value =
                            registro.DiasSemana;

                        hojaDatos.Cells[fila, 4].Value =
                            registro.Calcular();

                        fila++;
                    }

                    int ultimaFilaElectrodomesticos = fila - 1;

                    CalculadoraConsumo calc = new CalculadoraConsumo();

                    double totalKwh = calc.CalcularTotal(repo.ObtenerTodos());

                    TarifaCFE tarifa = new TarifaCFE();

                    double totalPesos = tarifa.CalcularCosto(totalKwh);

                    fila++;

                    hojaDatos.Cells[fila, 1].Value = "TOTAL kWh";

                    hojaDatos.Cells[fila, 4].Value = totalKwh;

                    fila++;

                    hojaDatos.Cells[fila, 1].Value = "TOTAL MXN";

                    hojaDatos.Cells[fila, 4].Value = totalPesos;

                    hojaDatos.Cells[fila, 4].Style.Numberformat.Format = "$#,##0.00";

                    hojaDatos.Cells.AutoFitColumns();

                    var grafica =
                        hojaGrafica.Drawings.AddChart(
                            "GraficaConsumo",
                            eChartType.Pie);

                    grafica.Title.Text =
                        "Consumo Mensual De Electricidad";

                    grafica.SetPosition(1, 0, 1, 0);

                    grafica.SetSize(600, 400);

                    var valores = hojaDatos.Cells[2, 4, ultimaFilaElectrodomesticos, 4];

                    var categorias = hojaDatos.Cells[2, 1, ultimaFilaElectrodomesticos, 1];

                    grafica.Series.Add(valores, categorias);

                    ExcelPieChartSerie serie = (ExcelPieChartSerie)grafica.Series[0];

                    serie.DataLabel.ShowPercent = true;

                    serie.DataLabel.Position = eLabelPosition.OutEnd;

                    hojaGrafica.View.TabSelected = true;

                    FileInfo temp = new FileInfo(archivoTemporal);

                    excel.SaveAs(temp);
                }

                Process.Start(new ProcessStartInfo()
                {
                    FileName = archivoTemporal,
                    UseShellExecute = true
                });

                DialogResult resultado =
                    MessageBox.Show("¿Deseas guardar el archivo Excel?", "Guardar archivo",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    SaveFileDialog save = new SaveFileDialog();

                    save.Filter = "Archivo Excel (*.xlsx)|*.xlsx";

                    save.FileName = "ConsumoElectrico.xlsx";

                    if (save.ShowDialog()== DialogResult.OK)
                    {
                        File.Copy(archivoTemporal,save.FileName,true);

                        MessageBox.Show("Archivo guardado correctamente");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
