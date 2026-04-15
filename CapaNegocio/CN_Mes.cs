using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad1;
using CapaDatos;


namespace CapaNegocio
{
    public class CN_Mes
    {
        private Datos_Meses objmes = new Datos_Meses();

        public List<Mes> Listar()
        {
            return objmes.Listar();
        }
    }
}
