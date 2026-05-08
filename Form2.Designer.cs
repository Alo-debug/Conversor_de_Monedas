namespace Conversor_de_Monedas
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
            checkedListBox1 = new CheckedListBox();
            checkBoxMXN = new CheckBox();
            checkBoxCAD = new CheckBox();
            checkBoxERU = new CheckBox();
            checkBoxJPY = new CheckBox();
            btnCancelar = new Button();
            btnAceptar = new Button();
            checkBoxUSD = new CheckBox();
            SuspendLayout();
            // 
            // checkedListBox1
            // 
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Location = new Point(12, 21);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(358, 224);
            checkedListBox1.TabIndex = 1;
            // 
            // checkBoxMXN
            // 
            checkBoxMXN.AutoSize = true;
            checkBoxMXN.Location = new Point(16, 55);
            checkBoxMXN.Name = "checkBoxMXN";
            checkBoxMXN.Size = new Size(188, 24);
            checkBoxMXN.TabIndex = 2;
            checkBoxMXN.Text = "MXN - Pesos Mexicanos";
            checkBoxMXN.UseVisualStyleBackColor = true;
            // 
            // checkBoxCAD
            // 
            checkBoxCAD.AutoSize = true;
            checkBoxCAD.Location = new Point(17, 90);
            checkBoxCAD.Name = "checkBoxCAD";
            checkBoxCAD.Size = new Size(192, 24);
            checkBoxCAD.TabIndex = 3;
            checkBoxCAD.Text = "CAD - Dolar Canadiense";
            checkBoxCAD.UseVisualStyleBackColor = true;
            // 
            // checkBoxERU
            // 
            checkBoxERU.AutoSize = true;
            checkBoxERU.Location = new Point(16, 124);
            checkBoxERU.Name = "checkBoxERU";
            checkBoxERU.Size = new Size(102, 24);
            checkBoxERU.TabIndex = 4;
            checkBoxERU.Text = "ERU - Euro";
            checkBoxERU.UseVisualStyleBackColor = true;
            // 
            // checkBoxJPY
            // 
            checkBoxJPY.AutoSize = true;
            checkBoxJPY.Location = new Point(15, 155);
            checkBoxJPY.Name = "checkBoxJPY";
            checkBoxJPY.Size = new Size(145, 24);
            checkBoxJPY.TabIndex = 5;
            checkBoxJPY.Text = "JYP - Yen japonés";
            checkBoxJPY.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.PeachPuff;
            btnCancelar.Location = new Point(16, 272);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 6;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnAceptar
            // 
            btnAceptar.BackColor = Color.PeachPuff;
            btnAceptar.Location = new Point(276, 272);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(94, 29);
            btnAceptar.TabIndex = 7;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // checkBoxUSD
            // 
            checkBoxUSD.AutoSize = true;
            checkBoxUSD.Location = new Point(17, 190);
            checkBoxUSD.Name = "checkBoxUSD";
            checkBoxUSD.Size = new Size(219, 24);
            checkBoxUSD.TabIndex = 8;
            checkBoxUSD.Text = "USD - Dólar estadounidense";
            checkBoxUSD.UseVisualStyleBackColor = true;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(382, 353);
            Controls.Add(checkBoxUSD);
            Controls.Add(btnAceptar);
            Controls.Add(btnCancelar);
            Controls.Add(checkBoxJPY);
            Controls.Add(checkBoxERU);
            Controls.Add(checkBoxCAD);
            Controls.Add(checkBoxMXN);
            Controls.Add(checkedListBox1);
            Name = "Form2";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckedListBox checkedListBox1;
        private CheckBox checkBoxMXN;
        private CheckBox checkBoxCAD;
        private CheckBox checkBoxERU;
        private CheckBox checkBoxJPY;
        private Button btnCancelar;
        private Button btnAceptar;
        private CheckBox checkBoxUSD;
    }
}