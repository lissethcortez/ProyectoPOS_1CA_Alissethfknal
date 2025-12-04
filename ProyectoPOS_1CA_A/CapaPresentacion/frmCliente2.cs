using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProyectoPOS_1CA_A.CapaNegosios;
using ProyectoPOS_1CA_A.CapaEntidades;
using System.Linq.Expressions;

namespace ProyectoPOS_1CA_A.CapaPresentacion
{
    public partial class frmCliente2 : Form
    {
        int clienteid = 0;
        ClaseBLL bll = new ClaseBLL();
        public frmCliente2()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frmCliente2_Load(object sender, EventArgs e)
        {
            cargarDatos();

        }


        public void cargarDatos()
        {

            dgvClientes2.DataSource = bll.Listar();

        }

        public void  limpiar()
        {
            txtNombre.Clear();
            txtDui.Clear();
            txtNombreTelefono.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtNombre.Focus();
            chkActivo.Checked = false;

            clienteid = 0;
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Cliente2 c = new Cliente2
                {
                    id = clienteid,//si es 0n es nuevo registro,si tiene valor es modificacion
                    nombre = txtNombre.Text,
                    dui = txtDui.Text,
                    telefono = txtTelefono.Text,
                    correo = txtCorreo.Text,
                    estado = chkActivo.Checked

                };

                int id = bll.Guardar(c);
                MessageBox.Show("cliente guardado con exito", "notificacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cargarDatos();
                limpiar();

            }

            catch (Exception ex)
            {
                MessageBox.Show("error al guardar el cliente: " + ex .Message, "Error" , MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            
        }

        private void dgvClientes2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == 0)
            {
                

            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (clienteid == 0)
            {

                MessageBox.Show("seleccione un cliente para eliminar.", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (MessageBox.Show("selecione un cliente para eliminar", "confirmaion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                bll.Eliminar(clienteid);
                cargarDatos();
                limpiar();
            }
        }

        private void dgvClientes2_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            clienteid = Convert.ToInt32(dgvClientes2.Rows[e.RowIndex].Cells["Id"].Value);
            txtNombre.Text = Convert.ToString(dgvClientes2.Rows[e.RowIndex].Cells["Nombre"].Value);
            txtDui.Text = Convert.ToString(dgvClientes2.Rows[e.RowIndex].Cells["DUI"].Value);
            txtCorreo.Text = Convert.ToString(dgvClientes2.Rows[e.RowIndex].Cells["Correo"].Value);
            txtTelefono.Text = Convert.ToString(dgvClientes2.Rows[e.RowIndex].Cells["Telefono"].Value);
        }

        private void txtNombreTelefono_TextChanged(object sender, EventArgs e)
        {
            dgvClientes2.DataSource = bll.Buscar(txtNombreTelefono.Text);
        }
    }
}
