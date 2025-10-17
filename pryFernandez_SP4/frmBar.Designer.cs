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
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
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
            btnValidar.Location = new Point(416, 177);
            btnValidar.Name = "btnValidar";
            btnValidar.Size = new Size(95, 23);
            btnValidar.TabIndex = 1;
            btnValidar.Text = "Validar Datos";
            btnValidar.UseVisualStyleBackColor = true;
            btnValidar.Click += btnValidar_Click;
            // 
            // frmBar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(518, 288);
            Controls.Add(btnValidar);
            Controls.Add(dgvDatos);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmBar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bar La Milanga | Registro de ventas diarias";
            Load += frmBar_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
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
    }
}