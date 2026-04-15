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
    public class Datos_Turno
    {

        public List<Turno> Listar()
        {
            List<Turno> listar = new List<Turno>();


            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
                {
                    string query = "SELECT NoTurno, Horario FROM TURNO";
                    SqlCommand cmd = new SqlCommand(query, oconexion);
                    cmd.CommandType = CommandType.Text;
                    oconexion.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listar.Add(
                                new Turno()
                                {
                                    NoTurno = Convert.ToInt32(reader["NoTurno"]),
                                    Horario = reader["Horario"].ToString(),


                                }

                                );
                        }
                    }
                }

            }
            catch
            {
                listar = new List<Turno>();

            }




            return listar;
        }


    }
}
