using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryFernandez_SP4
{
    public partial class frmBar : Form
    {
        public frmBar()
        {
            InitializeComponent();
        }

        float[,] matVentas = new float[5, 4];

        string[] nombresMozos = { "Julio", "Esteban", "Javier", "Gonzalo", "Alberto" };

        private void frmBar_Load(object sender, EventArgs e)
        {
            dgvDatos.Rows.Add("Julio");
            dgvDatos.Rows.Add("Esteban");
            dgvDatos.Rows.Add("Javier");
            dgvDatos.Rows.Add("Gonzalo");
            dgvDatos.Rows.Add("Alberto");

            dgvDatos.Columns[0].ReadOnly = true;
            for (int i = 0; i < dgvDatos.Rows.Count; i++)
            {
                dgvDatos.Rows[i].Cells[0].Style.BackColor = Color.LightGray;
            }

            btnMozoDelDia.Enabled = false;
            btnTotales.Enabled = false;
        }

        private void btnValidar_Click(object sender, EventArgs e)
        {
            bool datosValidos = true;
            matVentas = new float[5, 4];

            for (int i = 0; i < dgvDatos.Rows.Count; i++)
            {
                for (int j = 1; j < dgvDatos.Columns.Count; j++)
                {
                    object valorCelda = dgvDatos.Rows[i].Cells[j].Value;
                    float valorNumerico = 0;

                    if (valorCelda != null && !string.IsNullOrEmpty(valorCelda.ToString()))
                    {
                        if (!float.TryParse(valorCelda.ToString(), out valorNumerico))
                        {
                            MessageBox.Show($"Error en Fila {i + 1}, Columna {j + 1}: El valor '{valorCelda}' no es un número válido.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            datosValidos = false;
                            dgvDatos.CurrentCell = dgvDatos.Rows[i].Cells[j];
                            break;
                        }
                    }

                    matVentas[i, j - 1] = valorNumerico;
                }

                if (!datosValidos)
                {
                    break;
                }
            }

            if (datosValidos)
            {
                MessageBox.Show("Todos los datos son correctos y han sido cargados.", "Validación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnMozoDelDia.Enabled = true;
                btnTotales.Enabled = true;
            }
            else
            {
                btnMozoDelDia.Enabled = false;
                btnTotales.Enabled = false;
            }
        }

        private void btnMozoDelDia_Click(object sender, EventArgs e)
        {
            float maxVenta = -1;
            int indiceMejorMozo = -1;

            for (int i = 0; i < 5; i++)
            {
                float totalMozo = 0;
                for (int j = 0; j < 4; j++)
                {
                    totalMozo += matVentas[i, j];
                }

                if (totalMozo > maxVenta)
                {
                    maxVenta = totalMozo;
                    indiceMejorMozo = i;
                }
            }

            lblNombreMozoDelDia.Text = nombresMozos[indiceMejorMozo];
            lblResultadoMozoTotal.Text = maxVenta.ToString("C");
        }

        private void btnTotales_Click(object sender, EventArgs e)
        {
            float totalGeneral = 0;
            float totalComidas = 0;
            float totalBebidasSA = 0;
            float totalBebidasCA = 0;
            float totalPostres = 0;

            for (int i = 0; i < 5; i++)
            {
                totalComidas += matVentas[i, 0];
                totalBebidasSA += matVentas[i, 1];
                totalBebidasCA += matVentas[i, 2];
                totalPostres += matVentas[i, 3];
            }

            totalGeneral = totalComidas + totalBebidasSA + totalBebidasCA + totalPostres;

            lblResultadoTotalComida.Text = totalComidas.ToString("C");
            lblResultadoTotalSA.Text = totalBebidasSA.ToString("C");
            lblResultadoTotalCA.Text = totalBebidasCA.ToString("C");
            lblResultadoTotalPostres.Text = totalPostres.ToString("C");
            lblResultadoTotal.Text = totalGeneral.ToString("C");
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dgvDatos.Rows.Count; i++)
            {
                for (int j = 1; j < dgvDatos.Columns.Count; j++)
                {
                    dgvDatos.Rows[i].Cells[j].Value = null;
                }
            }

            matVentas = new float[5, 4];

            lblNombreMozoDelDia.Text = "";
            lblResultadoMozoTotal.Text = "";

            lblResultadoTotalComida.Text = "";
            lblResultadoTotalSA.Text = "";
            lblResultadoTotalCA.Text = "";
            lblResultadoTotalPostres.Text = "";
            lblResultadoTotal.Text = "";

            btnMozoDelDia.Enabled = false;
            btnTotales.Enabled = false;

            dgvDatos.CurrentCell = dgvDatos.Rows[0].Cells[1];
        }

        private void dgvDatos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblTotales_Click(object sender, EventArgs e)
        {

        }

        private void lblTotalesComida_Click(object sender, EventArgs e)
        {

        }

        private void lblTotalBebidaSA_Click(object sender, EventArgs e)
        {

        }

        private void lblTotalBebidaCA_Click(object sender, EventArgs e)
        {

        }

        private void lblTotalPostre_Click(object sender, EventArgs e)
        {

        }

        private void lblResultadoTotal_Click(object sender, EventArgs e)
        {

        }

        private void lblResultadoTotalComida_Click(object sender, EventArgs e)
        {

        }

        private void lblResultadoTotalSA_Click(object sender, EventArgs e)
        {

        }

        private void lblResultadoTotalCA_Click(object sender, EventArgs e)
        {

        }

        private void lblResultadoTotalPostres_Click(object sender, EventArgs e)
        {

        }

        private void lblNombreMozo_Click(object sender, EventArgs e)
        {

        }

        private void lblNombreMozoDelDia_Click(object sender, EventArgs e)
        {

        }

        private void lblTotalMozo_Click(object sender, EventArgs e)
        {

        }

        private void lblResultadoMozoTotal_Click(object sender, EventArgs e)
        {

        }

        private void btnCerrar_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void brnLimpiar_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dgvDatos.Rows.Count; i++)
            {
                for (int j = 1; j < dgvDatos.Columns.Count; j++)
                {
                    dgvDatos.Rows[i].Cells[j].Value = null;
                }
            }

            matVentas = new float[5, 4];

            lblNombreMozoDelDia.Text = "";
            lblResultadoMozoTotal.Text = "";

            lblResultadoTotalComida.Text = "";
            lblResultadoTotalSA.Text = "";
            lblResultadoTotalCA.Text = "";
            lblResultadoTotalPostres.Text = "";
            lblResultadoTotal.Text = "";

            btnMozoDelDia.Enabled = false;
            btnTotales.Enabled = false;

            dgvDatos.CurrentCell = dgvDatos.Rows[0].Cells[1];
        }
    }
}