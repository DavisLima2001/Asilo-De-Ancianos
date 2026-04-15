using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad1;
namespace CapaNegocio
{
    public class CN_Turno
    {
        private Datos_Turno objturno = new Datos_Turno();

        public List<Turno> Listar()
        {
            return objturno.Listar();
        }

    }
}
