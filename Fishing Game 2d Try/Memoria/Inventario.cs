using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fishing_Game_2d_Try.Canyas;
using Fishing_Game_2d_Try.Items;

namespace Fishing_Game_2d_Try.Memoria
{
    internal class Inventario
    {
        private int id;
        private List<CanyaPescar> canyasPescar = new List<CanyaPescar>();
        private List<Ingrediente> ingredientes = new List<Ingrediente>();
        private int oro;
        private List<Loot> loot = new List<Loot>();
        private List<CajaTesoro> cajas = new List<CajaTesoro>();

        public int ID { get { return id; } set { id = value; } }
        public List<CanyaPescar> CanyasPescar { get { return canyasPescar; } set { canyasPescar = value; } }
        public List<Ingrediente> Ingredientes { get { return ingredientes;} set { ingredientes = value; } }
        public int Oro { get { return oro; } set { oro = value; } }
        public List<Loot> Loot { get { return loot; } set { loot = value; } }
        public List<CajaTesoro> Cajas { get { return cajas; } set { cajas = value; } }

    }
}
