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
    public class Datos_Enfermero
    {
        public List<Enfermero> Listar()
        {
            List<Enfermero> listar = new List<Enfermero>();


            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
                {
                    string query = "SELECT IdEnfermero, Nombre, Apellido FROM ENFERMERO";
                    SqlCommand cmd = new SqlCommand(query, oconexion);
                    cmd.CommandType = CommandType.Text;
                    oconexion.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listar.Add(
                                new Enfermero()
                                {
                                    IdEnfermero = Convert.ToInt32(reader["IdEnfermero"]),
                                    Nombre = reader["Nombre"].ToString(),
                                    Apellido = reader["Apellido"].ToString()
                                }

                                );
                        }
                    }
                }

            }
            catch
            {
                listar = new List<Enfermero>();

            }




            return listar;
        }


    }
}
