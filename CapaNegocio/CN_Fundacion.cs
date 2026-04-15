using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad1;

namespace CapaNegocio
{
    public class CN_Fundacion
    {
        private Datos_Fundacion objfundacion = new Datos_Fundacion();

        public List<Fundacion> Listar()
        {
            return objfundacion.Listar();
        }

    }
}
