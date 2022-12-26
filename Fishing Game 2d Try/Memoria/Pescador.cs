using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing_Game_2d_Try.Memoria
{
    internal class Pescador
    {
        private string nickname;
        private Inventario inventario = new Inventario();
        private string oficio;
        private int id;

        public string Nickname { get { return nickname; } set { nickname = value; } } 
        public Inventario Inventario { get { return inventario; } set { inventario= value; } }
        public string Oficio { get { return oficio; } set { oficio = value; } }
        private int ID { get { return id; } set { id = value; } }
    }
}
