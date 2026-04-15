using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad1;

namespace CapaNegocio
{
    public class CN_Usuario
    {

        private Datos_Usuario objDatosMedico = new Datos_Usuario();
        public List<Usuario> Listar()
        {
            return objDatosMedico.Listar();
        }



    }
}
