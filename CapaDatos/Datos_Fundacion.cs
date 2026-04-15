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
    public class Datos_Fundacion
    {
        public List<Fundacion> Listar()
        {
            List<Fundacion> listar = new List<Fundacion>();


            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
                {
                    string query = "SELECT IdFundacion, NombreFundacion, Descripcion FROM FUNDACION";
                    SqlCommand cmd = new SqlCommand(query, oconexion);
                    cmd.CommandType = CommandType.Text;
                    oconexion.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listar.Add(
                                new Fundacion()
                                {
                                    IdFundacion = Convert.ToInt32(reader["IdFundacion"]),
                                    NombreFundacion = reader["NombreFundacion"].ToString(),
                                    Descripcion = reader["Descripcion"].ToString(),

                                }

                                );
                        }
                    }
                }

            }
            catch
            {
                listar = new List<Fundacion>();

            }




            return listar;
        }

    }
}
