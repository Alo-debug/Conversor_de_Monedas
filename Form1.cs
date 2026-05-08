using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Conversor_de_Monedas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ConfigurarComboBox();
        }

        private void ConfigurarComboBox()
        {
            // Llenamos el combo con las 5 monedas solicitadas
            cmbMonedas.Items.Clear();
            cmbMonedas.Items.AddRange(new object[] {
                "USD-Dólar estadounidense",
                "MXN-Peso mexicano",
                "CAD-Dólar canadiense",
                "EUR-Euro",
                "JPY-Yen japonés"
            });
            cmbMonedas.SelectedIndex = 0;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // VALIDACIÓN no sea vacío y que sea numérico
            if (!decimal.TryParse(textMonto.Text, out decimal monto))
            {
                MessageBox.Show("Por favor, ingrese un monto numérico válido.");
                return;
            }

            if (cmbMonedas.SelectedItem == null)
            {
                MessageBox.Show("Por favor, seleccione una moneda de origen.");
                return;
            }

            string monedaOrigen = cmbMonedas.SelectedItem.ToString() ?? "";

            Form2 ventanaSeleccion = new Form2(monedaOrigen);

            if (ventanaSeleccion.ShowDialog() == DialogResult.OK)
            {

                panelConversiones.Controls.Clear();

                int yPos = 10;

                // Protegemos contra MonedasSeleccionadas nulo
                var monedasSeleccionadas = ventanaSeleccion.MonedasSeleccionadas ?? new List<string>();
                if (monedasSeleccionadas.Count == 0)
                {
                    MessageBox.Show("No se seleccionaron monedas destino.");
                    return;
                }

                for (int i = 0; i < monedasSeleccionadas.Count; i++)
                {
                    string monedaDestino = monedasSeleccionadas[i] ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(monedaDestino))
                        continue;

                    decimal tasa = ObtenerTasaCambio(monedaOrigen, monedaDestino);
                    decimal resultado = monto * tasa;

                    Label lbl = new Label();
                    lbl.Text = monedaDestino.Split('-')[0].Trim();
                    lbl.Location = new Point(10, yPos);
                    lbl.AutoSize = true;

                    TextBox txt = new TextBox();
                    txt.ReadOnly = true;
                    txt.Location = new Point(125, yPos);
                    txt.Width = 120;
                    txt.Text = ConvertirAMoneda(monedaDestino, resultado);

                    txt.BackColor = Color.Snow;

                    panelConversiones.Controls.Add(lbl);
                    panelConversiones.Controls.Add(txt);

                    yPos += 35;
                }
            }
        }

        private string ConvertirAMoneda(string moneda, decimal valor)
        {
            // Para signos de monedas
            string simbolo = "$";
            moneda = moneda ?? string.Empty;
            if (moneda.Contains("EUR")) simbolo = "€";
            if (moneda.Contains("JPY")) simbolo = "¥";

            return $"{simbolo} {valor:N2}"; // N2 aplica los dos decimales 00.00
        }

        private decimal ObtenerTasaCambio(string origen, string destino)
        {
            origen = origen ?? string.Empty;
            destino = destino ?? string.Empty;

            // Tablas para la conversión de monedas 
            if (origen.Contains("USD"))
            {
                if (destino.Contains("MXN")) return 17.38m;
                if (destino.Contains("CAD")) return 1.36m;
                if (destino.Contains("EUR")) return 0.86m;
                if (destino.Contains("JPY")) return 157.92m;
            }
            if (origen.Contains("MXN"))
            {
                if (destino.Contains("USD")) return 0.06m;
                if (destino.Contains("CAD")) return 0.08m;
                if (destino.Contains("EUR")) return 0.05m;
                if (destino.Contains("JPY")) return 9.09m;
            }
            if (origen.Contains("CAD"))
            {
                if (destino.Contains("USD")) return 0.73m;
                if (destino.Contains("MXN")) return 12.76m;
                if (destino.Contains("EUR")) return 0.63m;
                if (destino.Contains("JPY")) return 115.88m;
            }
            if (origen.Contains("EUR"))
            {
                if (destino.Contains("USD")) return 1.17m;
                if (destino.Contains("MXN")) return 20.32m;
                if (destino.Contains("CAD")) return 1.59m;
                if (destino.Contains("JPY")) return 184.66m;
            }
            if (origen.Contains("JPY"))
            {
                if (destino.Contains("USD")) return 0.0063m;
                if (destino.Contains("MXN")) return 0.1101m;
                if (destino.Contains("CAD")) return 0.0086m;
                if (destino.Contains("EUR")) return 0.0054m;
            }

            return 1.0m;
        }
    }
}