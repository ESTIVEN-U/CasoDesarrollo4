namespace CasoDesarrollo4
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
            label10 = new Label();
            lvFacturas = new ListView();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            columnHeader7 = new ColumnHeader();
            btnCancelar = new Button();
            btnRegistrar = new Button();
            txtFechaFact = new TextBox();
            txtMontoFact = new TextBox();
            txtNumFact = new TextBox();
            textBox1 = new TextBox();
            lblFecha = new Label();
            Fecha = new Label();
            lblComision = new Label();
            lblTotalSub = new Label();
            lblTotalFact = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(588, 82);
            label10.Name = "label10";
            label10.Size = new Size(44, 15);
            label10.TabIndex = 43;
            label10.Text = "label10";
            // 
            // lvFacturas
            // 
            lvFacturas.Columns.AddRange(new ColumnHeader[] { columnHeader4, columnHeader5, columnHeader6, columnHeader7 });
            lvFacturas.FullRowSelect = true;
            lvFacturas.GridLines = true;
            lvFacturas.Location = new Point(92, 183);
            lvFacturas.Margin = new Padding(3, 2, 3, 2);
            lvFacturas.Name = "lvFacturas";
            lvFacturas.Size = new Size(630, 128);
            lvFacturas.TabIndex = 42;
            lvFacturas.UseCompatibleStateImageBehavior = false;
            lvFacturas.View = View.Details;
            lvFacturas.SelectedIndexChanged += lvFacturas_SelectedIndexChanged;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "";
            columnHeader4.Width = 0;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "NUM FACTURA";
            columnHeader5.TextAlign = HorizontalAlignment.Center;
            columnHeader5.Width = 250;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "FECHA DE FACTURACION";
            columnHeader6.TextAlign = HorizontalAlignment.Center;
            columnHeader6.Width = 250;
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "MONTO FACTURADO";
            columnHeader7.TextAlign = HorizontalAlignment.Center;
            columnHeader7.Width = 250;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(588, 146);
            btnCancelar.Margin = new Padding(3, 2, 3, 2);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 33);
            btnCancelar.TabIndex = 41;
            btnCancelar.Text = "CANCELAR";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(489, 146);
            btnRegistrar.Margin = new Padding(3, 2, 3, 2);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(94, 33);
            btnRegistrar.TabIndex = 40;
            btnRegistrar.Text = "REGISTRAR";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // txtFechaFact
            // 
            txtFechaFact.Location = new Point(473, 109);
            txtFechaFact.Margin = new Padding(3, 2, 3, 2);
            txtFechaFact.Name = "txtFechaFact";
            txtFechaFact.Size = new Size(110, 23);
            txtFechaFact.TabIndex = 39;
            // 
            // txtMontoFact
            // 
            txtMontoFact.Location = new Point(192, 140);
            txtMontoFact.Margin = new Padding(3, 2, 3, 2);
            txtMontoFact.Name = "txtMontoFact";
            txtMontoFact.Size = new Size(190, 23);
            txtMontoFact.TabIndex = 38;
            // 
            // txtNumFact
            // 
            txtNumFact.Location = new Point(192, 109);
            txtNumFact.Margin = new Padding(3, 2, 3, 2);
            txtNumFact.Name = "txtNumFact";
            txtNumFact.Size = new Size(190, 23);
            txtNumFact.TabIndex = 37;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(192, 76);
            textBox1.Margin = new Padding(3, 2, 3, 2);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(254, 23);
            textBox1.TabIndex = 36;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(607, 82);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(0, 15);
            lblFecha.TabIndex = 35;
            // 
            // Fecha
            // 
            Fecha.AutoSize = true;
            Fecha.Location = new Point(542, 82);
            Fecha.Name = "Fecha";
            Fecha.Size = new Size(38, 15);
            Fecha.TabIndex = 34;
            Fecha.Text = "Fecha";
            // 
            // lblComision
            // 
            lblComision.AutoSize = true;
            lblComision.Location = new Point(579, 390);
            lblComision.Name = "lblComision";
            lblComision.Size = new Size(0, 15);
            lblComision.TabIndex = 33;
            // 
            // lblTotalSub
            // 
            lblTotalSub.AutoSize = true;
            lblTotalSub.Location = new Point(369, 390);
            lblTotalSub.Name = "lblTotalSub";
            lblTotalSub.Size = new Size(0, 15);
            lblTotalSub.TabIndex = 32;
            // 
            // lblTotalFact
            // 
            lblTotalFact.AutoSize = true;
            lblTotalFact.Location = new Point(169, 390);
            lblTotalFact.Name = "lblTotalFact";
            lblTotalFact.Size = new Size(0, 15);
            lblTotalFact.TabIndex = 31;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(386, 111);
            label9.Name = "label9";
            label9.Size = new Size(77, 15);
            label9.TabIndex = 30;
            label9.Text = "FECHA FACT.";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(542, 364);
            label8.Name = "label8";
            label8.Size = new Size(126, 15);
            label8.TabIndex = 29;
            label8.Text = "COMISION ASIGNADA";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(347, 364);
            label7.Name = "label7";
            label7.Size = new Size(94, 15);
            label7.TabIndex = 28;
            label7.Text = "TOTAL SUBTOTAL";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(143, 364);
            label6.Name = "label6";
            label6.Size = new Size(98, 15);
            label6.TabIndex = 27;
            label6.Text = "TOTAL FACTURAS";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(180, 322);
            label5.Name = "label5";
            label5.Size = new Size(370, 15);
            label5.TabIndex = 26;
            label5.Text = "MONTO ASIGNADOS AL VENDEDOR POR EL REGISTRO DE FACTURAS";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(92, 146);
            label4.Name = "label4";
            label4.Size = new Size(80, 15);
            label4.TabIndex = 25;
            label4.Text = "MONTO FACT";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(92, 114);
            label3.Name = "label3";
            label3.Size = new Size(74, 15);
            label3.TabIndex = 24;
            label3.Text = "N° FACTURA";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(92, 76);
            label2.Name = "label2";
            label2.Size = new Size(67, 15);
            label2.TabIndex = 23;
            label2.Text = "VENDEDOR";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(267, 30);
            label1.Name = "label1";
            label1.Size = new Size(232, 15);
            label1.TabIndex = 22;
            label1.Text = "CONTROL DE FACTURAS DE VENDEDORES ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(128, 255, 128);
            ClientSize = new Size(815, 436);
            Controls.Add(label10);
            Controls.Add(lvFacturas);
            Controls.Add(btnCancelar);
            Controls.Add(btnRegistrar);
            Controls.Add(txtFechaFact);
            Controls.Add(txtMontoFact);
            Controls.Add(txtNumFact);
            Controls.Add(textBox1);
            Controls.Add(lblFecha);
            Controls.Add(Fecha);
            Controls.Add(lblComision);
            Controls.Add(lblTotalSub);
            Controls.Add(lblTotalFact);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label10;
        private ListView lvFacturas;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private ColumnHeader columnHeader7;
        private Button btnCancelar;
        private Button btnRegistrar;
        private TextBox txtFechaFact;
        private TextBox txtMontoFact;
        private TextBox txtNumFact;
        private TextBox textBox1;
        private Label lblFecha;
        private Label Fecha;
        private Label lblComision;
        private Label lblTotalSub;
        private Label lblTotalFact;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}
