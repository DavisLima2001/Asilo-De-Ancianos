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
    public class Datos_Usuario
    {
        public List<Usuario> Listar()
        {
            List<Usuario> listar = new List<Usuario>();


            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
                {
                    string query = "SELECT ID_USUARIO, NOMBRE, APELLIDO, CORREO, CLAVE, ROL, RESTABLECER, ACTIVO FROM USUARIO";
                    SqlCommand cmd = new SqlCommand(query, oconexion);
                    cmd.CommandType = CommandType.Text;
                    oconexion.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listar.Add(
                                new Usuario()
                                {
                                    ID_USUARIO = Convert.ToInt32(reader["ID_USUARIO"]),
                                    NOMBRE = reader["NOMBRE"].ToString(),
                                    APELLIDO = reader["APELLIDO"].ToString(),
                                    CORREO = reader["CORREO"].ToString(),
                                    CLAVE = reader["CLAVE"].ToString(),
                                    ROL = Convert.ToInt32(reader["ROL"]),
                                    RESTABLECER = Convert.ToBoolean(reader["RESTABLECER"]),
                                    ACTIVO = Convert.ToBoolean(reader["ACTIVO"])

                                }

                                );
                        }
                    }
                }

            }
            catch
            {
                listar = new List<Usuario>();

            }




            return listar;
        }
    }
}
