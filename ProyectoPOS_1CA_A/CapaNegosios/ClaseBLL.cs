using ProyectoPOS_1CA_A.CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoPOS_1CA_A.CapaNegosios
{
    public class ClaseBLL
    {
        ClienteDAL dal = new ClienteDAL();
        //CREA UNA INSTANCIA DE ClienteDAL PARA ACCEDER A LOS METODOS DE DATOS

        public DataTable Listar()
        {
            return dal.Listar();
            //llama al metodo listar


        }

        public int Guardar(Cliente2 c)
        {
            //Validaciones(van solo aqui)

            if (string.IsNullOrWhiteSpace(c.nombre))
                throw new Exception("el nombre del cliente es obligatorio.");
            //si el Id es 0, es un nuevo cliente
            if (c.id == 0)
            {
                return dal.Insertar(c);


            }
            else
            {
                dal.Actualizar(c);
                return c.id;

            }


        }

        public void Eliminar(int id)
        {
            dal.Eliminar(id);


        }

        public DataTable Buscar(string nombre)
        {
            return dal.Buscar(nombre);

        }




    }


}