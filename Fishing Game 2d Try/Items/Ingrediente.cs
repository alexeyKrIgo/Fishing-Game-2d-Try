using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing_Game_2d_Try.Items
{
    internal class Ingrediente
    {
        private string nombre;
        private int cantidad;
        private string aPartirDe;
        private string para;

        public string Nombre { get { return nombre; } set { nombre = value; } }
        public int Cantidad { get { return cantidad; } set { cantidad = value; } }
        public string APartirDe { get { return aPartirDe; } set { aPartirDe = value; } }
        public string Para { get { return para; } set { para = value; } }
    }
}
