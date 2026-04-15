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
    public class Datos_Especialista
    {
        public List<Especialista> Listar()
        {
            List<Especialista> listar = new List<Especialista>();


            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
                {
                    StringBuilder sb = new StringBuilder();

                    sb.AppendLine("SELECT e.IdEspecialista, e.Nombre, e.Apellido, e.Correo, e.Activo, d.IdEspecialidad, d.Nombre[Especialidad]");
                    sb.AppendLine("FROM ESPECIALISTA e INNER JOIN ESPECIALIDAD d ON e.IdEspecialidad=d.IdEspecialidad");
                    

                    SqlCommand cmd = new SqlCommand(sb.ToString(), oconexion);
                    cmd.CommandType = CommandType.Text;
                    oconexion.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listar.Add(
                                new Especialista()
                                {
                                    IdEspecialista = Convert.ToInt32(reader["IdEspecialista"]),
                                    Nombre = reader["Nombre"].ToString(),
                                    Apellido = reader["Apellido"].ToString(),
                                    Correo = reader["Correo"].ToString(),
                                    Activo = Convert.ToBoolean(reader["Activo"]),
                                   IdEspecialidad = new Especialidad() {IdEspecialidad = Convert.ToInt32(reader["IdEspecialidad"]),  Nombre = reader["Especialidad"].ToString() }
 
                                }

                                );
                        }
                    }
                }

            }
            catch
            {
                listar = new List<Especialista>();

            }




            return listar;
        }
    }
}
