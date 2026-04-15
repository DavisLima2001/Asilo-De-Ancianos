using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad1;
using System.Data.SqlClient;
using System.Data;

namespace CapaDatos
{
    public class Datos_Especialidad
    {
        public List<Especialidad> Listar()
        {
            List<Especialidad> listar = new List<Especialidad>();


            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
                {
                    string query = "SELECT IdEspecialidad,Nombre, Descripcion FROM Especialidad";
                    SqlCommand cmd = new SqlCommand(query, oconexion);
                    cmd.CommandType = CommandType.Text;
                    oconexion.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listar.Add(
                                new Especialidad()
                                {
                                    IdEspecialidad = Convert.ToInt32(reader["IdEspecialidad"]),
                                    Nombre = reader["Nombre"].ToString(),
                                    Descripcion = reader["Descripcion"].ToString()
                                }

                                );
                        }
                    }
                }

            }
            catch
            {
                listar = new List<Especialidad>();

            }




            return listar;
        }
    }
}
