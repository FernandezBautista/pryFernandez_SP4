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
        private void dgvDatos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frmBar_Load(object sender, EventArgs e)
        {
            dgvDatos.Rows.Add("Julio");
            dgvDatos.Rows.Add("Esteban");
            dgvDatos.Rows.Add("Javier");
            dgvDatos.Rows.Add("Gonzalo");
            dgvDatos.Rows.Add("Alberto");

            dgvDatos.Rows[0].Cells[0].Style.BackColor = Color.LightGray;
            dgvDatos.Rows[1].Cells[0].Style.BackColor = Color.LightGray;
            dgvDatos.Rows[2].Cells[0].Style.BackColor = Color.LightGray;
            dgvDatos.Rows[3].Cells[0].Style.BackColor = Color.LightGray;
            dgvDatos.Rows[4].Cells[0].Style.BackColor = Color.LightGray;

            dgvDatos.Rows[0].Cells[0].Selected = true;
            dgvDatos.Rows[0].Cells[1].Selected = false;

        }

        private void btnValidar_Click(object sender, EventArgs e)
        {
            for (int indiceFilas = 0; indiceFilas < dgvDatos.Rows.Count; indiceFilas++)
            {
                for (int indiceColumnas = 0; indiceColumnas < dgvDatos.Columns.Count; indiceColumnas++)
                {

                    if (dgvDatos.Rows[indiceFilas].Cells[indiceColumnas].Value != null)
                    {
                        float contenidoCelda =
                        float.Parse(dgvDatos.Rows[indiceFilas].Cells[indiceColumnas].Value.ToString());

                        if (float.IsRealNumber(contenidoCelda))
                        {
                            dgvDatos.Rows[indiceFilas].Cells[indiceColumnas].Value = "si";
                        }
                        else
                        {
                            dgvDatos.Rows[indiceFilas].Cells[indiceColumnas].Value = "no";
                        }
                    }
                }
            }
        }
    }
}

