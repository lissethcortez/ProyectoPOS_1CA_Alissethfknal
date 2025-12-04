using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoPOS_1CA_A.CapaEntidades
{
    internal class Categoria
    {
        public int Id { get; set; }     // PK autoincremental
        public string Nombre { get; set; }        // Nombre de la categoría
        public string Descripcion { get; set; }   // Descripción


    }


}
    

