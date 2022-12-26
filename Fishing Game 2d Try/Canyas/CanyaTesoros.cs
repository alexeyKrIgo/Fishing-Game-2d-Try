using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fishing_Game_2d_Try.Items;
using Fishing_Game_2d_Try.Memoria;
using System.IO;
using System.Text.Json;

namespace Fishing_Game_2d_Try.Canyas
{
    internal class CanyaTesoros : CanyaPescar
    {
        private List<CajaTesoro> cajas;
        public List<CajaTesoro> Cajas { get { return cajas; } set { cajas = value; } }
        public void ObtenerTesoro(Inventario inventario)
        {
            string path = @"\..\..\..\items\cajasTesoro.json";
            string json = File.ReadAllText(path);
            cajas = JsonSerializer.Deserialize<List<CajaTesoro>>(json);

            Random random = new Random();
            int loot = random.Next(PrimerIndice, UltimoIndice +1);
        }
    }
}
