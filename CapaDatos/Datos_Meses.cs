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
    public class Datos_Meses
    {
        public List<Mes> Listar()
        {
            List<Mes> listar = new List<Mes>();


            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
                {
                    string query = "SELECT IdMes, NombreMes FROM MES";
                    SqlCommand cmd = new SqlCommand(query, oconexion);
                    cmd.CommandType = CommandType.Text;
                    oconexion.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listar.Add(
                                new Mes()
                                {
                                    IdMes = Convert.ToInt32(reader["IdMes"]),
                                    NombreMes = reader["NombreMes"].ToString(),
                                   
                                }

                                );
                        }
                    }
                }

            }
            catch
            {
                listar = new List<Mes>();

            }

            return listar;

        }


    }
}
