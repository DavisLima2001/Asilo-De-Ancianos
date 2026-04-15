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
    public class Datos_Estados
    {
        public List<Estado> Listar()
        {
            List<Estado> listar = new List<Estado>();


            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
                {
                    string query = "select IdEstado, Descripcion from ESTADO";
                    SqlCommand cmd = new SqlCommand(query, oconexion);
                    cmd.CommandType = CommandType.Text;
                    oconexion.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listar.Add(
                                new Estado()
                                {
                                    IdEstado = Convert.ToInt32(reader["IdEstado"]),
                                    Descripcion = reader["Descripcion"].ToString(),


                                }

                                );
                        }
                    }
                }

            }
            catch
            {
                listar = new List<Estado>();

            }




            return listar;
        }

    }
}
