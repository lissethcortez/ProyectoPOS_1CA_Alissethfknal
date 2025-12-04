using ProyectoPOS_1CA_A.CapaEntidades;
using ProyectoPOS_1CA_A.CapaPresentacion;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoPOS_1CA_A
{
    public partial class FrmMenuPrincipal : Form
    {
        public FrmMenuPrincipal()
        {
            InitializeComponent();
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            //creo una instancia del formulario FrmProductos
            FrmProductos frm = new FrmProductos();
            //muestro el formulario
            frm.ShowDialog();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        { //creo una instancia del formulario FrmProductos
            frmCliente2 frm = new frmCliente2();
            //muestro el formulario
            frm.ShowDialog();

        }

        private void verCategoríasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCategoria frm = new FrmCategoria();
            //muestro el formulario
            frm.ShowDialog();
        }

        private void verClientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmPruebas frm = new FrmPruebas();
            //muestro el formulario
            frm.ShowDialog();
        }

        private void verProductosToolStripMenuItem_Click(object sender, EventArgs e)
        {
         RegistroDeVentasDiarias frm = new RegistroDeVentasDiarias();
            //muestro el formulario
            frm.ShowDialog();
        }

        private void btnUsuario_Click(object sender, EventArgs e)
        {
            frmControlDeUsuario frm = new frmControlDeUsuario();
            //muestro el formulario
            frm.ShowDialog();
        }
        

        private void panelCentral_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FrmMenuPrincipal_Load(object sender, EventArgs e)
        {
            lblUsuario.Text = $"Usuario: {SesionActual.NombreUsuario} - Rol: {SesionActual.Rol}";

            /// Control básico por rol
//Con este codigo deshabilitamos un botón de prueba para el usuario cajero, por ejemplo que no pueda Registrar Cliente(ojo esto es solo prueba)
            switch (SesionActual.Rol)
            {
                case "Admin":
                    // todo habilitado
                    break;
                case "Cajero":
                    btnClientes.Enabled = false;
                    btnUsuario.Enabled = false;
                    break;
                default:
                    btnClientes.Enabled = false;
                    btnUsuario.Enabled = false;
                    break;

            }


        }

        private void contrToolStripMenuItem_Click(object sender, EventArgs e)
        {

            FrmCambiarClave frm = new FrmCambiarClave();
            frm.ShowDialog();


        }
    }
}
