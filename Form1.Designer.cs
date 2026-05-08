namespace Conversor_de_Monedas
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
            cmbMonedas = new ComboBox();
            textMonto = new TextBox();
            btnCalcular = new Button();
            labelMoneda = new Label();
            labelMonto = new Label();
            PanelConversioness = new GroupBox();
            panelConversiones = new Panel();
            PanelConversioness.SuspendLayout();
            SuspendLayout();
            // 
            // cmbMonedas
            // 
            cmbMonedas.FormattingEnabled = true;
            cmbMonedas.Location = new Point(12, 26);
            cmbMonedas.Name = "cmbMonedas";
            cmbMonedas.Size = new Size(208, 28);
            cmbMonedas.TabIndex = 0;
            // 
            // textMonto
            // 
            textMonto.Location = new Point(226, 27);
            textMonto.Name = "textMonto";
            textMonto.Size = new Size(150, 27);
            textMonto.TabIndex = 1;
            textMonto.TextChanged += txtMonto;
            // 
            // btnCalcular
            // 
            btnCalcular.BackColor = Color.Wheat;
            btnCalcular.Location = new Point(226, 73);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(94, 29);
            btnCalcular.TabIndex = 2;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = false;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // labelMoneda
            // 
            labelMoneda.AutoSize = true;
            labelMoneda.Location = new Point(14, 3);
            labelMoneda.Name = "labelMoneda";
            labelMoneda.Size = new Size(64, 20);
            labelMoneda.TabIndex = 4;
            labelMoneda.Text = "Moneda";
            // 
            // labelMonto
            // 
            labelMonto.AutoSize = true;
            labelMonto.Location = new Point(222, 3);
            labelMonto.Name = "labelMonto";
            labelMonto.Size = new Size(53, 20);
            labelMonto.TabIndex = 5;
            labelMonto.Text = "Monto";
            // 
            // PanelConversioness
            // 
            PanelConversioness.Controls.Add(panelConversiones);
            PanelConversioness.Location = new Point(13, 108);
            PanelConversioness.Name = "PanelConversioness";
            PanelConversioness.Size = new Size(363, 333);
            PanelConversioness.TabIndex = 6;
            PanelConversioness.TabStop = false;
            PanelConversioness.Text = "Conversiones";
            // 
            // panelConversiones
            // 
            panelConversiones.Location = new Point(17, 38);
            panelConversiones.Name = "panelConversiones";
            panelConversiones.Size = new Size(328, 254);
            panelConversiones.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 453);
            Controls.Add(PanelConversioness);
            Controls.Add(labelMonto);
            Controls.Add(labelMoneda);
            Controls.Add(btnCalcular);
            Controls.Add(textMonto);
            Controls.Add(cmbMonedas);
            Name = "Form1";
            Text = "Form1";
            PanelConversioness.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private void txtMonto(object sender, EventArgs e)
        {
           
        }

        #endregion

        private ComboBox cmbMonedas;
        private TextBox textMonto;
        private Button btnCalcular;
        private Label labelMoneda;
        private Label labelMonto;
        private GroupBox PanelConversioness;
        private Panel panelConversiones;
    }
}
