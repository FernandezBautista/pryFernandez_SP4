namespace pryFernandez_SP4
{
    partial class frmBar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBar));
            dgvDatos = new DataGridView();
            colMozo = new DataGridViewTextBoxColumn();
            colComida = new DataGridViewTextBoxColumn();
            colBebidaSN = new DataGridViewTextBoxColumn();
            colBebidaCN = new DataGridViewTextBoxColumn();
            colPostre = new DataGridViewTextBoxColumn();
            btnValidar = new Button();
            btnMozoDelDia = new Button();
            lblNombreMozo = new Label();
            grpCalculoMozo = new GroupBox();
            lblResultadoMozoTotal = new Label();
            lblTotalMozo = new Label();
            lblNombreMozoDelDia = new Label();
            grpConsultaTotales = new GroupBox();
            lblResultadoTotalPostres = new Label();
            lblResultadoTotalCA = new Label();
            lblResultadoTotalSA = new Label();
            lblResultadoTotalComida = new Label();
            lblResultadoTotal = new Label();
            lblTotalPostre = new Label();
            lblTotalBebidaCA = new Label();
            lblTotalBebidaSA = new Label();
            lblTotalesComida = new Label();
            lblTotales = new Label();
            btnTotales = new Button();
            btnCerrar = new Button();
            brnLimpiar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            grpCalculoMozo.SuspendLayout();
            grpConsultaTotales.SuspendLayout();
            SuspendLayout();
            // 
            // dgvDatos
            // 
            dgvDatos.AllowUserToAddRows = false;
            dgvDatos.AllowUserToDeleteRows = false;
            dgvDatos.BackgroundColor = SystemColors.Control;
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Columns.AddRange(new DataGridViewColumn[] { colMozo, colComida, colBebidaSN, colBebidaCN, colPostre });
            dgvDatos.ImeMode = ImeMode.NoControl;
            dgvDatos.Location = new Point(8, 6);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.RowHeadersVisible = false;
            dgvDatos.Size = new Size(503, 165);
            dgvDatos.TabIndex = 0;
            dgvDatos.CellContentClick += dgvDatos_CellContentClick;
            // 
            // colMozo
            // 
            colMozo.HeaderText = "Mozo";
            colMozo.Name = "colMozo";
            // 
            // colComida
            // 
            colComida.HeaderText = "Comida";
            colComida.Name = "colComida";
            // 
            // colBebidaSN
            // 
            colBebidaSN.HeaderText = "Bebida sin Alcohol";
            colBebidaSN.Name = "colBebidaSN";
            // 
            // colBebidaCN
            // 
            colBebidaCN.HeaderText = "Bebida con Alcohol";
            colBebidaCN.Name = "colBebidaCN";
            // 
            // colPostre
            // 
            colPostre.HeaderText = "Postre";
            colPostre.Name = "colPostre";
            // 
            // btnValidar
            // 
            btnValidar.Location = new Point(410, 177);
            btnValidar.Name = "btnValidar";
            btnValidar.Size = new Size(95, 23);
            btnValidar.TabIndex = 1;
            btnValidar.Text = "Validar Datos";
            btnValidar.UseVisualStyleBackColor = true;
            btnValidar.Click += btnValidar_Click;
            // 
            // btnMozoDelDia
            // 
            btnMozoDelDia.Location = new Point(402, 63);
            btnMozoDelDia.Name = "btnMozoDelDia";
            btnMozoDelDia.Size = new Size(93, 23);
            btnMozoDelDia.TabIndex = 2;
            btnMozoDelDia.Text = "Mozo del día";
            btnMozoDelDia.UseVisualStyleBackColor = true;
            btnMozoDelDia.Click += btnMozoDelDia_Click;
            // 
            // lblNombreMozo
            // 
            lblNombreMozo.AutoSize = true;
            lblNombreMozo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNombreMozo.Location = new Point(6, 31);
            lblNombreMozo.Name = "lblNombreMozo";
            lblNombreMozo.Size = new Size(56, 15);
            lblNombreMozo.TabIndex = 3;
            lblNombreMozo.Text = "Nombre:";
            lblNombreMozo.Click += lblNombreMozo_Click;
            // 
            // grpCalculoMozo
            // 
            grpCalculoMozo.Controls.Add(lblResultadoMozoTotal);
            grpCalculoMozo.Controls.Add(lblTotalMozo);
            grpCalculoMozo.Controls.Add(lblNombreMozo);
            grpCalculoMozo.Controls.Add(btnMozoDelDia);
            grpCalculoMozo.Controls.Add(lblNombreMozoDelDia);
            grpCalculoMozo.Location = new Point(8, 206);
            grpCalculoMozo.Name = "grpCalculoMozo";
            grpCalculoMozo.Size = new Size(503, 92);
            grpCalculoMozo.TabIndex = 5;
            grpCalculoMozo.TabStop = false;
            grpCalculoMozo.Text = "Calcular mozo del día";
            // 
            // lblResultadoMozoTotal
            // 
            lblResultadoMozoTotal.AutoSize = true;
            lblResultadoMozoTotal.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblResultadoMozoTotal.Location = new Point(100, 48);
            lblResultadoMozoTotal.Name = "lblResultadoMozoTotal";
            lblResultadoMozoTotal.Size = new Size(12, 15);
            lblResultadoMozoTotal.TabIndex = 6;
            lblResultadoMozoTotal.Text = "-";
            lblResultadoMozoTotal.Click += lblResultadoMozoTotal_Click;
            // 
            // lblTotalMozo
            // 
            lblTotalMozo.AutoSize = true;
            lblTotalMozo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotalMozo.Location = new Point(6, 48);
            lblTotalMozo.Name = "lblTotalMozo";
            lblTotalMozo.Size = new Size(91, 15);
            lblTotalMozo.TabIndex = 5;
            lblTotalMozo.Text = "Total del mozo:";
            lblTotalMozo.Click += lblTotalMozo_Click;
            // 
            // lblNombreMozoDelDia
            // 
            lblNombreMozoDelDia.AutoSize = true;
            lblNombreMozoDelDia.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblNombreMozoDelDia.Location = new Point(100, 31);
            lblNombreMozoDelDia.Name = "lblNombreMozoDelDia";
            lblNombreMozoDelDia.Size = new Size(12, 15);
            lblNombreMozoDelDia.TabIndex = 4;
            lblNombreMozoDelDia.Text = "-";
            // 
            // grpConsultaTotales
            // 
            grpConsultaTotales.Controls.Add(lblResultadoTotalPostres);
            grpConsultaTotales.Controls.Add(lblResultadoTotalCA);
            grpConsultaTotales.Controls.Add(lblResultadoTotalSA);
            grpConsultaTotales.Controls.Add(lblResultadoTotalComida);
            grpConsultaTotales.Controls.Add(lblResultadoTotal);
            grpConsultaTotales.Controls.Add(lblTotalPostre);
            grpConsultaTotales.Controls.Add(lblTotalBebidaCA);
            grpConsultaTotales.Controls.Add(lblTotalBebidaSA);
            grpConsultaTotales.Controls.Add(lblTotalesComida);
            grpConsultaTotales.Controls.Add(lblTotales);
            grpConsultaTotales.Controls.Add(btnTotales);
            grpConsultaTotales.Location = new Point(8, 304);
            grpConsultaTotales.Name = "grpConsultaTotales";
            grpConsultaTotales.Size = new Size(503, 140);
            grpConsultaTotales.TabIndex = 6;
            grpConsultaTotales.TabStop = false;
            grpConsultaTotales.Text = "Consulta totales";
            // 
            // lblResultadoTotalPostres
            // 
            lblResultadoTotalPostres.AutoSize = true;
            lblResultadoTotalPostres.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblResultadoTotalPostres.Location = new Point(156, 98);
            lblResultadoTotalPostres.Name = "lblResultadoTotalPostres";
            lblResultadoTotalPostres.Size = new Size(12, 15);
            lblResultadoTotalPostres.TabIndex = 14;
            lblResultadoTotalPostres.Text = "-";
            lblResultadoTotalPostres.Click += lblResultadoTotalPostres_Click;
            // 
            // lblResultadoTotalCA
            // 
            lblResultadoTotalCA.AutoSize = true;
            lblResultadoTotalCA.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblResultadoTotalCA.Location = new Point(156, 81);
            lblResultadoTotalCA.Name = "lblResultadoTotalCA";
            lblResultadoTotalCA.Size = new Size(12, 15);
            lblResultadoTotalCA.TabIndex = 13;
            lblResultadoTotalCA.Text = "-";
            lblResultadoTotalCA.Click += lblResultadoTotalCA_Click;
            // 
            // lblResultadoTotalSA
            // 
            lblResultadoTotalSA.AutoSize = true;
            lblResultadoTotalSA.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblResultadoTotalSA.Location = new Point(156, 64);
            lblResultadoTotalSA.Name = "lblResultadoTotalSA";
            lblResultadoTotalSA.Size = new Size(12, 15);
            lblResultadoTotalSA.TabIndex = 12;
            lblResultadoTotalSA.Text = "-";
            lblResultadoTotalSA.Click += lblResultadoTotalSA_Click;
            // 
            // lblResultadoTotalComida
            // 
            lblResultadoTotalComida.AutoSize = true;
            lblResultadoTotalComida.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblResultadoTotalComida.Location = new Point(156, 47);
            lblResultadoTotalComida.Name = "lblResultadoTotalComida";
            lblResultadoTotalComida.Size = new Size(12, 15);
            lblResultadoTotalComida.TabIndex = 11;
            lblResultadoTotalComida.Text = "-";
            lblResultadoTotalComida.Click += lblResultadoTotalComida_Click;
            // 
            // lblResultadoTotal
            // 
            lblResultadoTotal.AutoSize = true;
            lblResultadoTotal.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblResultadoTotal.Location = new Point(156, 30);
            lblResultadoTotal.Name = "lblResultadoTotal";
            lblResultadoTotal.Size = new Size(12, 15);
            lblResultadoTotal.TabIndex = 10;
            lblResultadoTotal.Text = "-";
            lblResultadoTotal.Click += lblResultadoTotal_Click;
            // 
            // lblTotalPostre
            // 
            lblTotalPostre.AutoSize = true;
            lblTotalPostre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotalPostre.Location = new Point(8, 98);
            lblTotalPostre.Name = "lblTotalPostre";
            lblTotalPostre.Size = new Size(81, 15);
            lblTotalPostre.TabIndex = 9;
            lblTotalPostre.Text = "Total postres:";
            lblTotalPostre.Click += lblTotalPostre_Click;
            // 
            // lblTotalBebidaCA
            // 
            lblTotalBebidaCA.AutoSize = true;
            lblTotalBebidaCA.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotalBebidaCA.Location = new Point(6, 81);
            lblTotalBebidaCA.Name = "lblTotalBebidaCA";
            lblTotalBebidaCA.Size = new Size(142, 15);
            lblTotalBebidaCA.TabIndex = 8;
            lblTotalBebidaCA.Text = "Total bebida con alcohol:";
            lblTotalBebidaCA.Click += lblTotalBebidaCA_Click;
            // 
            // lblTotalBebidaSA
            // 
            lblTotalBebidaSA.AutoSize = true;
            lblTotalBebidaSA.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotalBebidaSA.Location = new Point(6, 64);
            lblTotalBebidaSA.Name = "lblTotalBebidaSA";
            lblTotalBebidaSA.Size = new Size(137, 15);
            lblTotalBebidaSA.TabIndex = 7;
            lblTotalBebidaSA.Text = "Total bebida sin alcohol:";
            lblTotalBebidaSA.Click += lblTotalBebidaSA_Click;
            // 
            // lblTotalesComida
            // 
            lblTotalesComida.AutoSize = true;
            lblTotalesComida.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotalesComida.Location = new Point(6, 47);
            lblTotalesComida.Name = "lblTotalesComida";
            lblTotalesComida.Size = new Size(80, 15);
            lblTotalesComida.TabIndex = 6;
            lblTotalesComida.Text = "Total comida:";
            lblTotalesComida.Click += lblTotalesComida_Click;
            // 
            // lblTotales
            // 
            lblTotales.AutoSize = true;
            lblTotales.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotales.Location = new Point(6, 30);
            lblTotales.Name = "lblTotales";
            lblTotales.Size = new Size(49, 15);
            lblTotales.TabIndex = 5;
            lblTotales.Text = "Totales:";
            lblTotales.Click += lblTotales_Click;
            // 
            // btnTotales
            // 
            btnTotales.Location = new Point(404, 111);
            btnTotales.Name = "btnTotales";
            btnTotales.Size = new Size(93, 23);
            btnTotales.TabIndex = 5;
            btnTotales.Text = "Totales";
            btnTotales.UseVisualStyleBackColor = true;
            btnTotales.Click += btnTotales_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(413, 450);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(93, 23);
            btnCerrar.TabIndex = 15;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click_1;
            // 
            // brnLimpiar
            // 
            brnLimpiar.Location = new Point(309, 177);
            brnLimpiar.Name = "brnLimpiar";
            brnLimpiar.Size = new Size(95, 23);
            brnLimpiar.TabIndex = 16;
            brnLimpiar.Text = "Limpiar";
            brnLimpiar.UseVisualStyleBackColor = true;
            brnLimpiar.Click += brnLimpiar_Click;
            // 
            // frmBar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(518, 485);
            Controls.Add(brnLimpiar);
            Controls.Add(btnCerrar);
            Controls.Add(grpConsultaTotales);
            Controls.Add(grpCalculoMozo);
            Controls.Add(btnValidar);
            Controls.Add(dgvDatos);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmBar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bar La Milanga | Registro de ventas diarias";
            Load += frmBar_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            grpCalculoMozo.ResumeLayout(false);
            grpCalculoMozo.PerformLayout();
            grpConsultaTotales.ResumeLayout(false);
            grpConsultaTotales.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvDatos;
        private DataGridViewTextBoxColumn colMozo;
        private DataGridViewTextBoxColumn colComida;
        private DataGridViewTextBoxColumn colBebidaSN;
        private DataGridViewTextBoxColumn colBebidaCN;
        private DataGridViewTextBoxColumn colPostre;
        private Button btnValidar;
        private Button btnMozoDelDia;
        private Label lblNombreMozo;
        private GroupBox grpCalculoMozo;
        private Label lblNombreMozoDelDia;
        private GroupBox grpConsultaTotales;
        private Label lblResultadoTotalComida;
        private Label lblResultadoTotal;
        private Label lblTotalPostre;
        private Label lblTotalBebidaCA;
        private Label lblTotalBebidaSA;
        private Label lblTotalesComida;
        private Label lblTotales;
        private Button btnTotales;
        private Label lblResultadoTotalPostres;
        private Label lblResultadoTotalCA;
        private Label lblResultadoTotalSA;
        private Button btnCerrar;
        private Label lblResultadoMozoTotal;
        private Label lblTotalMozo;
        private Button brnLimpiar;
    }
}