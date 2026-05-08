using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace Conversor_de_Monedas
{
    public partial class 
        Form2 : Form
    {

        private List<string> monedasSeleccionadas = new List<string>();

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public List<string> MonedasSeleccionadas
        {
            get { return monedasSeleccionadas; }
            set { monedasSeleccionadas = value; }
        }

        public Form2(string monedaOrigen)
        {
            InitializeComponent();
            OcultarMonedaOrigen(monedaOrigen);
        }

        private void OcultarMonedaOrigen(string origen)
        {
            // Para que la moneda de origen no debe apare para convertir
            if (origen.Contains("MXN")) checkBoxMXN.Visible = false;
            if (origen.Contains("USD")) checkBoxUSD.Visible = false;
            if (origen.Contains("CAD")) checkBoxCAD.Visible = false;
            if (origen.Contains("EUR")) checkBoxERU.Visible = false;
            if (origen.Contains("JPY")) checkBoxJPY.Visible = false;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            MonedasSeleccionadas.Clear();

            // Revisamos cada CheckBox
            if (checkBoxMXN.Checked) MonedasSeleccionadas.Add("MXN-Peso mexicano");
            if (checkBoxUSD.Checked) MonedasSeleccionadas.Add("USD-Dólar estadounidense");
            if (checkBoxCAD.Checked) MonedasSeleccionadas.Add("CAD-Dólar canadiense");
            if (checkBoxERU.Checked) MonedasSeleccionadas.Add("EUR-Euro");
            if (checkBoxJPY.Checked) MonedasSeleccionadas.Add("JPY-Yen japonés");
            if (MonedasSeleccionadas.Count == 0)
            {
                MessageBox.Show("Seleccione al menos una moneda.");
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}