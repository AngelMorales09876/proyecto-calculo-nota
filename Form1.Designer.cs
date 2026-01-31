namespace NotasEstudiante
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
            lblNota1 = new Label();
            lblNota2 = new Label();
            lblNota3 = new Label();
            lblNota4 = new Label();
            lblCompletivo = new Label();
            lblExtraordinario = new Label();
            btnCalcular = new Button();
            lblPromedio = new Label();
            lblEstadoFinal = new Label();
            lblResultadoCompletivo = new Label();
            lblResultadoExtraordinario = new Label();
            txtNota1 = new TextBox();
            txtNota2 = new TextBox();
            txtNota3 = new TextBox();
            txtNota4 = new TextBox();
            txtCompletivo = new TextBox();
            txtExtraordinario = new TextBox();
            txtPromedio = new TextBox();
            txtResultadoCompletivo = new TextBox();
            txtResultadoExtraordinario = new TextBox();
            txtEstadoFinal = new TextBox();
            btnLimpiar = new Button();
            SuspendLayout();
            // 
            // lblNota1
            // 
            lblNota1.AutoSize = true;
            lblNota1.Location = new Point(109, 37);
            lblNota1.Name = "lblNota1";
            lblNota1.Size = new Size(45, 15);
            lblNota1.TabIndex = 0;
            lblNota1.Text = "Nota 1:";
            // 
            // lblNota2
            // 
            lblNota2.AutoSize = true;
            lblNota2.Location = new Point(109, 66);
            lblNota2.Name = "lblNota2";
            lblNota2.Size = new Size(45, 15);
            lblNota2.TabIndex = 1;
            lblNota2.Text = "Nota 2:";
            // 
            // lblNota3
            // 
            lblNota3.AutoSize = true;
            lblNota3.Location = new Point(109, 95);
            lblNota3.Name = "lblNota3";
            lblNota3.Size = new Size(45, 15);
            lblNota3.TabIndex = 2;
            lblNota3.Text = "Nota 3:";
            // 
            // lblNota4
            // 
            lblNota4.AutoSize = true;
            lblNota4.Location = new Point(109, 124);
            lblNota4.Name = "lblNota4";
            lblNota4.Size = new Size(45, 15);
            lblNota4.TabIndex = 3;
            lblNota4.Text = "Nota 4:";
            // 
            // lblCompletivo
            // 
            lblCompletivo.AutoSize = true;
            lblCompletivo.Location = new Point(53, 174);
            lblCompletivo.Name = "lblCompletivo";
            lblCompletivo.Size = new Size(101, 15);
            lblCompletivo.TabIndex = 4;
            lblCompletivo.Text = "Nota Completivo:";
            // 
            // lblExtraordinario
            // 
            lblExtraordinario.AutoSize = true;
            lblExtraordinario.Location = new Point(41, 203);
            lblExtraordinario.Name = "lblExtraordinario";
            lblExtraordinario.Size = new Size(113, 15);
            lblExtraordinario.TabIndex = 5;
            lblExtraordinario.Text = "Nota Extraordinario:";
            // 
            // btnCalcular
            // 
            btnCalcular.BackColor = SystemColors.ButtonFace;
            btnCalcular.Font = new Font("Segoe UI", 12F);
            btnCalcular.Location = new Point(306, 200);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(110, 50);
            btnCalcular.TabIndex = 24;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = false;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // lblPromedio
            // 
            lblPromedio.AutoSize = true;
            lblPromedio.Location = new Point(92, 261);
            lblPromedio.Name = "lblPromedio";
            lblPromedio.Size = new Size(62, 15);
            lblPromedio.TabIndex = 8;
            lblPromedio.Text = "Promedio:";
            // 
            // lblEstadoFinal
            // 
            lblEstadoFinal.AutoSize = true;
            lblEstadoFinal.Location = new Point(109, 366);
            lblEstadoFinal.Name = "lblEstadoFinal";
            lblEstadoFinal.Size = new Size(45, 15);
            lblEstadoFinal.TabIndex = 9;
            lblEstadoFinal.Text = "Estado:";
            // 
            // lblResultadoCompletivo
            // 
            lblResultadoCompletivo.AutoSize = true;
            lblResultadoCompletivo.Location = new Point(27, 296);
            lblResultadoCompletivo.Name = "lblResultadoCompletivo";
            lblResultadoCompletivo.Size = new Size(127, 15);
            lblResultadoCompletivo.TabIndex = 11;
            lblResultadoCompletivo.Text = "Resultado Completivo:";
            // 
            // lblResultadoExtraordinario
            // 
            lblResultadoExtraordinario.AutoSize = true;
            lblResultadoExtraordinario.Location = new Point(15, 331);
            lblResultadoExtraordinario.Name = "lblResultadoExtraordinario";
            lblResultadoExtraordinario.Size = new Size(139, 15);
            lblResultadoExtraordinario.TabIndex = 12;
            lblResultadoExtraordinario.Text = "Resultado Extraordinario:";
            // 
            // txtNota1
            // 
            txtNota1.Location = new Point(160, 34);
            txtNota1.Name = "txtNota1";
            txtNota1.Size = new Size(100, 23);
            txtNota1.TabIndex = 13;
            // 
            // txtNota2
            // 
            txtNota2.Location = new Point(160, 63);
            txtNota2.Name = "txtNota2";
            txtNota2.Size = new Size(100, 23);
            txtNota2.TabIndex = 14;
            // 
            // txtNota3
            // 
            txtNota3.Location = new Point(160, 92);
            txtNota3.Name = "txtNota3";
            txtNota3.Size = new Size(100, 23);
            txtNota3.TabIndex = 15;
            // 
            // txtNota4
            // 
            txtNota4.Location = new Point(160, 121);
            txtNota4.Name = "txtNota4";
            txtNota4.Size = new Size(100, 23);
            txtNota4.TabIndex = 16;
            // 
            // txtCompletivo
            // 
            txtCompletivo.Enabled = false;
            txtCompletivo.Location = new Point(160, 171);
            txtCompletivo.Name = "txtCompletivo";
            txtCompletivo.Size = new Size(100, 23);
            txtCompletivo.TabIndex = 17;
            // 
            // txtExtraordinario
            // 
            txtExtraordinario.Enabled = false;
            txtExtraordinario.Location = new Point(160, 200);
            txtExtraordinario.Name = "txtExtraordinario";
            txtExtraordinario.Size = new Size(100, 23);
            txtExtraordinario.TabIndex = 18;
            // 
            // txtPromedio
            // 
            txtPromedio.Font = new Font("Segoe UI", 12F);
            txtPromedio.Location = new Point(160, 253);
            txtPromedio.Name = "txtPromedio";
            txtPromedio.ReadOnly = true;
            txtPromedio.Size = new Size(100, 29);
            txtPromedio.TabIndex = 19;
            // 
            // txtResultadoCompletivo
            // 
            txtResultadoCompletivo.Font = new Font("Segoe UI", 12F);
            txtResultadoCompletivo.Location = new Point(160, 288);
            txtResultadoCompletivo.Name = "txtResultadoCompletivo";
            txtResultadoCompletivo.ReadOnly = true;
            txtResultadoCompletivo.Size = new Size(100, 29);
            txtResultadoCompletivo.TabIndex = 20;
            // 
            // txtResultadoExtraordinario
            // 
            txtResultadoExtraordinario.Font = new Font("Segoe UI", 12F);
            txtResultadoExtraordinario.Location = new Point(160, 323);
            txtResultadoExtraordinario.Name = "txtResultadoExtraordinario";
            txtResultadoExtraordinario.ReadOnly = true;
            txtResultadoExtraordinario.Size = new Size(100, 29);
            txtResultadoExtraordinario.TabIndex = 21;
            // 
            // txtEstadoFinal
            // 
            txtEstadoFinal.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtEstadoFinal.Location = new Point(160, 358);
            txtEstadoFinal.Name = "txtEstadoFinal";
            txtEstadoFinal.ReadOnly = true;
            txtEstadoFinal.Size = new Size(256, 29);
            txtEstadoFinal.TabIndex = 22;
            txtEstadoFinal.TextAlign = HorizontalAlignment.Center;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(0, 0, 0, 7);
            btnLimpiar.Font = new Font("Segoe UI", 12F);
            btnLimpiar.Location = new Point(306, 121);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(110, 50);
            btnLimpiar.TabIndex = 23;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // Form1
            // 
            AcceptButton = btnCalcular;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            CancelButton = btnLimpiar;
            ClientSize = new Size(441, 414);
            Controls.Add(btnLimpiar);
            Controls.Add(txtEstadoFinal);
            Controls.Add(txtResultadoExtraordinario);
            Controls.Add(txtResultadoCompletivo);
            Controls.Add(txtPromedio);
            Controls.Add(txtExtraordinario);
            Controls.Add(txtCompletivo);
            Controls.Add(txtNota4);
            Controls.Add(txtNota3);
            Controls.Add(txtNota2);
            Controls.Add(txtNota1);
            Controls.Add(lblResultadoExtraordinario);
            Controls.Add(lblResultadoCompletivo);
            Controls.Add(lblEstadoFinal);
            Controls.Add(lblPromedio);
            Controls.Add(btnCalcular);
            Controls.Add(lblExtraordinario);
            Controls.Add(lblCompletivo);
            Controls.Add(lblNota4);
            Controls.Add(lblNota3);
            Controls.Add(lblNota2);
            Controls.Add(lblNota1);
            Name = "Form1";
            Text = "Calculo de Nota";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNota1;
        private Label lblNota2;
        private Label lblNota3;
        private Label lblNota4;
        private Label lblCompletivo;
        private Label lblExtraordinario;
        private Button btnCalcular;
        private Label lblPromedio;
        private Label lblEstadoFinal;
        private Label lblResultadoCompletivo;
        private Label lblResultadoExtraordinario;
        private TextBox txtNota1;
        private TextBox txtNota2;
        private TextBox txtNota3;
        private TextBox txtNota4;
        private TextBox txtCompletivo;
        private TextBox txtExtraordinario;
        private TextBox txtPromedio;
        private TextBox txtResultadoCompletivo;
        private TextBox txtResultadoExtraordinario;
        private TextBox txtEstadoFinal;
        private Button btnLimpiar;
    }
}
