using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad1;


namespace CapaNegocio
{
    public class CN_Enfermero
    {
        private Datos_Enfermero objDatosEnfermero = new Datos_Enfermero();
        public List<Enfermero> Listar()
        {
            return objDatosEnfermero.Listar();
        }

    }
}
