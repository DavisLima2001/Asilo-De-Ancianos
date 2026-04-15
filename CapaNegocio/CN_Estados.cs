using CapaDatos;
using CapaEntidad1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class CN_Estados
    {
        private Datos_Estados objEstado = new Datos_Estados();

        public List<Estado> Listar()
        {
            return objEstado.Listar();
        }
    }
}
