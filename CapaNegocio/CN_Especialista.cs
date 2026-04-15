using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad1;

namespace CapaNegocio
{
    public class CN_Especialista
    {

        private Datos_Especialista objDatosEspecialista = new Datos_Especialista();
        public List<Especialista> Listar()
        {
            return objDatosEspecialista.Listar();
        }




    }
}
