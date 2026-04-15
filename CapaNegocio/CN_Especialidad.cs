using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad1;

namespace CapaNegocio
{
    public class CN_Especialidad
    {
        private Datos_Especialidad objDatosEspecialidad = new Datos_Especialidad();
        public List<Especialidad> Listar()
        {
            return objDatosEspecialidad.Listar();
        }

    }
}
