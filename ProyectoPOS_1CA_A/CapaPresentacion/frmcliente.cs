using ProyectoPOS_1CA_A.CapaEntidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoPOS_1CA_A.CapaPresentacion
{
    public partial class frmcliente : Form
    {
        public frmcliente()
        {   
            InitializeComponent();
        }
        public static List<clientes> listaclientes = new List<clientes>();
        private void Form2_Load(object sender, EventArgs e)
        {
            if (!listaclientes.Any())
            {// cada vez que se cargue el formulario, si la lista esta vacia,
             // se agregan los productos iniciales
                listaclientes.Add(new clientes
                {
                    Id = 1,
                    Nombre = "emir sarrafoglu",
                    correo = "emir12@gmail.com",

                });
                listaclientes.Add(new clientes
                {
                    Id = 2,
                    Nombre = "pablo Escobar",
                    correo = "pablo12@gmail.com",
                });
                listaclientes.Add(new clientes
                {
                    Id = 3,
                    Nombre = "raquel idalgo",
                    correo = "raquel12@gmail.com",
                });
            }
            RefrescarGrid();

        }
        private void dgvcliente_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }
        private void RefrescarGrid()
        {
            dgvclientes.DataSource = null; // Limpiar el DataSource antes de reasignarlo
            dgvclientes.DataSource = listaclientes; // Asignar la lista como DataSource
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

       

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtid_TextChanged(object sender, EventArgs e)
        {
             
        }

        private void txtnombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnnuevo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del cliente es obligatorio.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNombre.Focus();
            }
            if (string.IsNullOrWhiteSpace(txtCorreo.Text))
            {
                MessageBox.Show("La fecha de registro del cliente es obligatoria.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCorreo.Focus();
            }


            int nuevoId = listaclientes.Any() ? listaclientes.Max(x => x.Id) + 1 : 1;
            var p = new clientes
            {
                Id = nuevoId,
                Nombre = txtNombre.Text,
                correo = txtCorreo.Text,
            };

            listaclientes.Add(p);
            RefrescarGrid(); //refresca el datagrid
                             //Limpia los controles
            LimpiarCampos();
        }

        private void dgvclientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvclientes.CurrentRow == null) return;
            //obtener el producto seleccionado
            txtId.Text = dgvclientes.CurrentRow.Cells["Id"].Value.ToString();
            txtNombre.Text = dgvclientes.CurrentRow.Cells["Nombre"].Value.ToString();
            txtCorreo.Text = dgvclientes.CurrentRow.Cells["correo"].Value.ToString();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtCorreo.Clear();
           txtId.Clear();
        }
        private void btneditar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Seleccione un producto válido para eliminar.", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //busco el producto en la lista
            var prod = listaclientes.FirstOrDefault(x => x.Id == id);
            //si lo encuentro, actualizo sus propiedades
            if (prod == null)
            {
                MessageBox.Show("Producto no encontrado.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //Validaciones identicas a las del boton guardar
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del producto es obligatorio.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNombre.Focus();
                return;
            }//valida que el precio ingresado sea un decimal
            //Actualizar los campos en memoria
            prod.Nombre = txtNombre.Text.Trim();
            prod.correo = txtCorreo.Text.Trim();
            MessageBox.Show("Cliente actualizado correctamente.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefrescarGrid();//refrescar el datagridview
            LimpiarCampos();//limpiar los controles
        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {

                MessageBox.Show("seleccione un cliente valido para eliminar.", "error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var prod = listaclientes.FirstOrDefault(x => x.Id == id);
            if (prod == null)
            {

                MessageBox.Show("CLiente no encontrado.", "error", 

                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (MessageBox.Show("esta seguro de la informacion del cliente seleccionado?", "confirmar seleccion",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                listaclientes.Remove(prod); //con remove eliminoel producto de la lista
                RefrescarGrid(); //refresca el datagridview
                LimpiarCampos(); //limpiar los controles
            }

        }



    }
    }
