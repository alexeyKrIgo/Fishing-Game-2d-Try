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
        private List<CajaTesoro> cajas = new List<CajaTesoro>();
        public List<CajaTesoro> Cajas { get { return cajas; } set { cajas = value; } }
        public void ObtenerTesoro(Inventario inventario, CanyaPescar canya) //Referencia a la canya de clase CanyaPescar para obtener el loot correspondiente a los indices primero y último
        {
            string path = @"..\..\..\Items\cajasTesoro.json";
            string json = File.ReadAllText(path);
            cajas = JsonSerializer.Deserialize<List<CajaTesoro>>(json);
            Random random = new Random();   

            if (inventario.Cajas.Count == 0)
            {
                int item = random.Next(canya.PrimerIndice, canya.UltimoIndice + 1);
                inventario.Cajas.Add(new CajaTesoro());
                inventario.Cajas[0] = cajas.Find(x => x.PrimerIndice <= item && x.UltimoIndice >= item);
                inventario.Cajas[0].Cantidad++;
                Console.Clear();
                Console.WriteLine("Has obtenido: " + inventario.Cajas[0].Nombre + "; pulsa Enter para continuar");
                Program.TextWriter(inventario.Oro);
            }
            else
            {
                int item = random.Next(canya.PrimerIndice, canya.UltimoIndice + 1);
                if (inventario.Cajas.Exists(x => x.PrimerIndice <= item && x.UltimoIndice >= item))
                {
                    int indiceItem = inventario.Cajas.FindIndex(x => x.PrimerIndice <= item && x.UltimoIndice >= item);
                    inventario.Cajas[indiceItem].Cantidad++;
                    Console.Clear();
                    Console.WriteLine("Has obtenido: " + inventario.Cajas[indiceItem].Nombre + "; pulsa Enter para continuar");
                    Program.TextWriter(inventario.Oro);
                }
                else
                {
                    inventario.Cajas.Add(new CajaTesoro());
                    inventario.Cajas[inventario.Cajas.Count - 1] = cajas.Find(x => x.PrimerIndice <= item && x.UltimoIndice >= item);
                    inventario.Cajas[inventario.Cajas.Count - 1].Cantidad++;
                    Console.Clear();
                    Console.WriteLine("Has obtenido: " + inventario.Cajas[inventario.Cajas.Count - 1].Nombre + "; pulsa Enter para continuar");
                    Program.TextWriter(inventario.Oro);
                }
            }
        }
    }
}
