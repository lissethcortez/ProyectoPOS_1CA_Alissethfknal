using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoPOS_1CA_A.CapaEntidades
{
    internal class ClienteDAL
    {
   
        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = new SqlConnection(Conexion.cadena)) //sql conextion representa la conexión a una base de datos usando la cadena de conexión 
            {
                string sql = "SELECT Id, Nombre, DUI, Telefono, Correo, Estado from cliente";
                //Consulta SQL que devuelve todols los registros de la tabla clientes
                using (SqlCommand cmd = new SqlCommand(sql, cn)) //sqlCommand prepara el comando sql q se enviara a servidor
                {

                    cn.Open(); //abre la conexión
                    new SqlDataAdapter(cmd).Fill(dt); //retorna la tabla con los datos

                }



            }
            return dt;


        }    //retorna la tabla con los datos



        public int Insertar(Cliente2 c)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.cadena))
            {
                string sql = @"INSERT INTO cliente(Nombre, DUI, Telefono, Correo, Estado) VALUES (@Nombre, @DUI, @Telefono, @Correo, @Estado) SELECT SCOPE_IDENTITY()";
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@Nombre", c.nombre);
                    cmd.Parameters.AddWithValue("@DUI", c.dui);
                    cmd.Parameters.AddWithValue("@Telefono", c.telefono);
                    cmd.Parameters.AddWithValue("@Correo", c.correo);
                    cmd.Parameters.AddWithValue("@Estado", c.estado);
                    cn.Open();

                    return Convert.ToInt32(cmd.ExecuteScalar());



                }


            }

        }

        public bool Actualizar(Cliente2 c)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.cadena))
            {

                string sql = @"UPDATE cliente SET Nombre=@Nombre, DUI=@DUI, Telefono=@Telefono, Correo=@Correo, Estado=@Estado WHERE Id=@Id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {

                    cmd.Parameters.AddWithValue("@Id", c.id);
                    cmd.Parameters.AddWithValue("@Nombre", c.nombre);
                    cmd.Parameters.AddWithValue("@DUI", c.dui);
                    cmd.Parameters.AddWithValue("@Telefono", c.telefono);
                    cmd.Parameters.AddWithValue("@Correo", c.correo);
                    cmd.Parameters.AddWithValue("@Estado", c.estado);
                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                    //Elimina y devuelve true si se elimino al menos una fila

                }


            }
        }

        public bool Eliminar(int id )
        {
            using (SqlConnection cn = new SqlConnection(Conexion.cadena))
            {

                string sql = @"DELETE FROM cliente WHERE Id=@Id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {

                    cmd.Parameters.AddWithValue("@Id", id);
                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                    //Elimina y devuelve true si se elimino al menos una fila

                }

            }
        }

        public DataTable Buscar(string filtro)
        {
            DataTable dt = new DataTable();
            {
                using (SqlConnection cn = new SqlConnection(Conexion.cadena))
                {
                    string sql = @"SELECT Id, Nombre, Telefono, DUI, Correo, Estado FROM cliente WHERE Nombre LIKE @filtro OR Telefono LIKE @filtro";
                    using (SqlCommand cmd = new SqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");
                        cn.Open();
                        new SqlDataAdapter(cmd).Fill(dt);
                        //llena el DataTable con los resultados de la búsqueda


                    }


                }
                return dt;


            }



        }
        // Este método sirve para llenar el ComboBox de clientes.
        public static List<Cliente3> ListarActivos()
        {
            List<Cliente3> lista = new List<Cliente3>();

            using (SqlConnection con = new SqlConnection(Conexion2.cadena))
            {
                string sql = "SELECT * FROM Cliente WHERE Estado = 1";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Cliente3
                            {
                                Id = Convert.ToInt32(dr["Id"]),
                                Nombre = dr["Nombre"].ToString(),
                                Dui = dr["Dui"].ToString(),
                                Telefono = dr["Telefono"].ToString(),
                                Correo = dr["Correo"].ToString(),
                                Estado = Convert.ToBoolean(dr["Estado"])
                            });
                        }
                    }
                }
            }

            return lista;
        }

    }

}
